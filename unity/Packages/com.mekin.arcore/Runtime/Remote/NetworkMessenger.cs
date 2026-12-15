using System;
using System.Buffers;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using JetBrains.Annotations;
using UnityEngine;

namespace Mekin.ArCore {
  public class NetworkMessenger : IDisposable, IAsyncDisposable {
    CancellationToken _cancellationToken;
    NetworkStream _stream;
    readonly Dictionary<Guid, Queue<RentedArraySegment<byte>>> _messages = new();

    public NetworkMessenger(NetworkStream stream, CancellationToken cancellationToken) {
      _stream = stream ?? throw new ArgumentNullException(nameof(stream));
      _cancellationToken = cancellationToken;
      Task.Run(ReceiveLoopAsync);
    }

    [MustDisposeResource]
    static RentedArraySegment<byte> PreparePacket(Guid messageId, ArraySegment<byte> payload) {
      var packetSize = 4 + 16 + payload.Count;
      var packet = ArrayPool<byte>.Shared.Rent(packetSize);

      BitConverter.TryWriteBytes(packet.AsSpan(0, 4), payload.Count);
      messageId.TryWriteBytes(packet.AsSpan(4, 16));

      if (payload.Count > 0) {
        Buffer.BlockCopy(payload.Array!, payload.Offset, packet, 20, payload.Count);
      }

      return new ArraySegment<byte>(packet, 0, packetSize);
    }

    public async Task SendMessageAsync(Guid messageId, ArraySegment<byte> payload) {
      using var packet = PreparePacket(messageId, payload);
      await _stream.WriteAsync(packet, _cancellationToken);
    }

    public void SendMessage(Guid messageId, ArraySegment<byte> payload) {
      using var packet = PreparePacket(messageId, payload);
      _stream.Write(packet);
    }

    void EnqueueMessage(Guid messageId, ArraySegment<byte> bytes) {
      lock (_messages) {
        if (!_messages.TryGetValue(messageId, out var queue)) {
          _messages.Add(messageId, queue = new());
        }

        queue.Enqueue(bytes);
      }
    }

    public bool TryDequeueMessage(Guid messageId, out RentedArraySegment<byte> bytes) {
      lock (_messages) {
        if (!_messages.TryGetValue(messageId, out var queue)) {
          bytes = default;
          return false;
        }

        return queue.TryDequeue(out bytes);
      }
    }

    public RentedArraySegment<byte> WaitForMessage(Guid messageId) {
      while (!_cancellationToken.IsCancellationRequested) {
        if (TryDequeueMessage(messageId, out var bytes)) {
          return bytes;
        }

        Thread.Yield();
      }

      return null;
    }

    async Task<bool> ReadAsync(byte[] buffer, int count) {
      if (buffer == null)
        throw new ArgumentNullException(nameof(buffer));

      if (buffer.Length < count) {
        throw new ArgumentException(
          $"{nameof(buffer)} must have sufficient capacity ({buffer.Length}) to store {nameof(count)} ({count}) items.");
      }

      if (count == 0) {
        return true;
      }

      var totalBytesRead = 0;
      while (totalBytesRead < count) {
        var bytesRead = await _stream.ReadAsync(buffer, totalBytesRead, count - totalBytesRead, _cancellationToken);
        if (bytesRead == 0) return false;
        totalBytesRead += bytesRead;
      }

      return true;
    }

    async Task<ArraySegment<byte>> ReadAsync(int count) {
      if (count == 0) {
        return Array.Empty<byte>();
      }

      var bytes = ArrayPool<byte>.Shared.Rent(count);
      return await ReadAsync(bytes, count)
        ? new(bytes, 0, count)
        : default;
    }

    async Task ReceiveLoopAsync() {
      try {
        var buffer = new byte[20];
        while (!_cancellationToken.IsCancellationRequested) {
          if (!await ReadAsync(buffer, 20)) {
            break;
          }

          var messageLength = BitConverter.ToInt32(buffer.AsSpan(0, 4));
          var messageId = new Guid(buffer.AsSpan(4, 16));
          var message = await ReadAsync(messageLength);
          EnqueueMessage(messageId, message);
        }
      } catch (OperationCanceledException) {
      } catch (IOException) { } catch (Exception e) {
        Debug.LogException(e);
        throw;
      } finally {
        Debug.Log("Disconnected I guess");
      }
    }

    public void Dispose() {
      _stream?.Dispose();
      _stream = null;
    }

    public async ValueTask DisposeAsync() {
      if (_stream != null) {
        await _stream.DisposeAsync();
      }
    }
  }
}

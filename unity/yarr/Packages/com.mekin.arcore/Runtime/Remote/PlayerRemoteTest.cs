using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking.PlayerConnection;

namespace Mekin.ArCore {
  public class PlayerRemoteTest : MonoBehaviour {
    public static class MessageId {
      public static readonly Guid ConnectionInfo = new("b5bc8365-1fb5-4ed4-bf3e-7e852ca87029");
      public static readonly Guid Ping = new("7468df22-1f32-4a03-9a41-5fb81e03b099");
      public static readonly Guid BeginFrame = new("af42328f-ff85-4421-b496-e9bd834c2742");
      public static readonly Guid EndFrame = new("49a2fa1a-170c-46ad-949e-3ca36a98754f");
      public static readonly Guid Rpc = new("7c07d42a-09a1-4f3f-b42b-f7bc4f1fb528");
    }

    TcpListener _tcpListener;

    int _port;

    CancellationTokenSource _cancellationTokenSource;

    NetworkMessenger _messenger;

    void Start() {
      Debug.Log("Start");
      _tcpListener = new TcpListener(IPAddress.Loopback, 0);
      _tcpListener.Start();
      _port = ((IPEndPoint) _tcpListener.LocalEndpoint).Port;
      _cancellationTokenSource = new CancellationTokenSource();
      Debug.Log($"Listening on port {_port}");
      Task.Run(() => ListenForClientsAsync(_cancellationTokenSource.Token), _cancellationTokenSource.Token);
    }

    void OnEnable() {
      Debug.Log($"Registered for editor connection");
      PlayerConnection.instance.RegisterConnection(OnEditorConnected);
    }

    void OnDisable() {
      PlayerConnection.instance.UnregisterConnection(OnEditorConnected);
    }

    float _nextSendTime;

    void Update() {
      if (_messenger != null) {
        // Blocking wait until we get the signal to start the frame
        _ = _messenger.WaitForMessage(MessageId.BeginFrame);

        while (!_messenger.TryDequeueMessage(MessageId.EndFrame, out _)) {
          if (_messenger.TryDequeueMessage(MessageId.Rpc, out var rpcMessage)) {
            using (new RentedArraySegment<byte>(rpcMessage)) {
              // Dispatch rpc

            }

            Thread.Yield();
          }
        }
      } else if (PlayerConnection.instance.isConnected && Time.time >= _nextSendTime) {
        SendConnectionInfo();
        _nextSendTime = Time.time + 1;
      }
    }

    void SendConnectionInfo() {
      var payload = $"{Application.identifier}:{_port}";
      PlayerConnection.instance.Send(MessageId.ConnectionInfo, Encoding.UTF8.GetBytes(payload));
    }

    void OnEditorConnected(int connectionId) {
      Debug.Log($"Editor {connectionId} connected!");
      SendConnectionInfo();
    }

    async Task ListenForClientsAsync(CancellationToken cancellationToken) {
      Debug.Log($"Listening for clients ...");

      try {
        while (_messenger == null && !cancellationToken.IsCancellationRequested) {
          var client = await _tcpListener.AcceptTcpClientAsync();
          client.NoDelay = true;
          Debug.Log($"Client connected: {client}");

          _messenger = new NetworkMessenger(client.GetStream(), cancellationToken);
        }
      } catch (ObjectDisposedException) {
      } catch (Exception e) {
        Debug.LogException(e);
        throw;
      }
    }
  }
}

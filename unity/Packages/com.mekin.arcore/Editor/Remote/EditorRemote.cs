using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using JetBrains.Annotations;
using Mekin.ArCore.Interop;
using UnityEditor.Networking.PlayerConnection;
using UnityEngine.Networking.PlayerConnection;
using static Mekin.ArCore.Remote;

namespace Mekin.ArCore.Editor {
  public class EditorRemote {
    public static class Rpc {
      public static readonly Dictionary<ResponseId, ArraySegment<byte>> Responses = new();
      
      static ArraySegment<byte> WaitForResponse(ResponseId responseId) {
        ArraySegment<byte> msg;
        while (!Responses.Remove(responseId, out msg)) {
          Thread.Yield();
        }

        return msg;
      }

      [MustDisposeResource] static StreamReaderHelper WaitForResponse(ResponseId responseId, out BinaryReader reader) =>
        new(WaitForResponse(responseId), out reader);

      public static ArStatus ArSession_create(out ArSession session) {
        EditorConnection.instance.Send(MessageId.ArSession_create, Array.Empty<byte>());

        using (WaitForResponse(ResponseId.ArSession_create, out var reader)) {
          var status = (ArStatus)reader.ReadInt32(); 
          session = ArSession.FromIntPtr((nint)reader.ReadInt64());
          return status;
        }
      }

      public static void ArFrame_hitTest(ArSession session, ArFrame frame, float pixelX, float pixelY,
        ArHitResultList resultList) {
        using (var stream = new MemoryStream()) {
          using (var writer = new BinaryWriter(stream)) {
            writer.Write(session.ToIntPtr());
            writer.Write(frame.ToIntPtr());
            writer.Write(pixelX);
            writer.Write(pixelY);
            writer.Flush();
          }

          EditorConnection.instance.Send(MessageId.ArFrame_hitTest, stream.ToArray());
        }

        using (WaitForResponse(ResponseId.ArFrame_hitTest, out var reader)) {
          var count = reader.ReadInt32();
          var list = WorldEmulator.Get(resultList).As<List<WorldEmulator.HitResult>>();
          list.Clear();
          for (var i = 0; i < count; i++) {
            var distance = reader.ReadSingle();
            var pose = DeserializePose(reader);
            var trackable = (nint)reader.ReadInt64();
            list.Add(new WorldEmulator.HitResult {
              Distance = distance,
              Pose = pose,
              // Trackable = ?
            });
          }
        }
      }
    }

    public static void RpcResponse(MessageEventArgs args) {
      if (args.data == null)
        throw new InvalidDataException($"Rpc response message was null.");
      
      if (args.data?.Length < sizeof(ResponseId))
        throw new InvalidDataException($"Rpc response message expected at least {sizeof(ResponseId)}-byte header.");

      // Decode response id
      ResponseId responseId;
      unsafe {
        fixed (byte* ptr = args.data) {
          responseId = *(ResponseId*)ptr;
        }
      }
      
      // The rest is the actual response
      Rpc.Responses[responseId] = new ArraySegment<byte>(args.data!, sizeof(ResponseId), args.data!.Length - sizeof(ResponseId));
    }

    public void Init() {
      EditorConnection.instance.Register(MessageId.RpcResponse, RpcResponse);
    }
  }
}

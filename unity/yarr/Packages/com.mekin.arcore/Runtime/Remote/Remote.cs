
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Mekin.ArCore.Interop;
using UnityEngine.Networking.PlayerConnection;

namespace Mekin.ArCore {
  public partial class Remote {
    public enum ResponseId : int {
      ArSession_create = 0x1234,
      ArFrame_hitTest,
    }
    
    public static class MessageId {
      static readonly MD5 _md5 = MD5.Create();
    
      static Guid ToGuid(string str) =>
        new (_md5.ComputeHash(Encoding.UTF8.GetBytes(str)));

      public static readonly Guid RpcResponse = ToGuid("RPC Response");
      public static readonly Guid ArSession_create = ToGuid(nameof(PInvoke.ArSession_create));
      public static readonly Guid ArFrame_hitTest = ToGuid(nameof(PInvoke.ArFrame_hitTest));
    }
    
    internal readonly struct StreamReaderHelper : IDisposable {
      readonly MemoryStream _stream;
      readonly BinaryReader _reader;

      public StreamReaderHelper(ArraySegment<byte> data, out BinaryReader reader) {
        _stream = new MemoryStream(data.Array!, data.Offset, data.Count);
        reader = _reader = new BinaryReader(_stream);
      }

      public StreamReaderHelper(MemoryStream stream, BinaryReader reader) {
        _stream = stream;
        _reader = reader;
      }

      public void Dispose() {
        _reader.Dispose();
        _stream.Dispose();
      }
    }

    public static void Send(Guid messageId, byte[] data) =>
      PlayerConnection.instance.Send(messageId, data);

    public static void Send(Guid messageId, MemoryStream stream) =>
      Send(messageId, stream.ToArray());

    public static void Send(Guid messageId, BinaryWriter writer) {
      writer.Flush();
      PlayerConnection.instance.Send(messageId, ((MemoryStream)writer.BaseStream).ToArray());
    }

    public static void Send(Guid messageId, ArSession session, ArHitResultList hitResultList) {
      using var stream = new MemoryStream();
      using var writer = new BinaryWriter(stream);
      Serialize(writer, session, hitResultList);
      Send(messageId, writer);
    }

    public static class Rpc {
      readonly struct ResponseSender : IDisposable {
        readonly MemoryStream _stream;
        readonly BinaryWriter _writer;
      
        public ResponseSender(ResponseId responseId, out BinaryWriter writer) {
          _stream = new MemoryStream();
          writer = _writer = new BinaryWriter(_stream);
          writer.Write((int)responseId);
        }

        public void Dispose() {
          using (_stream) {
            using (_writer) {
              _writer.Flush();
            }

            PlayerConnection.instance.Send(MessageId.RpcResponse, _stream.ToArray());
          }
        }
      }

      public static void ArFrame_hitTest(MessageEventArgs args) {
        // ArSession session, ArFrame frame, float pixelX, float pixelY, ArHitResultList hitResultList
        using (new StreamReaderHelper(args.data, out var reader)) {
          // Deserialize arguments
          var session = ArSession.FromIntPtr((nint)reader.ReadInt64());
          var frame = ArFrame.FromIntPtr((nint)reader.ReadInt64());
          var pixelX = reader.ReadSingle();
          var pixelY = reader.ReadSingle();
        
          // Execute procedure
          using var list = new ArHitResultList(session);
          PInvoke.ArFrame_hitTest(session, frame, pixelX, pixelY, list);
          
          // Serialize and send results
          using (new ResponseSender(ResponseId.ArFrame_hitTest, out var writer)) {
            Serialize(writer, session, list);
          }
        }
      }

      public static void ArSession_create(MessageEventArgs args) {
        var status = ArSession.Create(out var session);
        
        using (new ResponseSender(ResponseId.ArSession_create, out var writer)) {
          Serialize(writer, status);
          writer.Write(session.ToIntPtr());
        }
      }
    }
    
    public void Init() {
      PlayerConnection.instance.Register(MessageId.ArSession_create, Rpc.ArSession_create);
      PlayerConnection.instance.Register(MessageId.ArFrame_hitTest, Rpc.ArFrame_hitTest);
    }
    
    public void OnAfterUpdate(ArSession session, ArFrame frame) {
      
    }
  }
}

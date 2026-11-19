using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using Mekin.ArCore.Interop;

namespace Mekin.ArCore {
  partial class Remote {
    Dictionary<IntPtr, object> _objects = new();

    T As<T>(IntPtr ptr) where T : class => _objects.GetValueOrDefault(ptr) as T;

    T GetOrCreate<T>(IntPtr ptr) where T : class, new() {
      if (_objects.TryGetValue(ptr, out var obj)) {
        if (obj is T existingObj) {
          return existingObj;
        }
      }
      
      var newObj =  new T();
      _objects.Add(ptr, newObj);
      return newObj;
    }

    T GetOrThrow<T>(IntPtr ptr) where T : class {
      if (_objects.TryGetValue(ptr, out var obj)) {
        if (obj is T t) {
          return t;
        }

        throw new InvalidOperationException(
          $"The pointer {ptr} exists but is the wrong type ({obj.GetType()} but expected {typeof(T)})");
      }

      throw new InvalidOperationException($"The pointer {ptr} does not exist.");
    }

    public static UnityEngine.Pose DeserializePose(BinaryReader reader) {
      return new() {
        rotation = new(reader.ReadSingle(), reader.ReadSingle(), -reader.ReadSingle(), -reader.ReadSingle()),
        position = new(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle())
      };
    }
    
    public static unsafe T Deserialize<T>(BinaryReader reader) where T : unmanaged {
      var value = default(T);
      var span = new Span<byte>(&value, sizeof(T));
      var bytesRead = reader.Read(span);
      if (bytesRead != sizeof(T)) {
        throw new InvalidOperationException(
          $"Data mismatch for {typeof(T)}. Expected to read {sizeof(T)} bytes but only read {bytesRead}.");
      }

      return value;
    }

    public static unsafe T[] Deserialize<T>(BinaryReader reader, int count) where T : unmanaged {
      var array = new T[count];
      fixed (T* dest = array) {
        var bytesRead = reader.Read(new Span<byte>(dest, sizeof(T) * count));
        if (bytesRead < sizeof(T) * count) {
          throw new InvalidOperationException(
            $"Data mismatch for {typeof(T)}. Expected to read {sizeof(T) * count} bytes but only read {bytesRead}.");
        }
      }

      return array;
    }

    public static void Deserialize(byte[] data, WorldEmulator.Frame frame) {
      using (var inputStream = new MemoryStream(data))
      using (var deflateStream = new DeflateStream(inputStream, CompressionMode.Decompress))
      using (var bufferedStream = new BufferedStream(deflateStream, 8192))
      using (var reader = new BinaryReader(bufferedStream)) {
        Deserialize(reader, frame);
      }
    }

    public static void Deserialize(BinaryReader reader, WorldEmulator.Frame frame) {
      frame.Timestamp = reader.ReadInt64();
      frame.AndroidSensorPose = Deserialize<WorldEmulator.NativePose>(reader);
      frame.PointCloudState = Deserialize<ArStatus>(reader);
      if (frame.PointCloudState == ArStatus.Success) {
        frame.PointCloud = new() {
          Timestamp = reader.ReadInt64(),
        };

        var numberOfPoints = reader.ReadInt32();
        frame.PointCloud.Data = Deserialize<WorldEmulator.Vec3>(reader, numberOfPoints);
        frame.PointCloud.Ids = Deserialize<int>(reader, numberOfPoints);
      } else {
        frame.PointCloud = null;
      }
    }
  }
}

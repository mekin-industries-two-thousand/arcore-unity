using System;
using System.IO;
using Mekin.ArCore.Interop;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace Mekin.ArCore {
  partial class Remote {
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

    public static void Deserialize(BinaryReader reader, Emulator.Frame frame) {
      frame.Timestamp = reader.ReadInt64();
      frame.AndroidSensorPose = Deserialize<Emulator.NativePose>(reader);
      frame.PointCloudState = Deserialize<ArStatus>(reader);
      if (frame.PointCloudState == ArStatus.Success) {
        frame.PointCloud = new() {
          Timestamp = reader.ReadInt64(),
        };

        var numberOfPoints = reader.ReadInt32();
        frame.PointCloud.Data = Deserialize<Emulator.Vec3>(reader, numberOfPoints);
        frame.PointCloud.Ids = Deserialize<int>(reader, numberOfPoints);
      } else {
        frame.PointCloud = null;
      }
    }
  }
}

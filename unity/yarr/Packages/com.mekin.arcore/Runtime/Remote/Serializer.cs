using System;
using System.IO;
using System.IO.Compression;
using Mekin.ArCore.Interop;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace Mekin.ArCore {
  partial class Remote {
    public static unsafe void Serialize<T>(BinaryWriter writer, T* ptr, int count) where T : unmanaged =>
      writer.Write(new ReadOnlySpan<byte>(ptr, sizeof(T) * count));

    public static unsafe void Serialize<T>(BinaryWriter writer, ReadOnlySpan<T> span) where T : unmanaged {
      fixed (T* ptr = span) {
        writer.Write(new ReadOnlySpan<byte>(ptr, sizeof(T) * span.Length));
      }
    }

    public static unsafe void SerializeWithLength<T>(BinaryWriter writer, ReadOnlySpan<T> span) where T : unmanaged {
      fixed (T* ptr = span) {
        writer.Write(span.Length);
        writer.Write(new ReadOnlySpan<byte>(ptr, sizeof(T) * span.Length));
      }
    }

    public static unsafe void Serialize(BinaryWriter writer, ArSession session, ArPose pose) {
      var poseRaw = stackalloc float[7];
      pose.GetPoseRaw(session, poseRaw);
      Serialize(writer, poseRaw, 7);
    }

    public static unsafe void SerializePolygon(BinaryWriter writer, ArSession session, ArPlane plane) {
      var count = plane.GetPolygonSize(session);
      var polygon = stackalloc float[count];
      plane.GetPolygon(session, polygon);
      writer.Write(count);
      Serialize(writer, polygon, count);
    }

    public static ArTrackableList.Enumerable<T> BeginSerializeTrackable<T>(BinaryWriter writer, ArSession session, ArFrame frame,
      ArTrackableList trackableList) where T : struct, ITrackable, IObject<T> {
      var trackableType = default(T).InstanceStaticTrackableType;
      Serialize(writer, trackableType);
      frame.GetUpdatedTrackables(session, trackableType, trackableList);
      writer.Write(trackableList.GetSize(session));
      return trackableList.ToEnumerable<T>(session);
    }

    public static void Serialize<T>(BinaryWriter writer, T enumValue) where T : struct, Enum =>
      writer.Write(UnsafeUtility.EnumToInt(enumValue));

    public static unsafe void SerializeAndReleaseString(BinaryWriter writer, sbyte* str) {
      try {
        var c = str;
        do {
          // We want this to include the null terminator, so put the while at the end
          writer.Write(*c);
        } while (*c++ != 0);
      } finally {
        PInvoke.ArString_release(str);
      }
    }

    public static unsafe void Serialize(BinaryWriter writer, ArSession session, ArLightEstimate lightEstimate) {
      var floats = stackalloc float[27];

      Serialize(writer, lightEstimate.GetState(session));
      writer.Write(lightEstimate.GetTimestamp(session));
      writer.Write(lightEstimate.GetPixelIntensity(session));

      lightEstimate.GetColorCorrection(session, floats);
      Serialize(writer, floats, 4);

      lightEstimate.GetEnvironmentalHdrMainLightDirection(session, floats);
      Serialize(writer, floats, 3);

      lightEstimate.GetEnvironmentalHdrMainLightIntensity(session, floats);
      Serialize(writer, floats, 3);

      lightEstimate.GetEnvironmentalHdrAmbientSphericalHarmonics(session, floats);
      Serialize(writer, floats, 27);
    }

    public struct Input {
      public float cameraNear;
      public float cameraFar;
    }

    public static byte[] Serialize(in Input input, ArSession session, ArFrame frame) {
      using (var memoryStream = new MemoryStream()) {
        using (var deflateStream = new DeflateStream(memoryStream, System.IO.Compression.CompressionLevel.Fastest)) 
        // 8KB buffer size protects the compressor from tiny, fragmented writes
        using (var bufferedStream = new BufferedStream(deflateStream, 8192))
        using (var writer = new BinaryWriter(bufferedStream)) {
          Serialize(writer, input, session, frame);
          writer.Flush();
        }

        return memoryStream.ToArray();
      }
    }
    
    public static void Serialize(BinaryWriter writer, ArSession session, ArHitResultList hitResultList) {
      writer.Write(hitResultList.GetSize(session));
      using var pose = new ArPose(session, Pose.identity);
      foreach (var hitResult in hitResultList.ToEnumerable(session)) {
        writer.Write(hitResult.GetDistance(session));
        hitResult.GetHitPose(session, pose);
        Serialize(writer, session, pose);
        using var trackable = hitResult.AcquireTrackable(session);
        writer.Write(trackable.ToIntPtr());
      }
    }

    public static unsafe void Serialize(BinaryWriter writer, in Input input, ArSession session, ArFrame frame) {
      using var pose = new ArPose(session, Pose.identity);

      writer.Write(frame.GetTimestamp(session));

      frame.GetAndroidSensorPose(session, pose);
      Serialize(writer, session, pose);

      var status = frame.AcquirePointCloud(session, out var pointCloud);
      using (pointCloud) {
        Serialize(writer, status);
        if (status == ArStatus.Success) {
          writer.Write(pointCloud.GetTimestamp(session));
          writer.Write(pointCloud.GetNumberOfPoints(session));
          Serialize(writer, pointCloud.GetDataSpan(session));
          Serialize(writer, pointCloud.GetPointIdsSpan(session));
        }
      }

      using (var camera = frame.AcquireCamera(session)) {
        Serialize(writer, camera.GetTrackingState(session));
        Serialize(writer, camera.GetTrackingFailureReason(session));

        camera.GetPose(session, pose);
        Serialize(writer, session, pose);

        camera.GetDisplayOrientedPose(session, pose);
        Serialize(writer, session, pose);

        var matrix = stackalloc float[16];
        camera.GetProjectionMatrix(session, input.cameraNear, input.cameraFar, matrix);
        Serialize(writer, matrix, 16);

        camera.GetViewMatrix(session, matrix);
        Serialize(writer, matrix, 16);

        using (var intrinsics = new ArCameraIntrinsics(session)) {
          for (var i = 0; i < 2; i++) {
            if (i == 0) {
              camera.GetImageIntrinsics(session, intrinsics);
            } else {
              camera.GetTextureIntrinsics(session, intrinsics);
            }

            intrinsics.GetImageDimensions(session, out var width, out var height);
            writer.Write(width);
            writer.Write(height);

            intrinsics.GetFocalLength(session, out var fx, out var fy);
            writer.Write(fx);
            writer.Write(fy);

            intrinsics.GetPrincipalPoint(session, out var cx, out var cy);
            writer.Write(cx);
            writer.Write(cy);
          }
        }
      }

      using (var lightEstimate = new ArLightEstimate(session)) {
        frame.GetLightEstimate(session, lightEstimate);
        Serialize(writer, session, lightEstimate);
      }

      using (var anchorList = new ArAnchorList(session)) {
        frame.GetUpdatedAnchors(session, anchorList);
        writer.Write(anchorList.GetSize(session));
        foreach (var anchor in anchorList.ToEnumerable(session)) {
          using (anchor) {
            writer.Write(anchor.ToIntPtr());
            Serialize(writer, anchor.GetTrackingState(session));
            anchor.GetPose(session, pose);
            Serialize(writer, session, pose);
          }
        }
      }

      using (var trackableList = new ArTrackableList(session)) {
        foreach (var plane in BeginSerializeTrackable<ArPlane>(writer, session, frame, trackableList)) {
          using (plane) {
            writer.Write(plane.ToIntPtr());
            Serialize(writer, ((ArTrackable) plane).GetTrackingState(session));
            plane.GetCenterPose(session, pose);
            Serialize(writer, session, pose);
            writer.Write(plane.GetExtentX(session));
            writer.Write(plane.GetExtentZ(session));
            SerializePolygon(writer, session, plane);
          }
        }

        foreach (var point in BeginSerializeTrackable<ArPoint>(writer, session, frame, trackableList)) {
          using (point) {
            writer.Write(point.ToIntPtr());
            Serialize(writer, ((ArTrackable) point).GetTrackingState(session));
            point.GetPose(session, pose);
            Serialize(writer, session, pose);
            Serialize(writer, point.GetOrientationMode(session));
          }
        }

        foreach (var instantPlacementPoint in BeginSerializeTrackable<ArInstantPlacementPoint>(writer, session, frame,
                   trackableList)) {
          using (instantPlacementPoint) {
            writer.Write(instantPlacementPoint.ToIntPtr());
            Serialize(writer, ((ArTrackable) instantPlacementPoint).GetTrackingState(session));
            instantPlacementPoint.GetPose(session, pose);
            Serialize(writer, session, pose);
            Serialize(writer, instantPlacementPoint.GetTrackingMethod(session));
          }
        }

        foreach (var image in BeginSerializeTrackable<ArAugmentedImage>(writer, session, frame, trackableList)) {
          using (image) {
            writer.Write(image.ToIntPtr());
            Serialize(writer, image.GetTrackingMethod(session));
            image.GetCenterPose(session, pose);
            Serialize(writer, session, pose);
            writer.Write(image.GetExtentX(session));
            writer.Write(image.GetExtentZ(session));
            writer.Write(image.GetIndex(session));
            SerializeAndReleaseString(writer, image.AcquireName(session));
          }
        }

        foreach (var face in BeginSerializeTrackable<ArAugmentedFace>(writer, session, frame, trackableList)) {
          using (face) {
            writer.Write(face.ToIntPtr());
            face.GetCenterPose(session, pose);
            Serialize(writer, session, pose);

            SerializeWithLength(writer, face.GetMeshVertices(session));
            SerializeWithLength(writer, face.GetMeshNormals(session));
            SerializeWithLength(writer, face.GetMeshTextureCoordinates(session));
            SerializeWithLength(writer, face.GetMeshTriangleIndices(session));

            face.GetRegionPose(session, ArAugmentedFaceRegionType.NoseTip, pose);
            Serialize(writer, session, pose);

            face.GetRegionPose(session, ArAugmentedFaceRegionType.ForeheadLeft, pose);
            Serialize(writer, session, pose);

            face.GetRegionPose(session, ArAugmentedFaceRegionType.ForeheadRight, pose);
            Serialize(writer, session, pose);
          }
        }
      }
    }
  }
}

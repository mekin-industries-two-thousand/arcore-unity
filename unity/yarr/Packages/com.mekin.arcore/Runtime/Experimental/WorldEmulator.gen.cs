// Copyright (c) 2026 Mekin Enterprises, LLC
// 
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
// 
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
// 
// THE SOFTWARE IS PROVIDED "AS-IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.

using Mekin.ArCore.Interop;

namespace Mekin.ArCore {
  public partial class WorldEmulator : Emulator {
    public partial class Config : ValueType<Config, ArConfig> {
      public static implicit operator Config(ArConfig obj) => From(obj);
    }

    public partial class CameraConfig : ValueType<CameraConfig, ArCameraConfig> {
      public static implicit operator CameraConfig(ArCameraConfig obj) => From(obj);
    }

    public partial class CameraConfigFilter : ValueType<CameraConfigFilter, ArCameraConfigFilter> {
      public static implicit operator CameraConfigFilter(ArCameraConfigFilter obj) => From(obj);
    }

    public partial class RecordingConfig : ValueType<RecordingConfig, ArRecordingConfig> {
      public static implicit operator RecordingConfig(ArRecordingConfig obj) => From(obj);
    }

    public partial class Track : ValueType<Track, ArTrack> {
      public static implicit operator Track(ArTrack obj) => From(obj);
    }

    public partial class Session : ValueType<Session, ArSession> {
      public static implicit operator Session(ArSession obj) => From(obj);
    }

    public partial class Pose : ValueType<Pose, ArPose> {
      public static implicit operator Pose(ArPose obj) => From(obj);
    }

    public partial class Camera : ReferenceType<Camera, ArCamera> {
      public static implicit operator Camera(ArCamera obj) => From(obj);
    }

    public partial class CameraIntrinsics : ValueType<CameraIntrinsics, ArCameraIntrinsics> {
      public static implicit operator CameraIntrinsics(ArCameraIntrinsics obj) => From(obj);
    }

    public partial class Frame : ValueType<Frame, ArFrame> {
      public static implicit operator Frame(ArFrame obj) => From(obj);
    }

    public partial class LightEstimate : ValueType<LightEstimate, ArLightEstimate> {
      public static implicit operator LightEstimate(ArLightEstimate obj) => From(obj);
    }

    public partial class PointCloud : ReferenceType<PointCloud, ArPointCloud> {
      public static implicit operator PointCloud(ArPointCloud obj) => From(obj);
    }

    public partial class ImageMetadata : ReferenceType<ImageMetadata, ArImageMetadata> {
      public static implicit operator ImageMetadata(ArImageMetadata obj) => From(obj);
    }

    public partial class Image : ReferenceType<Image, ArImage> {
      public static implicit operator Image(ArImage obj) => From(obj);
    }

    public partial class Trackable : ReferenceType<Trackable, ArTrackable> {
      public static implicit operator Trackable(ArTrackable obj) => From(obj);
    }

    public partial class TrackData : ReferenceType<TrackData, ArTrackData> {
      public static implicit operator TrackData(ArTrackData obj) => From(obj);
    }

    public partial class Plane : Trackable<Plane, ArPlane> {
      public static implicit operator Plane(ArPlane obj) => From(obj);
      public override ArTrackableType TrackableType => ArTrackableType.Plane;
    }

    public partial class Point : Trackable<Point, ArPoint> {
      public static implicit operator Point(ArPoint obj) => From(obj);
      public override ArTrackableType TrackableType => ArTrackableType.Point;
    }

    public partial class DepthPoint : Trackable<DepthPoint, ArDepthPoint> {
      public static implicit operator DepthPoint(ArDepthPoint obj) => From(obj);
      public override ArTrackableType TrackableType => ArTrackableType.DepthPoint;
    }

    public partial class InstantPlacementPoint : Trackable<InstantPlacementPoint, ArInstantPlacementPoint> {
      public static implicit operator InstantPlacementPoint(ArInstantPlacementPoint obj) => From(obj);
      public override ArTrackableType TrackableType => ArTrackableType.InstantPlacementPoint;
    }

    public partial class AugmentedImage : Trackable<AugmentedImage, ArAugmentedImage> {
      public static implicit operator AugmentedImage(ArAugmentedImage obj) => From(obj);
      public override ArTrackableType TrackableType => ArTrackableType.AugmentedImage;
    }

    public partial class AugmentedFace : Trackable<AugmentedFace, ArAugmentedFace> {
      public static implicit operator AugmentedFace(ArAugmentedFace obj) => From(obj);
      public override ArTrackableType TrackableType => ArTrackableType.Face;
    }

    public partial class StreetscapeGeometry : Trackable<StreetscapeGeometry, ArStreetscapeGeometry> {
      public static implicit operator StreetscapeGeometry(ArStreetscapeGeometry obj) => From(obj);
      public override ArTrackableType TrackableType => ArTrackableType.StreetscapeGeometry;
    }

    public partial class Earth : Trackable<Earth, ArEarth> {
      public static implicit operator Earth(ArEarth obj) => From(obj);
      public override ArTrackableType TrackableType => ArTrackableType.Earth;
    }

    public partial class GeospatialPose : ValueType<GeospatialPose, ArGeospatialPose> {
      public static implicit operator GeospatialPose(ArGeospatialPose obj) => From(obj);
    }

    public partial class AugmentedImageDatabase : ValueType<AugmentedImageDatabase, ArAugmentedImageDatabase> {
      public static implicit operator AugmentedImageDatabase(ArAugmentedImageDatabase obj) => From(obj);
    }

    public partial class Anchor : ReferenceType<Anchor, ArAnchor> {
      public static implicit operator Anchor(ArAnchor obj) => From(obj);
    }

    public partial class Mesh : ReferenceType<Mesh, ArMesh> {
      public static implicit operator Mesh(ArMesh obj) => From(obj);
    }

    public partial class HitResult : ValueType<HitResult, ArHitResult> {
      public static implicit operator HitResult(ArHitResult obj) => From(obj);
    }

    public partial class Future : ReferenceType<Future, ArFuture> {
      public static implicit operator Future(ArFuture obj) => From(obj);
    }

    public partial class HostCloudAnchorFuture : Future<HostCloudAnchorFuture, ArHostCloudAnchorFuture> {
      public static implicit operator HostCloudAnchorFuture(ArHostCloudAnchorFuture obj) => From(obj);
    }

    public partial class ResolveCloudAnchorFuture : Future<ResolveCloudAnchorFuture, ArResolveCloudAnchorFuture> {
      public static implicit operator ResolveCloudAnchorFuture(ArResolveCloudAnchorFuture obj) => From(obj);
    }

    public partial class ResolveAnchorOnTerrainFuture : Future<ResolveAnchorOnTerrainFuture, ArResolveAnchorOnTerrainFuture> {
      public static implicit operator ResolveAnchorOnTerrainFuture(ArResolveAnchorOnTerrainFuture obj) => From(obj);
    }

    public partial class ResolveAnchorOnRooftopFuture : Future<ResolveAnchorOnRooftopFuture, ArResolveAnchorOnRooftopFuture> {
      public static implicit operator ResolveAnchorOnRooftopFuture(ArResolveAnchorOnRooftopFuture obj) => From(obj);
    }

    public partial class VpsAvailabilityFuture : Future<VpsAvailabilityFuture, ArVpsAvailabilityFuture> {
      public static implicit operator VpsAvailabilityFuture(ArVpsAvailabilityFuture obj) => From(obj);
    }
  }
}

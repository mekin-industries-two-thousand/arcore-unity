using UnityEngine;

namespace Mekin.ArCore {
  public static class Util {
    // Adapted from https://github.com/google-ar/arcore-android-sdk/blob/main/samples/hello_ar_c/app/src/main/cpp/hello_ar_application.cc#L505-L532
    public static Matrix4x4 ComputeDisplayTransform(ArSession session, ArFrame frame) {
      unsafe {
        var ndcBasis = stackalloc Vector2[3];
        ndcBasis[0] = Vector2.zero;
        ndcBasis[1] = new(1, 0);
        ndcBasis[2] = new(0, 1);

        var affine = stackalloc Vector2[3];

        frame.TransformCoordinates2d(
          session,
          ArCoordinates2dType.OpenglNormalizedDeviceCoordinates,
          new(ndcBasis, 3),
          ArCoordinates2dType.TextureNormalized,
          new(affine, 3));

        var uv = affine[0];
        var xaxis = affine[1];
        var yaxis = affine[2];

        var displayTransform = Matrix4x4.identity;
        displayTransform.m00 = xaxis.x - uv.x;
        displayTransform.m01 = yaxis.x - uv.x;
        displayTransform.m03 = uv.x;

        displayTransform.m10 = xaxis.y - uv.y;
        displayTransform.m11 = yaxis.y - uv.y;
        displayTransform.m13 = uv.y;

        return displayTransform;
      }
    }
  }
}

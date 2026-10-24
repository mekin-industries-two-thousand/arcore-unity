using UnityEngine;

namespace Mekin.ArCore {
  public static class Util {
    // Adapted from https://github.com/google-ar/arcore-android-sdk/blob/main/samples/hello_ar_c/app/src/main/cpp/hello_ar_application.cc#L505-L532
    public static Matrix4x4 ComputeDisplayTransform(ArSession session, ArFrame frame) {
      unsafe {
        var basis = stackalloc Vector2[3];
        basis[0] = new(0, 1);
        basis[1] = new(1, 1);
        basis[2] = new(0, 0);

        var affine = stackalloc Vector2[3];

        frame.TransformCoordinates2d(
          session,
          ArCoordinates2dType.ViewNormalized,
          new(basis, 3),
          ArCoordinates2dType.TextureNormalized,
          new(affine, 3));

        var origin = affine[0];
        var xaxis = affine[1];
        var yaxis = affine[2];

        var displayTransform = Matrix4x4.identity;
        displayTransform.m00 = xaxis.x - origin.x;
        displayTransform.m01 = yaxis.x - origin.x;
        displayTransform.m03 = origin.x;

        displayTransform.m10 = xaxis.y - origin.y;
        displayTransform.m11 = yaxis.y - origin.y;
        displayTransform.m13 = origin.y;

        return displayTransform;
      }
    }
  }
}

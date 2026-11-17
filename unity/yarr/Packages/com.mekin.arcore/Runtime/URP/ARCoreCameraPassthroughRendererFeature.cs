using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering.RenderGraphModule;
using AOT;
using Mekin.ArCore.Interop;

namespace Mekin.ArCore {
  public class ARCoreCameraPassthroughRendererFeature : ScriptableRendererFeature {
    static readonly int s_Texture = Shader.PropertyToID("_ArCameraTexture");
    static readonly int s_DisplayTransform = Shader.PropertyToID("_DisplayTransform");
    static readonly int s_CrossFade = Shader.PropertyToID("_CrossFade");

    public const string DefaultMaterialPath = "Packages/com.mekin.arcore/Runtime/URP/ARCoreCameraPassthrough.mat";

    [SerializeField] Settings _settings;

    RenderPass _scriptablePass;

    Texture2D _cameraTexture;

    // Called every frame
    public void UpdateTextureParameters(int width, int height, IntPtr nativeTex, in Matrix4x4 displayTransform) {
      if (nativeTex == IntPtr.Zero)
        throw new ArgumentNullException(nameof(nativeTex));

      if (_cameraTexture == null || _cameraTexture.width != width || _cameraTexture.height != height) {
        if (_cameraTexture) {
          Destroy(_cameraTexture);
        }

        Debug.Log($"Creating external texture");
        _cameraTexture = Texture2D.CreateExternalTexture(
          width,
          height,
          TextureFormat.RGBA32,
          mipChain: false,
          linear: true,
          nativeTex);

        _cameraTexture.wrapMode = TextureWrapMode.Clamp;
        _cameraTexture.filterMode = FilterMode.Bilinear;
        _cameraTexture.hideFlags = HideFlags.HideAndDontSave;
      } else {
        _cameraTexture.UpdateExternalTexture(nativeTex);
      }

      if (_scriptablePass != null) {
        _scriptablePass.NativeTex = nativeTex;
        _scriptablePass.Texture = _cameraTexture;
        _scriptablePass.DisplayTransform = displayTransform;
      }
    }

    /// <inheritdoc/>
    public override void Create() {
      if (_settings == null) {
        _settings = new Settings();
      }

#if UNITY_EDITOR
      if (_settings.PassthroughMaterial == null) {
        _settings.PassthroughMaterial = UnityEditor.AssetDatabase.LoadAssetAtPath<Material>(DefaultMaterialPath);
      }
#endif

      _scriptablePass = new RenderPass(_settings);
      _scriptablePass.renderPassEvent = RenderPassEvent.BeforeRenderingOpaques;
    }

    // Here you can inject one or multiple render passes in the renderer.
    // This method is called when setting up the renderer once per-camera.
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) {
      renderer.EnqueuePass(_scriptablePass);
    }

    // Use this class to pass around settings from the feature to the pass
    [Serializable]
    public class Settings {
      public Material PassthroughMaterial;
      public float FadeInSeconds = 2;
    }

    class RenderPass : ScriptableRenderPass {
      float? _startTime;

      public IntPtr NativeTex;

      public Matrix4x4 DisplayTransform;

      public Texture Texture;

      public readonly MaterialPropertyBlock Properties = new();

      readonly Settings _settings;

      public RenderPass(Settings settings) {
        _settings = settings;
      }

      // This class stores the data needed by the RenderGraph pass.
      // It is passed as a parameter to the delegate function that executes the RenderGraph pass.
      class PassData {
        public Material PassthroughMaterial;
        public MaterialPropertyBlock Properties;
        public Texture Texture;
        public Matrix4x4 DisplayTransform;
        public float CrossFade;
      }

      [DllImport("GLESv3", EntryPoint = "glActiveTexture")]
      public static extern void glActiveTexture(int textureUnit);

      [DllImport("GLESv3", EntryPoint = "glBindTexture")]
      public static extern void glBindTexture(int target, uint texture);

      delegate void UnityRenderingEventWithDataCallback(int eventId, nint data);

      static UnityRenderingEventWithDataCallback _renderingCallback = BindGlTexture;

      [MonoPInvokeCallback(typeof(UnityRenderingEventWithDataCallback))]
      static void BindGlTexture(int slot, nint texture) {
        const int GL_TEXTURE0 = 0x84C0;
        const int GL_TEXTURE_2D = 0x0DE1;
        const int GL_TEXTURE_EXTERNAL_OES = 0x8D65;

        OpenGL.LogErrors("existing");

        glActiveTexture(GL_TEXTURE0 + slot);
        OpenGL.LogErrors("glActiveTexture");

        glBindTexture(GL_TEXTURE_2D, 0);
        OpenGL.LogErrors("glBindTexture_0");

        glBindTexture(GL_TEXTURE_EXTERNAL_OES, (uint)texture);
        OpenGL.LogErrors("glBindTexture_oes");
      }

      // This static method is passed as the RenderFunc delegate to the RenderGraph render pass.
      // It is used to execute draw commands.
      static void ExecutePass(PassData data, RasterGraphContext context) {
        var p = data.Properties;
        p.SetTexture(s_Texture, data.Texture);
        p.SetMatrix(s_DisplayTransform, data.DisplayTransform);
        p.SetFloat(s_CrossFade, data.CrossFade);

        //Blitter.BlitTexture(context.cmd, new(1, 1), data.PassthroughMaterial, pass: 0);
        context.cmd.DrawProcedural(Matrix4x4.identity, data.PassthroughMaterial, 0, MeshTopology.Triangles, 3, 1, p);
      }

      // RecordRenderGraph is where the RenderGraph handle can be accessed, through which render passes can be added to the graph.
      // FrameData is a context container through which URP resources can be accessed and managed.
      public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) {
        const string passName = "CameraBlitPass";

        if (NativeTex == IntPtr.Zero) return;
        if (_startTime == null) {
          _startTime = Time.time;
        }

        var resourceData = frameData.Get<UniversalResourceData>();

        // This adds a raster render pass to the graph, specifying the name and the data type that will be passed to the ExecutePass function.
        using (var builder = renderGraph.AddRasterRenderPass<PassData>(passName, out var passData)) {
          passData.PassthroughMaterial = _settings.PassthroughMaterial;
          passData.DisplayTransform = DisplayTransform;
          passData.Properties = Properties;
          passData.Texture = Texture;

          if (_settings.FadeInSeconds > 0) {
            passData.CrossFade = Mathf.Min(_settings.FadeInSeconds, Time.time - _startTime.Value) /
                                 _settings.FadeInSeconds;
          } else {
            passData.CrossFade = 1;
          }

          builder.SetRenderAttachment(resourceData.cameraColor, index: 0, AccessFlags.Write);
          builder.SetRenderAttachment(resourceData.activeColorTexture, index: 0);
          builder.AllowPassCulling(false);
          builder.SetRenderFunc((PassData data, RasterGraphContext context) => ExecutePass(data, context));
        }
      }
    }
  }
}

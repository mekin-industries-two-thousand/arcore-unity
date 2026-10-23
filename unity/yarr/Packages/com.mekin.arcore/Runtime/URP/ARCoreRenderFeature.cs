using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering.RenderGraphModule;

namespace Mekin.ArCore {
  public class ARCoreRenderFeature : ScriptableRendererFeature {
    static readonly int s_displayTransformMatrix = Shader.PropertyToID("_DisplayTransform");
    static readonly int s_blitTexture = Shader.PropertyToID("_BlitTexture");
    static readonly int s_arCameraTex = Shader.PropertyToID("_ARCameraTex");
    static readonly int s_Value = Shader.PropertyToID("_Value");

    [SerializeField] Settings _settings;

    RenderPass _scriptablePass;

    // Called every frame
    public void UpdateTextureParameters(int width, int height, uint textureName, in Matrix4x4 displayTransform) {
      if (_scriptablePass != null) {
        if (_scriptablePass.CameraTexture == null ||
            _scriptablePass.CameraTexture.width != width ||
            _scriptablePass.CameraTexture.height != height) {
          _scriptablePass.CameraTexture =
            Texture2D.CreateExternalTexture(width, height, TextureFormat.RGB24, mipChain: false, linear: false, (nint)textureName);
        } else {
          _scriptablePass.CameraTexture.UpdateExternalTexture((nint)textureName);
        }

        _scriptablePass.DisplayTransform = displayTransform;
      }
    }

    /// <inheritdoc/>
    public override void Create() {
      _scriptablePass = new RenderPass(_settings);

      // Configures where the render pass should be injected.
      _scriptablePass.renderPassEvent = RenderPassEvent.BeforeRenderingOpaques;

      // You can request URP color texture and depth buffer as inputs by uncommenting the line below,
      // URP will ensure copies of these resources are available for sampling before executing the render pass.
      // Only uncomment it if necessary, it will have a performance impact, especially on mobiles and other TBDR GPUs where it will break render passes.
      //m_ScriptablePass.ConfigureInput(ScriptableRenderPassInput.Color | ScriptableRenderPassInput.Depth);

      // You can request URP to render to an intermediate texture by uncommenting the line below.
      // Use this option for passes that do not support rendering directly to the backbuffer.
      // Only uncomment it if necessary, it will have a performance impact, especially on mobiles and other TBDR GPUs where it will break render passes.
      //m_ScriptablePass.requiresIntermediateTexture = true;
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
      public Texture2D TestTexture;
    }

    class RenderPass : ScriptableRenderPass {
      Material _passthroughMaterial;
      Texture2D _testTexture;

      public Texture2D CameraTexture;

      public Matrix4x4 DisplayTransform;

      readonly Settings _settings;

      public RenderPass(Settings settings) {
        _settings = settings;
        _passthroughMaterial = settings.PassthroughMaterial;
        _testTexture = settings.TestTexture;
      }

      // This class stores the data needed by the RenderGraph pass.
      // It is passed as a parameter to the delegate function that executes the RenderGraph pass.
      class PassData {
        public Material PassthroughMaterial;
        public TextureHandle TextureHandle;
        public Matrix4x4 DisplayTransform;
        public uint TextureName;
        public float Value;
      }

      [DllImport("GLESv3", EntryPoint = "glActiveTexture")]
      public static extern void glActiveTexture(int textureUnit);

      [DllImport("GLESv3", EntryPoint = "glBindTexture")]
      public static extern void glBindTexture(int target, uint texture);

      // This static method is passed as the RenderFunc delegate to the RenderGraph render pass.
      // It is used to execute draw commands.
      static void ExecutePass(PassData data, RasterGraphContext context) {
        const int GL_TEXTURE0 = 0x84C0;
        const int GL_TEXTURE_EXTERNAL_OES = 0x8D65;

        glActiveTexture(GL_TEXTURE0 + 1);
        glBindTexture(GL_TEXTURE_EXTERNAL_OES, data.TextureName);

        data.PassthroughMaterial.SetMatrix(s_displayTransformMatrix, data.DisplayTransform);
        data.PassthroughMaterial.SetFloat(s_Value, data.Value);
        data.PassthroughMaterial.SetTexture("_BlitTexture", data.TextureHandle);
        data.PassthroughMaterial.SetTexture(s_arCameraTex, data.TextureHandle);
        context.cmd.SetGlobalTexture("_BlitTexture", data.TextureHandle);
        context.cmd.SetGlobalTexture(s_arCameraTex, data.TextureHandle);
        Blitter.BlitTexture(context.cmd, data.TextureHandle, new Vector4(1, 1), data.PassthroughMaterial, pass: 0);
      }

      // RecordRenderGraph is where the RenderGraph handle can be accessed, through which render passes can be added to the graph.
      // FrameData is a context container through which URP resources can be accessed and managed.
      public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) {
        const string passName = "AR Passthrough Blit";

        if (CameraTexture == null) return;

        var resourceData = frameData.Get<UniversalResourceData>();

        // This adds a raster render pass to the graph, specifying the name and the data type that will be passed to the ExecutePass function.
        using (var builder = renderGraph.AddRasterRenderPass<PassData>(passName, out var passData)) {
          passData.PassthroughMaterial = _passthroughMaterial;
          passData.DisplayTransform = DisplayTransform;
          passData.TextureHandle = renderGraph.ImportTexture(RTHandles.Alloc(CameraTexture));
          passData.TextureName = (uint)CameraTexture.GetNativeTexturePtr();
          Debug.Log($"textureName = {passData.TextureName}");
          //passData.TextureName = (uint)_testTexture.GetNativeTexturePtr();
          passData.Value = Mathf.Pow(Mathf.Sin(Time.time), 2);

          builder.UseTexture(passData.TextureHandle, AccessFlags.Read);
          builder.SetRenderAttachment(resourceData.cameraColor, index: 0, AccessFlags.Write);

          // Assigns the ExecutePass function to the render pass delegate. This will be called by the render graph when executing the pass.
          builder.SetRenderFunc((PassData data, RasterGraphContext context) => ExecutePass(data, context));
        }
      }
    }
  }
}

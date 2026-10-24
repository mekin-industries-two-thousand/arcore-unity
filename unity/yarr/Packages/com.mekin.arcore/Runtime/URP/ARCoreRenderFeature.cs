using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering.RenderGraphModule;
using AOT;
using Mekin.ArCore.Interop;

namespace Mekin.ArCore {
  public class ARCoreRenderFeature : ScriptableRendererFeature {
    static readonly int s_DisplayTransform = Shader.PropertyToID("_DisplayTransform");
    static readonly int s_BlitTexture = Shader.PropertyToID("_BlitTexture");
    static readonly int s_ARCameraTex = Shader.PropertyToID("_ARCameraTex");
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
            Texture2D.CreateExternalTexture(width, height, TextureFormat.RGBA32, mipChain: false, linear: false, (nint)textureName);
          _scriptablePass.CameraTexture.wrapMode = TextureWrapMode.Clamp;
          _scriptablePass.CameraTexture.filterMode = FilterMode.Bilinear;
          _scriptablePass.CameraTexture.hideFlags = HideFlags.HideAndDontSave;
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
        public TextureHandle RegTextureHandle;
        public TextureHandle ExtTextureHandle;
        public Matrix4x4 DisplayTransform;
        public uint TextureName;
        public float Value;
      }

      [DllImport("GLESv3", EntryPoint = "glActiveTexture")]
      public static extern void glActiveTexture(int textureUnit);

      [DllImport("GLESv3", EntryPoint = "glBindTexture")]
      public static extern void glBindTexture(int target, uint texture);

      [DllImport("GLESv2", EntryPoint = "glGetError")]
      public static extern uint glGetError();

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
        context.cmd.SetGlobalMatrix(s_DisplayTransform, data.DisplayTransform);
        context.cmd.SetGlobalFloat(s_Value, data.Value);
        context.cmd.IssuePluginEventAndData(Marshal.GetFunctionPointerForDelegate(_renderingCallback), 1, (nint)data.TextureName);
        context.cmd.DrawProcedural(Matrix4x4.identity, data.PassthroughMaterial, 0, MeshTopology.Triangles, 3);
      }

      RTHandle _texture0;
      RTHandle _texture1;

      // RecordRenderGraph is where the RenderGraph handle can be accessed, through which render passes can be added to the graph.
      // FrameData is a context container through which URP resources can be accessed and managed.
      public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) {
        const string passName = "AR Passthrough Blit";

        if (CameraTexture == null) return;

        var resourceData = frameData.Get<UniversalResourceData>();

        if (_texture0 == null) {
          _texture0 = RTHandles.Alloc(_testTexture);
        }

        if (_texture1 == null) {
          _texture1 = RTHandles.Alloc(CameraTexture);
        }

        // This adds a raster render pass to the graph, specifying the name and the data type that will be passed to the ExecutePass function.
        using (var builder = renderGraph.AddRasterRenderPass<PassData>(passName, out var passData)) {
          passData.PassthroughMaterial = _passthroughMaterial;
          passData.DisplayTransform = DisplayTransform;
          passData.RegTextureHandle = renderGraph.ImportTexture(_texture0);
          //passData.ExtTextureHandle = renderGraph.ImportTexture(_texture1);
          passData.TextureName = (uint)CameraTexture.GetNativeTexturePtr();
          //Debug.Log($"textureName = {passData.TextureName}");
          //passData.TextureName = (uint)_testTexture.GetNativeTexturePtr();
          passData.Value = Mathf.Pow(Mathf.Sin(Time.time), 2);

          builder.UseTexture(passData.RegTextureHandle, AccessFlags.Read);
          //builder.UseTexture(passData.ExtTextureHandle, AccessFlags.Read);
          builder.SetRenderAttachment(resourceData.cameraColor, index: 0, AccessFlags.Write);

          // Assigns the ExecutePass function to the render pass delegate. This will be called by the render graph when executing the pass.
          builder.SetRenderFunc((PassData data, RasterGraphContext context) => ExecutePass(data, context));
        }
      }
    }
  }
}

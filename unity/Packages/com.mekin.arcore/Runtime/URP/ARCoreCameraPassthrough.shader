// ARCore camera passthrough for URP, with a GLSL path for OpenGL ES (external OES texture)
// and an HLSL path for Vulkan (RGBA texture from the Vulkan bridge).
//
// ShaderLab has no preprocessor outside program blocks and a pass can hold only one kind of
// program, so the two paths are separate SubShaders. Unity uses the first SubShader that
// has compiled code for the current graphics API.
//
// Everything the shader reads (_ArCameraTexture, _DisplayTransform, _CrossFade) is
// supplied per draw by ARCoreCameraPassthroughRendererFeature through a MaterialPropertyBlock,
// so there are deliberately no Properties here: a declared texture property would shadow it.
Shader "Mekin/ARCore/Camera Passthrough"
{
    Properties { }

    // ---------------------------------------------------------------- OpenGL ES 3 (GLSL)
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ArCameraBackground"
            ZTest Always
            ZWrite Off
            Cull Off
            Blend Off

            GLSLPROGRAM
            #pragma only_renderers gles3

            uniform mat4 _DisplayTransform;
            uniform float _CrossFade;

            // --- VERTEX SHADER ---
            #ifdef VERTEX
            #version 300 es

            out highp vec2 vs_CameraUv;

            void main()
            {
                float x = -1.0 + float((gl_VertexID & 1) << 2);
                float y = -1.0 + float((gl_VertexID & 2) << 1);
                // The display transform is affine, so applying it per vertex and letting the
                // rasterizer interpolate gives the same UVs as applying it per pixel, minus a
                // mat4 multiply for every fragment.
                vec2 screen = vec2(x * 0.5 + 0.5, y * 0.5 + 0.5);
                vs_CameraUv = (_DisplayTransform * vec4(screen, 0.0, 1.0)).xy;
                gl_Position = vec4(x, y, 0.0, 1.0);
            }
            #endif

            // --- FRAGMENT SHADER ---
            #ifdef FRAGMENT
            #version 300 es
            precision highp float;

            #extension GL_OES_EGL_image_external_essl3 : require
            layout(binding = 1) uniform samplerExternalOES _ArCameraTexture;

            in highp vec2 vs_CameraUv;
            layout(location = 0) out vec4 fragColor;

            void main()
            {
                // Sample camera texture
                vec3 rgb = texture(_ArCameraTexture, vs_CameraUv).rgb;

                // Apply fade-in effect
                rgb *= 1.0 - clamp(_CrossFade, 0.0, 1.0);

                fragColor = vec4(rgb, 1.0);
            }
            #endif

            ENDGLSL
        }
    }

    // ---------------------------------------------------------------- Vulkan and others (HLSL)
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ArCameraBackground"
            ZTest Always
            ZWrite Off
            Cull Off
            Blend Off

            HLSLPROGRAM
            #pragma exclude_renderers gles3
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

            TEXTURE2D(_ArCameraTexture);
            SAMPLER(sampler_ArCameraTexture);

            // Same matrix the GLSL path uses: uv = M * (sx, sy, 0, 1), with (sx, sy) running
            // 0..1 from the screen's bottom-left corner.
            float4x4 _DisplayTransform;
            float _CrossFade;

            // Set by URP per camera. x is -1 when the projection is flipped, which is the case
            // when rendering into an intermediate render texture.
            float4 _ProjectionParams;

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(uint vertexID : SV_VertexID)
            {
                Varyings o;
                o.positionCS = GetFullScreenTriangleVertexPosition(vertexID);
                // (0,0) is the top-left of the target on UNITY_UV_STARTS_AT_TOP platforms.
                o.uv = GetFullScreenTriangleTexCoord(vertexID);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                // The transform expects a bottom-left-origin screen position, like the GLSL
                // vs_TexCoord. Any vertical correction therefore belongs here, before the
                // transform: after it, the axes are rotated by the device orientation.
                //
                // Into an intermediate render texture (flipped projection, x < 0) the full-screen
                // triangle UV already has a bottom-left origin in screen terms. Straight into the
                // backbuffer it starts at the top, so flip it.
                float2 s = i.uv;
            #if UNITY_UV_STARTS_AT_TOP
                if (_ProjectionParams.x > 0.0) s.y = 1.0 - s.y;
            #endif

                float2 camUv = mul(_DisplayTransform, float4(s, 0.0, 1.0)).xy;

                // Sample camera texture
                half3 c = SAMPLE_TEXTURE2D_LOD(_ArCameraTexture, sampler_ArCameraTexture, camUv, 0).rgb;

                // Fade in over time
                c *= 1 - saturate(_CrossFade);

                // The camera image is sRGB-encoded video. In a Linear color space project
                // the camera target is sRGB, which encodes on write, so decode first.
            #ifndef UNITY_COLORSPACE_GAMMA
                c = SRGBToLinear(c);
            #endif

                return half4(c, 1.0);
            }
            ENDHLSL
        }
    }
}

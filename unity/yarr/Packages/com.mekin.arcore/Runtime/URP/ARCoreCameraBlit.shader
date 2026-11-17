// ARCore camera passthrough for URP, with a GLSL path for OpenGL ES (external OES texture)
// and an HLSL path for Vulkan (RGBA texture from the Vulkan bridge).
//
// ShaderLab has no preprocessor outside program blocks and a pass can hold only one kind of
// program, so the two paths are separate SubShaders. Unity uses the first SubShader that
// has compiled code for the current graphics API.
//
// Everything the shader reads (_ArCameraTexture, _DisplayTransform, _CrossFade, _ArFlipY) is
// supplied per draw by ArCameraBackgroundFeature through a MaterialPropertyBlock, so there
// are deliberately no Properties here: a declared texture property would shadow it.
Shader "Mekin/ARCore Camera Passthrough"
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

            out vec2 vs_TexCoord;

            void main()
            {
                float x = -1.0 + float((gl_VertexID & 1) << 2);
                float y = -1.0 + float((gl_VertexID & 2) << 1);
                vs_TexCoord = vec2(x * 0.5 + 0.5, y * 0.5 + 0.5);
                gl_Position = vec4(x, y, 0.0, 1.0);
            }
            #endif

            // --- FRAGMENT SHADER ---
            #ifdef FRAGMENT
            #version 300 es
            precision highp float;
            precision highp int;

            #extension GL_OES_EGL_image_external_essl3 : require
            layout(binding = 1) uniform samplerExternalOES _ArCameraTexture;

            in vec2 vs_TexCoord;
            layout(location = 0) out vec4 fragColor;

            void main()
            {
                vec2 uv = (_DisplayTransform * vec4(vs_TexCoord, 0.0, 1.0)).xy;
                vec4 arcore = texture(_ArCameraTexture, uv);
                fragColor = mix(vec4(0.0, 0.0, 0.0, 1.0), arcore, _CrossFade);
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
                // The transform expects a bottom-left-origin position, like the GLSL vs_TexCoord.
                float2 s = i.uv;

                float2 camUv = mul(_DisplayTransform, float4(s, 0.0, 1.0)).xy;

                half3 c = SAMPLE_TEXTURE2D_LOD(_ArCameraTexture, sampler_ArCameraTexture, camUv, 0).rgb;

                // The camera image is sRGB-encoded video. In a Linear color space project
                // the camera target is sRGB, which encodes on write, so decode first.
            #ifndef UNITY_COLORSPACE_GAMMA
                c = SRGBToLinear(c);
            #endif
                return half4(lerp(half3(0, 0, 0), c, (half)_CrossFade), 1.0);
            }
            ENDHLSL
        }
    }
}

//Shader "Mekin/ARCore Camera Passthrough"
//{
//    Properties
//    {
//        // URP 6 framework expects the source buffer to be linked as _BlitTexture
//        [HideInInspector] _BlitTexture("Source Texture", 2D) = "white" {}
//    }
//
//    SubShader
//    {
//        HLSLINCLUDE
//        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
//        #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
//        ENDHLSL
//
//        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
//        LOD 100
//        Cull Off
//        ZWrite Off
//        ZTest Always
//
//        Pass
//        {
//            Name "ARCameraUnifiedBlitPass"
//
//            HLSLPROGRAM
//            #pragma vertex Vert
//            #pragma fragment Frag
//
//            // 1. Force the engine to accept external target samplers on Android platforms
//            #if defined(SHADER_API_GLES3)
//                #pragma require ext_samplers
//                // Maps natively to layout uniform samplerExternalOES behind the scenes
//                TEXTURE2D_EXT(_BlitTexture);
//            #else
//                // Standard texture layout definition fallback for Editor testing passes
//                //TEXTURE2D_X(_BlitTexture);
//            #endif
//
//            float4x4 _DisplayTransform;
//
//            half4 Frag(Varyings input) : SV_Target
//            {
//                // Multiply our coordinates by the ARCore transformation matrix
//                float2 correctedUV = mul(_DisplayTransform, float4(input.texcoord, 0.0, 1.0)).xy;
//
//                #if defined(SHADER_API_GLES3)
//                    // Live Mobile execution path: Read out from the hardware OES sampler
//                    return SAMPLE_TEXTURE2D_EXT(_BlitTexture, sampler_LinearClamp, correctedUV);
//                #else
//                    // Desktop Editor execution path: Read out standard 2D texture map slots
//                    return SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, correctedUV);
//                #endif
//            }
//            ENDHLSL
//        }
//    }
//}
Shader "Mekin/ARCore Camera Passthrough"
{
    Properties
    {
        // URP 6 framework expects the source buffer to be linked as _BlitTexture
        //[HideInInspector] _BlitTexture("Blit Texture", 2D) = "white" {}
        [HideInInspector] _ARCameraTex("Camera Texture", 2D) = "white" {}
    }

    SubShader
    {
//        HLSLINCLUDE
//        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
//        #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
//        ENDHLSL

        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off
        Cull Off

        Pass
        {
            Name "ARCoreBlitPass"

            GLSLPROGRAM

            uniform mat4 _DisplayTransform;
            uniform float _Value;

//            #pragma vertex Vert
//            #pragma fragment Frag
//#if defined(SHADER_API_GLES3)
//            #pragma require ext_samplers
//            uniform samplerExternalOES _BlitTexture;
//#endif
//            // Set this matrix from C# every frame using ArFrame_transformDisplayUvCoords
//            float4x4 _DisplayTransform;
//
//            float4 Frag (Varyings input) : SV_Target
//            {
//                // Transform the raw UV coordinates to correct rotation, mirroring, and stretching
//                float2 correctedUV = mul(_DisplayTransform, float4(input.texcoord, 1.0, 1.0)).xy;
//
//                // Sample using the corrected coordinates
//#if defined(SHADER_API_GLES3)
//                // On the actual Android phone, use the raw texturing function
//                return tex2D(_BlitTexture, correctedUV);
//#else
//                return SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, correctedUV);
//#endif
//            }
//
            // --- VERTEX SHADER ---
            #ifdef VERTEX
            #version 300 es

            // Unity 6 Render Graph built-in vertex attributes
            // in vec4 positionOS;
            // in vec2 uv;

            out vec2 vs_TexCoord;

            void main()
            {
                // Basic screen-space full triangle position mapping
//                gl_Position = positionOS;
//                vs_TexCoord = uv;
//                gl_Position = gl_ModelViewProjectionMatrix * gl_Vertex;
//                vs_TexCoord = (vec4(gl_MultiTexCoord0.x, gl_MultiTexCoord0.y, 1.0f, 0.0f) * _DisplayTransform).xy;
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

            // Force enable the hardware external image extension safely
            #extension GL_OES_EGL_image_external_essl3 : require

            // Input from vertex pass
            in vec2 vs_TexCoord;
            // Output render target slot
            layout(location = 0) out vec4 fragColor;
            //layout(binding = 0) uniform sampler2D _BlitTexture;
            layout(binding = 1) uniform samplerExternalOES _ARCameraTex;

            void main()
            {
                // Calculate corrected UV adjustments based on screen matrix mapping
                vec2 correctedUV = (_DisplayTransform * vec4(vs_TexCoord, 0.0, 1.0)).xy;

                // Sample using native hardware GLSL texture operations
                vec4 arcore = texture(_ARCameraTex, correctedUV);
                vec4 uvcolor = vec4(correctedUV, 0.0, 1.0);
                //arcore.rgb = pow(arcore.rgb, vec3(2.2));
                fragColor = mix(vec4(0.0, 0.0, 0.0, 1.0), arcore, _Value);
                //fragColor = arcore;
            }
            #endif

            ENDGLSL
        }
    }
}

Shader "Mekin/ARCore Camera Passthrough"
{
    Properties
    {
        [HideInInspector] _ARCameraTex("Camera Texture", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off
        Cull Off

        Pass
        {
            Name "CameraBlitPass"

            GLSLPROGRAM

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

            // Force enable the hardware external image extension safely
            #extension GL_OES_EGL_image_external_essl3 : require
            layout(binding = 1) uniform samplerExternalOES _ARCameraTex;

            // Input from vertex pass
            in vec2 vs_TexCoord;
            // Output render target slot
            layout(location = 0) out vec4 fragColor;

            void main()
            {
                // Calculate corrected UV adjustments based on screen matrix mapping
                vec2 uv = (_DisplayTransform * vec4(vs_TexCoord, 0.0, 1.0)).xy;

                // Sample using native hardware GLSL texture operations
                vec4 arcore = texture(_ARCameraTex, uv);
                vec4 uvcolor = vec4(uv, 0.0, 1.0);
                fragColor = mix(vec4(0.0, 0.0, 0.0, 1.0), arcore, _CrossFade);
                //fragColor = mix(arcore, uvcolor, 0.5);
            }
            #endif

            ENDGLSL
        }
    }
}

Shader "Mekin/ARCore/PointCloud"
{
    Properties
    {
        _PointSize ("Point Size (m)", Float) = 0.01
        _MinConfidence ("Min Confidence", Range(0, 1)) = 0.1
        _LowColor ("Low Confidence Color", Color) = (1, 0.3, 0.1, 1)
        _HighColor ("High Confidence Color", Color) = (0.2, 1, 1, 1)
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" }
        Cull Off
        ZWrite On

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5   // StructuredBuffer: needs GLES 3.1+ or Vulkan on Android

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            // x, y, z, confidence, copied unchanged from ArPointCloud_getData
            StructuredBuffer<float4> _Points;

            float _PointSize;
            float _MinConfidence;
            float4 _LowColor;
            float4 _HighColor;

            struct v2f
            {
                float4 pos   : SV_POSITION;
                float2 uv    : TEXCOORD0;   // -1..1 across the quad
                float4 color : COLOR;
            };

            // Two triangles per quad, indexed by SV_VertexID 0..5
            static const float2 kCorners[6] =
            {
                float2(-1, -1), float2( 1, -1), float2( 1,  1),
                float2(-1, -1), float2( 1,  1), float2(-1,  1)
            };

            v2f vert(uint vertexID : SV_VertexID, uint instanceID : SV_InstanceID)
            {
                float4 p = _Points[instanceID];

                // Flip-z as points are in right-handed OpenGL space.
                float3 worldPos = float3(p.x, p.y, -p.z);
                float confidence = p.w;

                // Collapse low-confidence points to zero area so nothing rasterizes
                float size = _PointSize * step(_MinConfidence, confidence);

                float2 corner = kCorners[vertexID];

                // Expand in view space so the quad always faces the camera
                float4 viewPos = mul(UNITY_MATRIX_V, float4(worldPos, 1.0));
                viewPos.xy += corner * size;

                v2f o;
                o.pos = mul(UNITY_MATRIX_P, viewPos);
                o.uv = corner;
                o.color = lerp(_LowColor, _HighColor, saturate(confidence));
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                // Round dots: clip the corners of the quad
                clip(1.0 - dot(i.uv, i.uv));
                return i.color;
            }
            ENDHLSL
        }
    }
}

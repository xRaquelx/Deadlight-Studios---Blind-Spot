// Inverted-hull outline for URP (Unity 6).
// Draws the mesh again, slightly expanded along its normals, showing only the back faces,
// so a solid-colour rim appears around the object. Width is in screen pixels, so it
// stays the same thickness however near or far the object is.
Shader "Custom/Outline"
{
    Properties
    {
        _OutlineColor ("Outline Color", Color) = (1, 0.8, 0.2, 1)
        _OutlineWidth ("Outline Width (pixels)", Range(0, 10)) = 4
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Geometry+10"
        }

        Pass
        {
            Name "Outline"
            Tags { "LightMode" = "SRPDefaultUnlit" }

            Cull Front      // only the back faces of the expanded hull, so the object itself shows through
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _OutlineColor;
                float _OutlineWidth;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings vert (Attributes IN)
            {
                Varyings OUT;

                float4 posCS    = TransformObjectToHClip(IN.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(IN.normalOS);
                float3 normalCS = TransformWorldToHClipDir(normalWS);

                // Push the vertex outward in screen space by _OutlineWidth pixels.
                // Multiplying by w cancels the perspective divide, so the width is constant on screen.
                float2 offset = normalize(normalCS.xy) / _ScreenParams.xy * _OutlineWidth * 2.0 * posCS.w;
                posCS.xy += offset;

                OUT.positionCS = posCS;
                return OUT;
            }

            half4 frag (Varyings IN) : SV_Target
            {
                return _OutlineColor;
            }
            ENDHLSL
        }
    }
}

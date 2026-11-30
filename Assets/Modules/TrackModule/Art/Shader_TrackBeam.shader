Shader "Shardline/Track Beam"
{
    Properties
    {
        [HDR] _BaseColor ("Beam Tint", Color) = (0.2, 2.2, 3.0, 1)
        [HDR] _EmissionColor ("Beam Glow", Color) = (0.2, 2.2, 3.0, 1)
        _PulseSpeed ("Pulse Speed", Range(0, 4)) = 1.15
        _Core ("Core Width", Range(0.05, 0.48)) = 0.24
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+30" "RenderType"="Transparent" }
        Pass
        {
            Name "Beam"
            Tags { "LightMode"="UniversalForward" }
            Blend One One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 2.0
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _EmissionColor;
                half _PulseSpeed;
                half _Core;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half across = abs(input.uv.x * 2.0h - 1.0h);
                half core = 1.0h - smoothstep(_Core, 1.0h, across);
                half tapered = smoothstep(0.0h, 0.12h, input.uv.y) * (1.0h - smoothstep(0.82h, 1.0h, input.uv.y));
                half pulse = 0.82h + 0.18h * sin(_Time.y * _PulseSpeed * 6.28318h + input.uv.y * 8.0h);
                half energy = core * tapered * pulse;
                return half4((_BaseColor.rgb * 0.2h + _EmissionColor.rgb) * energy, energy);
            }
            ENDHLSL
        }
    }
}

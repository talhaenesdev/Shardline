Shader "Shardline/Track Energy"
{
    Properties
    {
        [HDR] _BaseColor ("Base Color", Color) = (0.2, 1.8, 2.2, 1)
        [HDR] _EmissionColor ("Emission Color", Color) = (0.2, 1.8, 2.2, 1)
        _FlowSpeed ("Flow Speed", Range(0, 8)) = 2.4
        _FlowScale ("Flow Scale", Range(0.1, 8)) = 1.2
        _PulseStrength ("Pulse Strength", Range(0, 2)) = 0.65
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+10" "RenderType"="Opaque" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode"="UniversalForward" }
            Cull Back ZWrite On

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 2.0
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _EmissionColor;
                half _FlowSpeed;
                half _FlowScale;
                half _PulseStrength;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs position = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionCS = position.positionCS;
                output.positionWS = position.positionWS;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float flow = frac(input.positionWS.z * 0.075 * _FlowScale - _Time.y * _FlowSpeed);
                half head = smoothstep(0.0, 0.13, flow) * (1.0 - smoothstep(0.13, 0.42, flow));
                half pulse = 0.72h + 0.28h * sin(_Time.y * 3.0 + input.positionWS.y * 0.45);
                half energy = 1.0h + head * _PulseStrength + pulse * 0.18h;
                half3 color = _BaseColor.rgb * 0.22h + _EmissionColor.rgb * energy;
                return half4(color, 1.0h);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0
            HLSLPROGRAM
            #pragma vertex VertShadow
            #pragma fragment FragShadow
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; };
            Varyings VertShadow(Attributes input) { Varyings o; o.positionCS = TransformObjectToHClip(input.positionOS.xyz); return o; }
            half4 FragShadow() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}

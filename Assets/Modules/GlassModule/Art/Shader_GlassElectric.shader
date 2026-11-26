Shader "Shardline/Electric Glass"
{
    Properties
    {
        _BaseColor ("Glass Tint", Color) = (0.025, 0.2, 0.34, 0.34)
        [HDR] _EdgeColor ("Edge Glow", Color) = (0.15, 2.3, 3.6, 1)
        [HDR] _ElectricColor ("Electric Glow", Color) = (0.65, 3.2, 4.8, 1)
        _EdgePower ("Edge Power", Range(0.5, 6)) = 2.1
        _GlowIntensity ("Glow Intensity", Range(0, 4)) = 1.65
        _ElectricScale ("Electric Scale", Range(1, 16)) = 7
        _ElectricSpeed ("Electric Speed", Range(0, 6)) = 1.5
        _ElectricWidth ("Electric Width", Range(0.01, 0.3)) = 0.08
        _PulseSpeed ("Pulse Speed", Range(0, 8)) = 2.2
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline"="UniversalPipeline"
            "Queue"="Transparent+20"
            "RenderType"="Transparent"
        }

        Pass
        {
            Name "ElectricGlass"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 2.0
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _EdgeColor;
                half4 _ElectricColor;
                half _EdgePower;
                half _GlowIntensity;
                half _ElectricScale;
                half _ElectricSpeed;
                half _ElectricWidth;
                half _PulseSpeed;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs position = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionCS = position.positionCS;
                output.positionWS = position.positionWS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = input.uv;
                return output;
            }

            half4 Frag(Varyings input, bool frontFace : SV_IsFrontFace) : SV_Target
            {
                half3 normal = normalize(input.normalWS) * (frontFace ? 1.0h : -1.0h);
                half3 viewDirection = SafeNormalize(GetWorldSpaceViewDir(input.positionWS));
                half fresnel = pow(1.0h - saturate(dot(normal, viewDirection)), _EdgePower);

                float time = _Time.y * _ElectricSpeed;
                float2 p = (input.uv - 0.5) * _ElectricScale;

                // Two cheap, animated wave fields cross into lightning-like veins without textures.
                float waveA = abs(sin(p.x * 1.37 + sin(p.y * 1.91 + time) * 1.8 + time * 0.7));
                float waveB = abs(sin(p.y * 1.53 - sin(p.x * 2.17 - time * 1.2) * 1.4 - time));
                float veinA = 1.0 - smoothstep(_ElectricWidth, _ElectricWidth * 3.2, waveA);
                float veinB = 1.0 - smoothstep(_ElectricWidth * 0.65, _ElectricWidth * 2.5, waveB);
                half electric = saturate(veinA + veinB * 0.72);

                half pulse = 0.72h + 0.28h * sin(_Time.y * _PulseSpeed + input.positionWS.y * 1.4);
                half rimGlow = fresnel * pulse;
                half electricGlow = electric * (0.65h + 0.35h * pulse);

                // A stable outline and faint inner grid keep panes readable head-on, where Fresnel is weakest.
                float2 edgeDistance = min(input.uv, 1.0 - input.uv);
                half border = 1.0h - smoothstep(0.025h, 0.085h, min(edgeDistance.x, edgeDistance.y));
                half gridX = 1.0h - smoothstep(0.025h, 0.07h, abs(frac(input.uv.x * 4.0h) - 0.5h));
                half gridY = 1.0h - smoothstep(0.025h, 0.07h, abs(frac(input.uv.y * 4.0h) - 0.5h));
                half grid = saturate(gridX + gridY) * 0.13h;

                half3 color = _BaseColor.rgb * (1.35h + fresnel * 0.3h);
                color += _EdgeColor.rgb * rimGlow * _GlowIntensity;
                color += _ElectricColor.rgb * electricGlow * _GlowIntensity;
                color += _EdgeColor.rgb * (border * 0.62h + grid) * _GlowIntensity;

                half alpha = saturate(_BaseColor.a + fresnel * 0.68h + electric * 0.38h + border * 0.58h + grid);
                return half4(color, alpha);
            }
            ENDHLSL
        }
    }

    FallBack Off
}

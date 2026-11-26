Shader "Shardline/Sky Gradient"
{
    Properties
    {
        [HDR] _TopColor ("Top", Color) = (0.08, 0.22, 0.5, 1)
        [HDR] _HorizonColor ("Horizon", Color) = (0.35, 0.75, 1.1, 1)
        [HDR] _BottomColor ("Bottom", Color) = (0.6, 0.8, 0.95, 1)
        [HDR] _SunColor ("Sun", Color) = (2.5, 2.1, 1.5, 1)
        _SunDirection ("Sun Direction", Vector) = (0, 0.5, 0.5, 0)
        _SunSize ("Sun Size", Range(32, 512)) = 180
        _HorizonWidth ("Horizon Width", Range(0.5, 8)) = 3.2
    }

    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 direction : TEXCOORD0; };

            float4 _TopColor;
            float4 _HorizonColor;
            float4 _BottomColor;
            float4 _SunColor;
            float4 _SunDirection;
            float _SunSize;
            float _HorizonWidth;

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.direction = input.positionOS.xyz;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 direction = normalize(input.direction);
                float upper = smoothstep(0.0, 0.72, saturate(direction.y));
                float lower = smoothstep(-0.65, 0.0, direction.y);
                float3 sky = lerp(_BottomColor.rgb, _HorizonColor.rgb, lower);
                sky = lerp(sky, _TopColor.rgb, upper);

                float horizon = exp(-abs(direction.y) * _HorizonWidth);
                sky += _HorizonColor.rgb * horizon * 0.14;

                float sunDot = saturate(dot(direction, normalize(_SunDirection.xyz)));
                float sunDisc = pow(sunDot, _SunSize);
                float sunHalo = pow(sunDot, 12.0) * 0.18;
                sky += _SunColor.rgb * (sunDisc + sunHalo);

                return half4(sky, 1.0);
            }
            ENDHLSL
        }
    }
}

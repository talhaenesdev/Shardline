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
        [HDR] _StarColor ("Stars", Color) = (0.55, 0.9, 1.7, 1)
        [HDR] _AuroraColor ("Aurora", Color) = (0.08, 0.75, 1.15, 1)
        _SkyMotion ("Sky Motion", Range(0, 1)) = 0.22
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
            float4 _StarColor;
            float4 _AuroraColor;
            float _SkyMotion;

            float Hash21(float2 value)
            {
                value = frac(value * float2(123.34, 456.21));
                value += dot(value, value + 45.32);
                return frac(value.x * value.y);
            }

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

                // Sparse, stable star cells twinkle without textures or CPU updates.
                float2 starSpace = float2(atan2(direction.x, direction.z) * 18.0, direction.y * 42.0);
                float2 starCell = floor(starSpace);
                float2 starUv = frac(starSpace) - 0.5;
                float starSeed = Hash21(starCell);
                float starShape = smoothstep(0.075, 0.0, length(starUv));
                float twinkle = 0.62 + 0.38 * sin(_Time.y * (1.4 + starSeed * 2.2) + starSeed * 23.0);
                float darkness = saturate(0.52 - dot(_TopColor.rgb, float3(0.2126, 0.7152, 0.0722))) * 2.4;
                float stars = step(0.965, starSeed) * starShape * twinkle * saturate(direction.y * 5.0) * darkness;
                sky += _StarColor.rgb * stars;

                // Broad moving energy ribbons give the open track a living horizon.
                float ribbonPhase = direction.x * 8.0 + direction.z * 5.5 + _Time.y * _SkyMotion;
                float ribbon = pow(saturate(0.5 + 0.5 * sin(ribbonPhase + sin(direction.z * 9.0))), 8.0);
                float ribbonMask = smoothstep(0.02, 0.32, direction.y) * (1.0 - smoothstep(0.48, 0.78, direction.y));
                sky += _AuroraColor.rgb * ribbon * ribbonMask * 0.12;

                float cloud = sin(direction.x * 14.0 + direction.z * 11.0 - _Time.y * _SkyMotion * 0.35);
                cloud *= sin(direction.x * 7.0 - direction.z * 16.0 + _Time.y * _SkyMotion * 0.22);
                cloud = smoothstep(0.72, 0.98, cloud) * exp(-abs(direction.y - 0.18) * 9.0);
                sky += _HorizonColor.rgb * cloud * 0.055;

                return half4(sky, 1.0);
            }
            ENDHLSL
        }
    }
}

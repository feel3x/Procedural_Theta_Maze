Shader "Custom/RadialFillXZ"
{
    Properties
    {
        _Fill ("Fill Amount", Range(0,1)) = 1
        _Color ("Color", Color) = (1,1,1,1)
        _InnerRadius ("Inner Radius", Range(0,1)) = 0.3
        _OuterRadius ("Outer Radius", Float) = 1.0
        _EdgeWidth ("Edge Smoothness", Range(0,0.2)) = 0.05
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 worldPos   : TEXCOORD0;
            };

            float _Fill;
            float4 _Color;
            float _InnerRadius;
            float _OuterRadius;
            float _EdgeWidth;

            Varyings vert (Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS);
                OUT.worldPos = TransformObjectToWorld(IN.positionOS);
                return OUT;
            }

            half4 frag (Varyings IN) : SV_Target
            {
                float2 pos = IN.worldPos.xz;

                float angle = atan2(pos.y, pos.x) + PI * 0.5;  // rotate 90 degrees to start at top

                // Wrap angle back to (-PI, PI]
                if (angle > PI)
                {
                    angle -= 2.0 * PI;
                }

                angle = (angle + PI) / (2.0 * PI);

                float radius = length(pos) / _OuterRadius;

                float fillMask = smoothstep(_Fill - _EdgeWidth, _Fill, angle);
                float outerMask = smoothstep(1.0, 1.0 - _EdgeWidth, radius);
                float innerMask = smoothstep(_InnerRadius, _InnerRadius + _EdgeWidth, radius);

                float alpha = fillMask * outerMask * innerMask;

                return float4(_Color.rgb, _Color.a * alpha);
            }
            ENDHLSL
        }
    }
}

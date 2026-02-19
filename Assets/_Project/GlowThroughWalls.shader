Shader "CosmereHunt/GlowOutlineThroughWalls"
{
    Properties
    {
        _Color ("Outline Color", Color) = (1,0,0,0.8)
        _Thickness ("Outline Thickness", Range(0.0, 0.1)) = 0.03
    }

    SubShader
    {
        Tags { "Queue"="Overlay" "RenderType"="Transparent" }

        // Pass 0: write stencil for the ORIGINAL mesh (invisible)
        Pass
        {
            ZWrite Off
            ZTest Always
            Cull Back
            ColorMask 0

            Stencil
            {
                Ref 1
                Comp Always
                Pass Replace
            }
        }

        // Pass 1: draw expanded shell, but ONLY where stencil != 1 (so only the rim shows)
        Pass
        {
            ZWrite Off
            ZTest Always
            Cull Front
            Blend SrcAlpha OneMinusSrcAlpha

            Stencil
            {
                Ref 1
                Comp NotEqual
                Pass Keep
            }

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;
            float _Thickness;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
            };

            v2f vert (appdata v)
            {
                v2f o;

                float3 normW = UnityObjectToWorldNormal(v.normal);
                float3 posW  = mul(unity_ObjectToWorld, v.vertex).xyz;

                posW += normW * _Thickness; // expand

                o.pos = UnityWorldToClipPos(posW);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                return _Color;
            }
            ENDCG
        }
    }
}

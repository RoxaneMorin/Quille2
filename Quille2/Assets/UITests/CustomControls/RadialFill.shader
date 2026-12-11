Shader "Effects/RadialCrop"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }
        Blend One OneMinusSrcAlpha
        ZWrite Off
        ZTest Always
        Cull Off
        Lighting Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _UIE_OUTPUT_LINEAR

            #include "UnityCG.cginc"
            #include "UnityUIEFilter.cginc"

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                uint rectIndex : TEXCOORD1;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _MainTex_TexelSize;

            float _OriginX;
            float _OriginY;
            float _Fill;

            
            // Vector
            v2f vert (FilterVertexInput v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.rectIndex = GetFilterRectIndex(v);
                return o;
            }


            // Utility functions
            float2 NormalizeUVs(float2 uv, float4 uvRect)
            {
                // Normalize UV coordinates based on the atlas rect
                return float2(
                    (uv.x - uvRect.x) / uvRect.z,
                    (uv.y - uvRect.y) / uvRect.w
                );
            }
            
            float2 MapToUVRect(float2 uv, float4 uvRect)
            {
                // Map UV coordinates to the atlas rect
                return float2(
                    uv.x * uvRect.z + uvRect.x,
                    uv.y * uvRect.w + uvRect.y
                );
            }



            // Frag
            fixed4 frag (v2f i) : SV_Target
            {
                float fill = _Fill;
                float2 origin = float2(_OriginX, _OriginY);

                float4 uvRect = GetFilterUVRect(i.rectIndex);
                float2 normalizedUV = NormalizeUVs(i.uv, uvRect);

                float2 localUV = normalizedUV - origin;
                float theta = atan2(localUV.y, localUV.x);

                fixed4 col = tex2D(_MainTex, i.uv);
                col.w *= step(fill, theta);

                #if _UIE_OUTPUT_LINEAR
                col.rgb = GammaToLinearSpace(col.rgb);
                #endif

                return col;
            }
            ENDCG
        }
    }
}

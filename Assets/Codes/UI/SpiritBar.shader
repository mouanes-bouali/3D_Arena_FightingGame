Shader "SamuraiMonkey/SpiritBar"
{
    Properties
    {
        _Fill            ("Spirit Fill",     Range(0,1)) = 0.0
        _Section1Active  ("Section 1 Active",Range(0,1)) = 0.0
        _Section2Active  ("Section 2 Active",Range(0,1)) = 0.0
        _Section3Active  ("Section 3 Active",Range(0,1)) = 0.0

        _InactiveColor   ("Inactive Color",  Color) = (0.1, 0.1, 0.2, 0.8)
        _ActiveColor     ("Active Color",    Color) = (0.8, 0.4, 1.0, 1.0)
        _GlowColor       ("Glow Color",      Color) = (1.0, 0.6, 1.0, 1.0)
        _BGColor         ("Background",      Color) = (0.05, 0.05, 0.1, 0.8)
        _GlowIntensity   ("Glow Intensity",  Range(0,3)) = 2.0
        _DividerWidth    ("Divider Width",   Range(0,0.05)) = 0.01
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Overlay" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex   vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float  _Fill;
            float  _Section1Active;
            float  _Section2Active;
            float  _Section3Active;
            float4 _InactiveColor;
            float4 _ActiveColor;
            float4 _GlowColor;
            float4 _BGColor;
            float  _GlowIntensity;
            float  _DividerWidth;

            struct appdata { float4 vertex:POSITION; float2 uv:TEXCOORD0; };
            struct v2f     { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv  = v.uv;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                float2 uv  = i.uv;
                float4 col = _BGColor;

                // ── Which section are we in? (0-1, 1-2, 2-3) ──
                float section = floor(uv.x * 3.0); // 0, 1, or 2
                float localX  = frac(uv.x * 3.0);  // position within section

                // ── Dividers between sections ──
                if (localX < _DividerWidth || localX > 1.0 - _DividerWidth)
                    return _BGColor;

                // ── Is this section active? ──
                float sectionFill = 0.0;
                float isActive    = 0.0;

                if (section < 0.5)       // section 0
                {
                    sectionFill = clamp(_Fill * 3.0, 0.0, 1.0);
                    isActive    = _Section1Active;
                }
                else if (section < 1.5)  // section 1
                {
                    sectionFill = clamp(_Fill * 3.0 - 1.0, 0.0, 1.0);
                    isActive    = _Section2Active;
                }
                else                     // section 2
                {
                    sectionFill = clamp(_Fill * 3.0 - 2.0, 0.0, 1.0);
                    isActive    = _Section3Active;
                }

                // ── Fill this section ──
                if (localX < sectionFill)
                {
                    // Inner glow
                    float centerY = 1.0 - abs(uv.y - 0.5) * 2.0;
                    float glow    = pow(centerY, 2.0) * _GlowIntensity * isActive;
                    col           = lerp(_InactiveColor, _ActiveColor, isActive);
                    col.rgb      += _GlowColor.rgb * glow;
                }

                // ── Tip glow at fill edge ──
                float tipDist = abs(localX - sectionFill);
                float tipGlow = smoothstep(0.1, 0.0, tipDist) * _GlowIntensity * isActive;
                col.rgb      += _GlowColor.rgb * tipGlow;

                return col;
            }
            ENDCG
        }
    }
}

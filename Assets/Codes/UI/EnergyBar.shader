Shader "SamuraiMonkey/EnergyBar"
{
    Properties
    {
        // ── Bar values (set by C# every frame) ──
        _Fill        ("Fill Amount",        Range(0,1)) = 1.0
        _GhostFill   ("Ghost Fill",         Range(0,1)) = 1.0

        // ── Colors ──
        _BarColor    ("Bar Color",          Color) = (0.2, 0.8, 1.0, 1.0)
        _GhostColor  ("Ghost Color",        Color) = (1.0, 0.3, 0.1, 0.5)
        _BGColor     ("Background Color",   Color) = (0.05, 0.05, 0.1, 0.8)
        _GlowColor   ("Glow Color",         Color) = (0.4, 1.0, 1.0, 1.0)

        // ── Low health ──
        _LowHealthThreshold ("Low Health Threshold", Range(0,1)) = 0.3
        _PulseSpeed         ("Pulse Speed",          Float) = 3.0
        _CrackTex           ("Crack Texture",        2D) = "black" {}

        // ── Glow ──
        _GlowIntensity ("Glow Intensity",   Range(0, 3)) = 1.5
        _EdgeSoftness  ("Edge Softness",    Range(0, 0.1)) = 0.02

        // ── Posture break flash ──
        _IsPostureBroken ("Posture Broken", Range(0,1)) = 0.0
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

            // ── Inputs ──
            float     _Fill;
            float     _GhostFill;
            float4    _BarColor;
            float4    _GhostColor;
            float4    _BGColor;
            float4    _GlowColor;
            float     _LowHealthThreshold;
            float     _PulseSpeed;
            sampler2D _CrackTex;
            float4    _CrackTex_ST;
            float     _GlowIntensity;
            float     _EdgeSoftness;
            float     _IsPostureBroken;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv     : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv  : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv  = v.uv;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv;

                // ── Base background ──
                float4 col = _BGColor;

                // ── Ghost bar (damage trail) ──
                float ghostEdge = smoothstep(_GhostFill - _EdgeSoftness, _GhostFill + _EdgeSoftness, uv.x);
                if (uv.x < _GhostFill)
                {
                    col = lerp(col, _GhostColor, _GhostColor.a * (1.0 - ghostEdge));
                }

                // ── Main fill bar ──
                float fillEdge = smoothstep(_Fill - _EdgeSoftness, _Fill + _EdgeSoftness, uv.x);
                if (uv.x < _Fill)
                {
                    // Inner glow — brighter toward center of bar height
                    float centerY    = 1.0 - abs(uv.y - 0.5) * 2.0;
                    float innerGlow  = pow(centerY, 2.0) * _GlowIntensity;
                    float4 glowBar   = _BarColor + _GlowColor * innerGlow;

                    col = lerp(glowBar, col, fillEdge);
                }

                // ── Edge bloom at fill tip ──
                float tipDist  = abs(uv.x - _Fill);
                float tipGlow  = smoothstep(0.06, 0.0, tipDist) * _GlowIntensity;
                col.rgb       += _GlowColor.rgb * tipGlow;

                // ── Low health pulse + crack ──
                if (_Fill < _LowHealthThreshold)
                {
                    // Pulse: oscillate red tint
                    float pulse     = (sin(_Time.y * _PulseSpeed) * 0.5 + 0.5);
                    float4 redTint  = float4(1.0, 0.1, 0.1, 1.0);
                    col.rgb         = lerp(col.rgb, redTint.rgb, pulse * 0.6);

                    // Crack texture overlay
                    float2 crackUV  = TRANSFORM_TEX(uv, _CrackTex);
                    float  crack    = tex2D(_CrackTex, crackUV).r;
                    col.rgb        -= crack * 0.4 * (1.0 - _Fill / _LowHealthThreshold);
                }

                // ── Posture break — white flash ──
                if (_IsPostureBroken > 0.5)
                {
                    float flash = (sin(_Time.y * 8.0) * 0.5 + 0.5);
                    col.rgb     = lerp(col.rgb, float3(1,1,1), flash * 0.7);
                }

                // ── Alpha from background ──
                col.a = uv.x < _Fill ? _BarColor.a : _BGColor.a;

                return col;
            }
            ENDCG
        }
    }
}

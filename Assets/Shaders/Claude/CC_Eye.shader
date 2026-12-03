// Eye for the CharCreator characters on Built-in RP / Quest:
// sclera texture + procedural iris (iris texture tinted) + limbal ring + black pupil + wet highlight.
// The iris is drawn around _IrisCenter (UV) with radius _IrisRadius (UV units), measured per eye mesh
// by Tools > Claude Look > Characters: fix eyes (black pupils).
Shader "Claude/CC_Eye"
{
    Properties
    {
        _ScleraTex ("Sclera", 2D) = "white" {}
        _ScleraTint ("Sclera tint", Color) = (0.96, 0.94, 0.91, 1)
        _IrisTex ("Iris (optional)", 2D) = "white" {}
        _IrisColor ("Iris colour", Color) = (0.32, 0.19, 0.10, 1)
        _IrisCenter ("Iris centre (UV)", Vector) = (0.5, 0.5, 0, 0)
        _IrisRadius ("Iris radius (UV)", Float) = 0.12
        _IrisAspect ("Iris aspect (v/u)", Float) = 1
        _PupilSize ("Pupil size (0-1 of iris)", Range(0.1, 0.8)) = 0.38
        _Limbal ("Limbal ring darkness", Range(0, 1)) = 0.7
        _Glossiness ("Smoothness", Range(0, 1)) = 0.85
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" }
        LOD 200
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0

        sampler2D _ScleraTex, _IrisTex;
        fixed4 _ScleraTint, _IrisColor;
        float4 _IrisCenter;
        float _IrisRadius, _IrisAspect, _PupilSize, _Limbal, _Glossiness;

        struct Input { float2 uv_ScleraTex; };

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            float2 uv = IN.uv_ScleraTex;
            float2 d = (uv - _IrisCenter.xy) / max(_IrisRadius, 1e-4);
            d.y /= max(_IrisAspect, 1e-3);
            float r = length(d);

            fixed3 sclera = tex2D(_ScleraTex, uv).rgb * _ScleraTint.rgb;
            // iris: texture sampled radially, tinted, with darker rim and radial fibres
            fixed3 irisTex = tex2D(_IrisTex, d * 0.5 + 0.5).rgb;
            float lum = dot(irisTex, fixed3(0.333, 0.333, 0.333));
            fixed3 iris = _IrisColor.rgb * lerp(0.75, 1.35, lum);
            float ang = atan2(d.y, d.x);
            iris *= 0.9 + 0.1 * sin(ang * 40.0) * smoothstep(_PupilSize, 1.0, r);
            iris *= lerp(1.15, 0.8, smoothstep(_PupilSize, 1.0, r));

            float inIris = 1.0 - smoothstep(0.93, 1.02, r);
            fixed3 col = lerp(sclera, iris, inIris);
            // limbal ring (dark circle at the iris border)
            float ring = exp(-pow((r - 0.97) / 0.07, 2.0));
            col *= 1.0 - _Limbal * ring;
            // pupil
            float pupil = 1.0 - smoothstep(_PupilSize - 0.04, _PupilSize + 0.02, r);
            col = lerp(col, fixed3(0.01, 0.01, 0.01), pupil);

            o.Albedo = col;
            o.Smoothness = _Glossiness;
            o.Metallic = 0;
        }
        ENDCG
    }
    FallBack "Diffuse"
}

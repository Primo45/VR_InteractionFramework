// Renders nothing. Used for CharacterCustomizer helper meshes (eye AO, tear film, shadow caster).
Shader "Claude/Invisible"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Pass { ColorMask 0 ZWrite Off }
    }
}

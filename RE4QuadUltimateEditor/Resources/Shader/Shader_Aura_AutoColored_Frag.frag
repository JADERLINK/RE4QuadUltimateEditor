#version 330 core

out vec4 outputColor;

in vec2 texCoord;
in vec3 outNormal;

uniform sampler2D texture0;

void main()
{
    vec4 texColor = (texture(texture0, texCoord) + vec4(outNormal, 0.0)) * vec4( 1, 1, 1, 0.5);
    if(texColor.a <= 0.02) { discard; }
    outputColor = texColor;
}
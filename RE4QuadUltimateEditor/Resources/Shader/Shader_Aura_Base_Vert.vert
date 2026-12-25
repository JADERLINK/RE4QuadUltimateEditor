#version 330 core

layout(location = 0) in vec3 aPosition;
layout(location = 1) in vec3 aNormal;
layout(location = 2) in vec2 aTexCoord;

out vec2 texCoord;
out vec3 outNormal;

uniform vec3 mPosition;
uniform vec3 mScale;

layout (std140) uniform CameraData {
    mat4 projection;
    mat4 view;
};

void main(void)
{
    texCoord = aTexCoord;
    outNormal = aNormal;

    vec3 Pos = (aPosition * mScale) + mPosition;
    vec4 final = vec4(Pos, 1).xyzw;

    gl_Position = projection * view * final;
}
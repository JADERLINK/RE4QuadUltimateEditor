#version 330 core

layout(location = 0) in vec3 aPosition;
layout(location = 3) in vec4 aBarycentric;
out vec3 vBarycentric;

uniform vec3 mPosition;

layout (std140) uniform CameraData {
    mat4 projection;
    mat4 view;
};

void main(void)
{
    vBarycentric = aBarycentric.xyz;

    vec3 Pos = (aPosition * 0.6) + mPosition;
    vec4 final = vec4(Pos, 1).xyzw;

    gl_Position = projection * view * final;
}
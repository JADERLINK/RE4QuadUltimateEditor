#version 330 core

layout(location = 0) in vec3 aPosition;
layout(location = 3) in vec4 aBarycentric;
out vec3 vBarycentric;

uniform mat4 mModel;

layout (std140) uniform CameraData {
    mat4 projection;
    mat4 view;
};

void main(void)
{
    vBarycentric = aBarycentric.xyz;

    vec4 pos = vec4(aPosition.x, aPosition.y -1, aPosition.z, 1);
    vec4 final = pos * mModel;

    gl_Position = projection * view * final;
}
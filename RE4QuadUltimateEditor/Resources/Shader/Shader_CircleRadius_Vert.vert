#version 330 core

layout(location = 0) in vec3 aPosition;
layout(location = 3) in vec4 aBarycentric;
out vec3 vBarycentric;

uniform vec4 PosPlusRadius;
// x = pos.x, y = pos.y, z = pos.z, w = CircleRadius

layout (std140) uniform CameraData {
    mat4 projection;
    mat4 view;
};

void main(void)
{
    vBarycentric = aBarycentric.xyz;

    vec4 newPos = vec4(0.0, 0.0, 0.0, 1.0);
    newPos.x = (aPosition.x * PosPlusRadius.w) + PosPlusRadius.x;
    newPos.y = (aPosition.y * PosPlusRadius.w) + PosPlusRadius.y;
    newPos.z = (aPosition.z * PosPlusRadius.w) + PosPlusRadius.z;

    gl_Position = projection * view * newPos;
}

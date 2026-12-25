#version 330 core

layout(location = 0) in vec3 aPosition;
layout(location = 3) in vec4 aBarycentric;
out vec3 vBarycentric;

uniform mat4 RspFixRotation;
uniform vec3 RspFixPosition;

uniform mat4 RspFix2Rotation;
uniform vec3 RspFix2Position;

uniform vec3 MinBoundary;
uniform vec3 MaxBoundary;

layout (std140) uniform CameraData {
    mat4 projection;
    mat4 view;
};

void main(void)
{
    vBarycentric = aBarycentric.xyz;

    vec3 newPos = vec3(0,0,0);
  
    if(aPosition.x == 1)
    {
        newPos.x = MaxBoundary.x;
    }
    else if(aPosition.x == -1)
    {
        newPos.x = MinBoundary.x;
    } 

    if(aPosition.z == 1)
    {
        newPos.z = MaxBoundary.z;
    }
    else if(aPosition.z == -1)
    {
        newPos.z = MinBoundary.z;
    } 

    if(aPosition.y == 2)
    {
        newPos.y = MaxBoundary.y;
    }
    else if(aPosition.y == 0)
    {
        newPos.y = MinBoundary.y;
    } 

    vec4 temp = vec4(newPos, 1.0) * RspFixRotation;
    vec4 temp2 = temp.xyzw + vec4(RspFixPosition, 0).xyzw;

    vec4 temp3 = temp2 * RspFix2Rotation;
    vec4 final = temp3.xyzw + vec4(RspFix2Position, 0).xyzw;

    gl_Position = projection * view * final;
}

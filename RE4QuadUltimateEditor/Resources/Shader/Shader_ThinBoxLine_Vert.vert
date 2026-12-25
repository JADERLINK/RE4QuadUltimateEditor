#version 330 core

layout(location = 0) in vec3 aPosition;
layout(location = 3) in vec4 aBarycentric;
out vec3 vBarycentric;

uniform mat4 P1;
uniform mat4 T2;

layout (std140) uniform CameraData {
    mat4 projection;
    mat4 view;
};

void main(void)
{
    vBarycentric = aBarycentric.xyz;

    vec4 newPos = vec4(0.0, 0.0, 0.0, 1.0);
  
    if(aPosition.x == 1 && aPosition.z == 1 && aPosition.y == 2)
    {
        newPos.x = T2[0][0];
        newPos.y = T2[1][0];
        newPos.z = T2[2][0];
    }
    else if(aPosition.x == -1 && aPosition.z == 1 && aPosition.y == 2)
    {
        newPos.x = T2[0][1];
        newPos.y = T2[1][1];
        newPos.z = T2[2][1];
    } 
    else if(aPosition.x == -1 && aPosition.z == -1 && aPosition.y == 2)
    {
        newPos.x = T2[0][2];
        newPos.y = T2[1][2];
        newPos.z = T2[2][2];
    } 
    else if(aPosition.x == 1 && aPosition.z == -1 && aPosition.y == 2)
    {
        newPos.x = T2[0][3];
        newPos.y = T2[1][3];
        newPos.z = T2[2][3];
    }

    else if(aPosition.x == 1 && aPosition.z == 1 && aPosition.y == 0)
    {
        newPos.x = P1[0][0];
        newPos.y = P1[1][0];
        newPos.z = P1[2][0];
    }
    else if(aPosition.x == -1 && aPosition.z == 1 && aPosition.y == 0)
    {
        newPos.x = P1[0][1];
        newPos.y = P1[1][1];
        newPos.z = P1[2][1];
    } 
    else if(aPosition.x == -1 && aPosition.z == -1 && aPosition.y == 0)
    {
        newPos.x = P1[0][2];
        newPos.y = P1[1][2];
        newPos.z = P1[2][2];
    } 
    else if(aPosition.x == 1 && aPosition.z == -1 && aPosition.y == 0)
    {
        newPos.x = P1[0][3];
        newPos.y = P1[1][3];
        newPos.z = P1[2][3];
    }

    gl_Position = projection * view * newPos;
}

#version 330 core

layout(location = 0) in vec3 aPosition;
layout(location = 3) in vec4 aBarycentric;
out vec3 vBarycentric;

uniform vec3 MinPoint1;
uniform vec3 MaxPoint2;

layout (std140) uniform CameraData {
    mat4 projection;
    mat4 view;
};

void main(void)
{
    vBarycentric = aBarycentric.xyz;

    vec4 newPos = vec4(0.0, 0.0, 0.0, 1.0);
  
    if(aPosition.x == -1 && aPosition.z == 0)
    {
        newPos.x = MinPoint1.x;
        newPos.z = MinPoint1.z;
    } 
    else if(aPosition.x == 1 && aPosition.z == 0)
    {
        newPos.x = MaxPoint2.x;
        newPos.z = MaxPoint2.z;
    }

    if(aPosition.y == 2)
    {
        newPos.y = MaxPoint2.y;
    }
    else if(aPosition.y == 0)
    {
        newPos.y = MinPoint1.y;
    } 

    gl_Position = projection * view * newPos;
}

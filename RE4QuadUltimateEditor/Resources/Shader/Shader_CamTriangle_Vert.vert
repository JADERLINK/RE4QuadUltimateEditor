#version 330 core

layout(location = 0) in vec3 aPosition;
layout(location = 3) in vec4 aBarycentric;
out vec3 vBarycentric;

uniform mat3 Triangle;
// x = triLeft.x, y = triLeft.y, z = triLeft.z
// x = triRight.x, y = triRight.y, z = triRight.z
// x = triTip.x, y = triTip.y, z = triTip.z

layout (std140) uniform CameraData {
    mat4 projection;
    mat4 view;
};

void main(void)
{
    vBarycentric = aBarycentric.xyz;

    vec4 newPos = vec4(0.0, 0.0, 0.0, 1.0);

    if(aPosition.x == 1)
    {
        newPos.x = Triangle[0][0];
        newPos.y = Triangle[1][0];
        newPos.z = Triangle[2][0];
    }
    else if(aPosition.x == -1)
    {
        newPos.x = Triangle[0][1];
        newPos.y = Triangle[1][1];
        newPos.z = Triangle[2][1];
    }
    else if(aPosition.y == 0)
    {
        newPos.x = Triangle[0][2];
        newPos.y = Triangle[1][2];
        newPos.z = Triangle[2][2];
    }
  
    gl_Position = projection * view * newPos;
}

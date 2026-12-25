#version 330 core

layout(location = 0) in vec3 aPosition;
layout(location = 3) in vec4 aBarycentric;
out vec3 vBarycentric;

uniform mat4 Pyramid;
// x = topLeft.x, y = topLeft.y, z = topLeft.z, w = pos.x
// x = bottomLeft.x, y = bottomLeft.y, z = bottomLeft.z, w = pos.y
// x = bottomRight.x, y = bottomRight.y, z = bottomRight.z, w = pos.z
// x = topRight.x, y = topRight.y, z = topRight.z, w = 0

layout (std140) uniform CameraData {
    mat4 projection;
    mat4 view;
};

void main(void)
{
    vBarycentric = aBarycentric.xyz;

    vec4 newPos = vec4(0.0, 0.0, 0.0, 1.0);

    if(aPosition.x == 1 && aPosition.z == 1)
    {
        newPos.x = Pyramid[0][0];
        newPos.y = Pyramid[1][0];
        newPos.z = Pyramid[2][0];
    }
    else if(aPosition.x == -1 && aPosition.z == 1)
    {
        newPos.x = Pyramid[0][1];
        newPos.y = Pyramid[1][1];
        newPos.z = Pyramid[2][1];
    }
    else if(aPosition.x == -1 && aPosition.z == -1)
    {
        newPos.x = Pyramid[0][2];
        newPos.y = Pyramid[1][2];
        newPos.z = Pyramid[2][2];
    }
    else if(aPosition.x == 1 && aPosition.z == -1)
    {
        newPos.x = Pyramid[0][3];
        newPos.y = Pyramid[1][3];
        newPos.z = Pyramid[2][3];
    }
    else if(aPosition.x == 0 && aPosition.z == 0)
    {
        newPos.x = Pyramid[3][0];
        newPos.y = Pyramid[3][1];
        newPos.z = Pyramid[3][2];
    }
  
    gl_Position = projection * view * newPos;
}

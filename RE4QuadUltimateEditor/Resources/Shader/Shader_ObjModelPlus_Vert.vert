#version 330 core

layout(location = 0) in vec3 aPosition;
layout(location = 1) in vec3 aNormal;
layout(location = 2) in vec2 aTexCoord;
layout(location = 3) in vec4 aColor;

out vec2 texCoord;
out vec4 color;

out vec3 Normal_cameraspace;
out vec3 LightDirection_cameraspace;
flat out int NormalIsZero;
//-----------

uniform mat4 RspFixRotation;
uniform vec3 RspFixScale;
uniform vec3 RspFixPosition;

uniform mat4 RspFix2Rotation;
uniform vec3 RspFix2Scale;
uniform vec3 RspFix2Position;

uniform mat4 mRotation;
uniform vec3 mPosition;
uniform vec3 mScale;
uniform vec3 CameraPosition;

layout (std140) uniform CameraData {
    mat4 projection;
    mat4 view;
};

void main(void)
{
    texCoord = aTexCoord;
    color = aColor;
   
    mat3 normal_matrix = mat3(mRotation);
    vec3 vertex_normal = aNormal * normal_matrix;
 
    if (length(vertex_normal) > 0)
    {
        vertex_normal = normalize(vertex_normal);
    }
  
    NormalIsZero = 0;
    if(aNormal.x == 0 && aNormal.y == 0 && aNormal.z == 0)
    {
        NormalIsZero = 1;
    }

    vec4 temp1 = vec4(aPosition, 1.0) * vec4(mScale, 1.0);
    vec4 temp2 = temp1 * mRotation;
    vec4 temp3 = temp2.xyzw + vec4(mPosition, 0).xyzw;
    
    vec4 temp4 = temp3 * vec4(RspFixScale, 1.0);
    vec4 temp5 = temp4 * RspFixRotation;
    vec4 temp6 = temp5.xyzw + vec4(RspFixPosition, 0).xyzw;

    vec4 temp7 = temp6 * vec4(RspFix2Scale, 1.0);
    vec4 temp8 = temp7 * RspFix2Rotation;
    vec4 final = temp8.xyzw + vec4(RspFix2Position, 0).xyzw;

    gl_Position = projection * view * final;

     //normal
    vec3 vertexPosition_cameraspace = (final * view).xyz;
    vec3 LightPosition_cameraspace = (vec4(CameraPosition, 0) * view).xyz;

    LightDirection_cameraspace = LightPosition_cameraspace - vertexPosition_cameraspace;
    Normal_cameraspace = (vec4(vertex_normal, 0) * view).xyz;  

}
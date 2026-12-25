#version 330 core

out vec4 FragColor;

uniform vec4 mColor;

flat in int _discard;

void main()
{
    if(_discard != 0)
    {
        discard;
    }

    FragColor = mColor;
}
#version 330 core
in vec3 vBarycentric;
out vec4 FragColor;

uniform vec4 mColor;
uniform vec4 borderColor;

void main() {
    float uLineWidth = 2.0;
    float minDist = min(min(vBarycentric.x, vBarycentric.y), vBarycentric.z);
    float delta = fwidth(minDist);
    float thickness = uLineWidth * delta * 0.3;
    float line = smoothstep(thickness, thickness + delta, minDist);
    if (line > 0.4) {
      FragColor = mColor;
      if (mColor.a == 0)
      {
        discard;
      }
    }
    else
    {
      FragColor = borderColor;
    }
}
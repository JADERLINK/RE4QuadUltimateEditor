#version 330 core

layout (location = 0) in vec3 aPosition;
layout(location = 3) in vec4 aBarycentric;
out vec3 vBarycentric;

uniform vec3 mPosition; 

layout (std140) uniform CameraData {
    mat4 projection;
    mat4 view;
};

void main() {
     vBarycentric = aBarycentric.xyz;

    // 1. Transforma a posição central do objeto do Espaço do Mundo para o Espaço de Visão
    vec4 centerView = view * vec4(mPosition, 1.0);

    // 2. Aplica a escala local nos vértices do modelo
    vec3 scaledPos = aPosition * 0.9;

    // 3. Lógica do Billboard Esférico no Espaço de Visão:
    // No espaço de visão, a câmera está na origem (0,0,0) olhando para o eixo -Z.
    // O eixo X da tela é a direita da câmera e o eixo Y da tela é o topo da câmera.
    // Ao somar os offsets locais diretamente aos eixos X e Y da visão, 
    // o plano se alinha perfeitamente de frente para a câmera, independentemente de onde ela esteja.
    // 3. Aplicamos o billboard usando X para a largura e Z para a altura vertical da tela
    vec4 vertexView = centerView + vec4(scaledPos.x, scaledPos.z, 0.0, 0.0);

    // 4. Projeta para o Espaço de Corte (Clip Space) usando a matriz de projeção
    gl_Position = projection * vertexView;
}
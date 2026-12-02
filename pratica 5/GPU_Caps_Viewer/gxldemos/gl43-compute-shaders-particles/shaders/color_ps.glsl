#version 150
in vec4 Vertex_Color;
out vec4 FragColor;
uniform vec4 color;

void main()
{
  FragColor = Vertex_Color * color;
}

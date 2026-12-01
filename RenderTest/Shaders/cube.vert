#version 450

layout(set = 0, binding = 0) uniform Uniforms
{
  mat4 uMvp;
  mat4 uModel;
};

layout(location = 0) in vec3 inPos;
layout(location = 1) in vec3 inNormal;
layout(location = 2) in vec2 inUV;

layout(location = 0) out vec3 vNormal;
layout(location = 1) out vec2 vUV;

void main()
{
  gl_Position = uMvp * vec4(inPos, 1.0);
  vNormal = normalize(mat3(uModel) * inNormal);
  vUV = inUV;
}

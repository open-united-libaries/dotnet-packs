#version 450

layout(set = 0, binding = 1) uniform texture2D uTexture;
layout(set = 0, binding = 2) uniform sampler uSampler;

layout(location = 0) in vec3 vNormal;
layout(location = 1) in vec2 vUV;

layout(location = 0) out vec4 outColor;

void main()
{
  vec3 lightDir = normalize(vec3(0.5, 0.8, 0.6));
  float diff = max(dot(normalize(vNormal), lightDir), 0.0);
  float light = 0.25 + 0.75 * diff;

  vec4 albedo = texture(sampler2D(uTexture, uSampler), vUV);
  outColor = vec4(albedo.rgb * light, albedo.a);
}

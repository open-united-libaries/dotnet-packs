#version 450

const uint SHAPE_FILL_RECT     = 0u;
const uint SHAPE_DRAW_RECT     = 1u;
const uint SHAPE_FILL_CIRCLE   = 2u;
const uint SHAPE_DRAW_CIRCLE   = 3u;
const uint SHAPE_DRAW_LINE     = 4u;
const uint SHAPE_FILL_TRIANGLE = 5u;
const uint SHAPE_DRAW_TEXTURE  = 6u;

layout(std430, set = 0, binding = 2) readonly buffer DataBuffer
{
  uint data[];
};

layout(set = 1, binding = 0) uniform texture2D uTexture;
layout(set = 1, binding = 1) uniform sampler uSampler;

layout(location = 0) in vec2 vPos;
layout(location = 1) flat in uint vEntry;
layout(location = 2) in vec2 vUV;

layout(location = 0) out vec4 outColor;

float readFloat(uint index)
{
  return uintBitsToFloat(data[index]);
}

float sdBox(vec2 p, vec2 halfSize)
{
  vec2 q = abs(p) - halfSize;
  return length(max(q, 0.0)) + min(max(q.x, q.y), 0.0);
}

float sdSegment(vec2 p, vec2 a, vec2 b)
{
  vec2 pa = p - a;
  vec2 ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-6), 0.0, 1.0);
  return length(pa - ba * h);
}

float sdTriangle(vec2 p, vec2 p0, vec2 p1, vec2 p2)
{
  vec2 e0 = p1 - p0;
  vec2 e1 = p2 - p1;
  vec2 e2 = p0 - p2;
  vec2 v0 = p - p0;
  vec2 v1 = p - p1;
  vec2 v2 = p - p2;
  vec2 pq0 = v0 - e0 * clamp(dot(v0, e0) / max(dot(e0, e0), 1e-6), 0.0, 1.0);
  vec2 pq1 = v1 - e1 * clamp(dot(v1, e1) / max(dot(e1, e1), 1e-6), 0.0, 1.0);
  vec2 pq2 = v2 - e2 * clamp(dot(v2, e2) / max(dot(e2, e2), 1e-6), 0.0, 1.0);
  float s = sign(e0.x * e2.y - e0.y * e2.x);
  vec2 d = min(
    min(
      vec2(dot(pq0, pq0), s * (v0.x * e0.y - v0.y * e0.x)),
      vec2(dot(pq1, pq1), s * (v1.x * e1.y - v1.y * e1.x))),
    vec2(dot(pq2, pq2), s * (v2.x * e2.y - v2.y * e2.x)));
  return -sqrt(d.x) * sign(d.y);
}

void main()
{
  uint kind = vEntry >> 28u;
  uint off  = vEntry & 0x0FFFFFFFu;

  if (kind == SHAPE_DRAW_TEXTURE)
  {
    vec4 tint = unpackUnorm4x8(data[off + 8u]);
    outColor = texture(sampler2D(uTexture, uSampler), vUV) * tint;
    return;
  }

  float dist = 1e6;
  vec4 col = vec4(1.0);

  if (kind == SHAPE_FILL_RECT)
  {
    vec2 xy = vec2(readFloat(off + 0u), readFloat(off + 1u));
    vec2 wh = vec2(readFloat(off + 2u), readFloat(off + 3u));
    vec2 halfSize = wh * 0.5;
    dist = sdBox(vPos - (xy + halfSize), halfSize);
    col  = unpackUnorm4x8(data[off + 4u]);
  }
  else if (kind == SHAPE_DRAW_RECT)
  {
    vec2 xy = vec2(readFloat(off + 0u), readFloat(off + 1u));
    vec2 wh = vec2(readFloat(off + 2u), readFloat(off + 3u));
    float t = readFloat(off + 4u);
    vec2 halfSize = wh * 0.5;
    vec2 p = vPos - (xy + halfSize);
    float dOuter = sdBox(p, halfSize);
    float dInner = sdBox(p, max(halfSize - vec2(t), vec2(0.0)));
    dist = max(dOuter, -dInner);
    col  = unpackUnorm4x8(data[off + 5u]);
  }
  else if (kind == SHAPE_FILL_CIRCLE)
  {
    vec2 c  = vec2(readFloat(off + 0u), readFloat(off + 1u));
    float r = readFloat(off + 2u);
    dist = length(vPos - c) - r;
    col  = unpackUnorm4x8(data[off + 3u]);
  }
  else if (kind == SHAPE_DRAW_CIRCLE)
  {
    vec2 c  = vec2(readFloat(off + 0u), readFloat(off + 1u));
    float r = readFloat(off + 2u);
    float t = readFloat(off + 3u);
    dist = abs(length(vPos - c) - r) - t * 0.5;
    col  = unpackUnorm4x8(data[off + 4u]);
  }
  else if (kind == SHAPE_DRAW_LINE)
  {
    vec2 a  = vec2(readFloat(off + 0u), readFloat(off + 1u));
    vec2 b  = vec2(readFloat(off + 2u), readFloat(off + 3u));
    float t = readFloat(off + 4u);
    dist = sdSegment(vPos, a, b) - t * 0.5;
    col  = unpackUnorm4x8(data[off + 5u]);
  }
  else if (kind == SHAPE_FILL_TRIANGLE)
  {
    vec2 p0 = vec2(readFloat(off + 0u), readFloat(off + 1u));
    vec2 p1 = vec2(readFloat(off + 2u), readFloat(off + 3u));
    vec2 p2 = vec2(readFloat(off + 4u), readFloat(off + 5u));
    dist = sdTriangle(vPos, p0, p1, p2);
    col  = unpackUnorm4x8(data[off + 6u]);
  }

  float coverage = clamp(0.5 - dist, 0.0, 1.0);
  if (coverage <= 0.0)
  {
    discard;
  }

  outColor = vec4(col.rgb, col.a * coverage);
}

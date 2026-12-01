#version 450

// Command opcodes (packed in top 4 bits of offsets[gl_InstanceIndex])
const uint SHAPE_FILL_RECT     = 0u;
const uint SHAPE_DRAW_RECT     = 1u;
const uint SHAPE_FILL_CIRCLE   = 2u;
const uint SHAPE_DRAW_CIRCLE   = 3u;
const uint SHAPE_DRAW_LINE     = 4u;
const uint SHAPE_FILL_TRIANGLE = 5u;
const uint SHAPE_DRAW_TEXTURE  = 6u;

const vec2 QUAD_CORNERS[6] = vec2[6](
  vec2(0.0, 0.0),
  vec2(1.0, 0.0),
  vec2(1.0, 1.0),
  vec2(0.0, 0.0),
  vec2(1.0, 1.0),
  vec2(0.0, 1.0)
);

layout(set = 0, binding = 0) uniform Uniforms
{
  vec2 uScreenSize;
};

layout(std430, set = 0, binding = 1) readonly buffer OffsetBuffer
{
  uint offsets[];
};

layout(std430, set = 0, binding = 2) readonly buffer DataBuffer
{
  uint data[];
};

layout(location = 0) out vec2 vPos;
layout(location = 1) flat out uint vEntry;
layout(location = 2) out vec2 vUV;

float readFloat(uint index)
{
  return uintBitsToFloat(data[index]);
}

void main()
{
  uint entry = offsets[gl_InstanceIndex];
  uint kind  = entry >> 28u;
  uint off   = entry & 0x0FFFFFFFu;
  vec2 corner = QUAD_CORNERS[gl_VertexIndex];

  vec2 pos = vec2(0.0);
  vec2 uv  = vec2(0.0);

  if (kind == SHAPE_FILL_RECT || kind == SHAPE_DRAW_RECT)
  {
    float x = readFloat(off + 0u);
    float y = readFloat(off + 1u);
    float w = readFloat(off + 2u);
    float h = readFloat(off + 3u);
    vec2 minP = vec2(x, y) - 1.0;
    vec2 maxP = vec2(x + w, y + h) + 1.0;
    pos = mix(minP, maxP, corner);
  }
  else if (kind == SHAPE_FILL_CIRCLE)
  {
    float cx = readFloat(off + 0u);
    float cy = readFloat(off + 1u);
    float r  = readFloat(off + 2u);
    vec2 minP = vec2(cx - r, cy - r) - 1.0;
    vec2 maxP = vec2(cx + r, cy + r) + 1.0;
    pos = mix(minP, maxP, corner);
  }
  else if (kind == SHAPE_DRAW_CIRCLE)
  {
    float cx = readFloat(off + 0u);
    float cy = readFloat(off + 1u);
    float r  = readFloat(off + 2u);
    float t  = readFloat(off + 3u);
    float outer = r + t * 0.5;
    vec2 minP = vec2(cx - outer, cy - outer) - 1.0;
    vec2 maxP = vec2(cx + outer, cy + outer) + 1.0;
    pos = mix(minP, maxP, corner);
  }
  else if (kind == SHAPE_DRAW_LINE)
  {
    vec2 a = vec2(readFloat(off + 0u), readFloat(off + 1u));
    vec2 b = vec2(readFloat(off + 2u), readFloat(off + 3u));
    float t = readFloat(off + 4u);
    vec2 d = b - a;
    float len = length(d);
    vec2 dir = len > 1e-5 ? d / len : vec2(1.0, 0.0);
    vec2 perp = vec2(-dir.y, dir.x);
    float halfW = t * 0.5 + 1.0;
    pos = mix(a - dir * halfW, b + dir * halfW, corner.x)
        + perp * (corner.y * 2.0 - 1.0) * halfW;
  }
  else if (kind == SHAPE_FILL_TRIANGLE)
  {
    vec2 p0 = vec2(readFloat(off + 0u), readFloat(off + 1u));
    vec2 p1 = vec2(readFloat(off + 2u), readFloat(off + 3u));
    vec2 p2 = vec2(readFloat(off + 4u), readFloat(off + 5u));
    vec2 minP = min(p0, min(p1, p2)) - 1.0;
    vec2 maxP = max(p0, max(p1, p2)) + 1.0;
    pos = mix(minP, maxP, corner);
  }
  else if (kind == SHAPE_DRAW_TEXTURE)
  {
    float x  = readFloat(off + 0u);
    float y  = readFloat(off + 1u);
    float w  = readFloat(off + 2u);
    float h  = readFloat(off + 3u);
    float u0 = readFloat(off + 4u);
    float v0 = readFloat(off + 5u);
    float u1 = readFloat(off + 6u);
    float v1 = readFloat(off + 7u);
    pos = vec2(x, y) + vec2(w, h) * corner;
    uv  = mix(vec2(u0, v0), vec2(u1, v1), corner);
  }

  vec2 ndc = (pos / uScreenSize) * 2.0 - 1.0;
  ndc.y = -ndc.y; // top-left (0,0) -> NDC (-1, +1)
  gl_Position = vec4(ndc, 0.0, 1.0);
  vPos   = pos;
  vEntry = entry;
  vUV    = uv;
}

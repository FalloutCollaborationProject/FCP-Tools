#version 450
layout(location = 0) in vec2 p;
layout(location = 0) out vec4 outColor;

layout(set = 2, binding = 0) uniform MaterialUniforms
{
    vec4 _Color; // @color @default = vec4(1.0, 1.0, 1.0, 1.0)
    float _AgeSecs;
    float _RandomPerObject;
    float _Departure;
} u;

const vec3 cyan = vec3(0.05, 0.85, 1.0);

void main()
{
    // Keep the contact light tight while a softer haze spreads around the foot.
    float t = u._AgeSecs;
    float collapse = smoothstep(0.56 + 0.1 * u._Departure, 0.87, t);
    vec2 q = p / vec2(0.30, 0.19);
    float glow = exp(-dot(q, q) * 1.6) * (0.34 + 0.85 * exp(-t * 14.0));
    float spread = smoothstep(0.0, 0.42, t) * (1.0 - collapse);
    vec2 haze = (p - vec2(0.0, 0.055)) / mix(vec2(0.36, 0.28), vec2(0.76, 0.55), spread);
    glow += 0.23 * exp(-2.4 * dot(haze, haze)) * (1.0 - smoothstep(0.8, 1.0, length(p)));
    outColor = vec4(cyan * glow * (1.0 - collapse) * u._Color.a, 1.0);
}

#version 450

layout(location = 0) in vec2 vUv;
layout(location = 0) out vec4 outColor;

layout(set = 2, binding = 0) uniform MaterialUniforms
{
    // Seconds, cycle fraction, ticks since emission (-1 before first pulse), radius in tiles.
    vec4 _Aura; // @default = vec4(0.0, 0.0, -1.0, 3.0)
    float _Extent; // @default = 2.8
} u;

void main()
{
    vec2 p = (2.0 * vUv - 1.0) * u._Extent;
    float r = length(p);
    float t = u._Aura.x * 6.2831853;
    float age = u._Aura.z;
    float charge = smoothstep(0.8, 1.0, u._Aura.y);
    float flash = age < 0.0 ? 0.0 : pow(max(0.0, 1.0 - age / 90.0), 3.5);

    // Periodic waves keep the moving halo seamless across the one-minute clock wrap.
    float ripple = sin(3.0 * p.x + t / 5.0) * cos(3.5 * p.y - t / 3.0);
    float breath = 1.0 + 0.07 * sin(t / 4.0);
    // Swell the entire halo on discharge, then ease back to its resting size.
    float pulse = smoothstep(0.0, 12.0, age) * (1.0 - smoothstep(12.0, 60.0, age));
    // Keep the ripple in the core and taper the Gaussian tail before the quad edge.
    float d = r / mix(2.0, u._Aura.w, pulse);
    float distortion = (0.04 + 0.03 * pulse) * ripple * (1.0 - smoothstep(0.4, 1.0, d));
    float falloff = d / (1.0 + distortion);
    float halo = exp(-2.7 * falloff * falloff) * (1.0 - smoothstep(1.0, 1.4, d));
    float intensity = 0.12 * halo * (breath + charge + 2.5 * flash);

    outColor = vec4(vec3(0.47, 1.0, 0.31) * intensity, 1.0);
}

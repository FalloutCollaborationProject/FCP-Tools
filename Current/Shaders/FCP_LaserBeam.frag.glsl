#version 450

layout(location = 0) in vec2 vUv;
layout(location = 0) out vec4 outColor;

layout(set = 2, binding = 0) uniform MaterialUniforms
{
    // Length in tiles, game seconds since launch, shot seed, ticks since impact (zero in flight).
    vec4 _Beam; // @default = vec4(1.0, 0.0, 0.0, 0.0)
    float _GreenBeam; // @default = 0.0
} u;

const vec3 redBeam = vec3(1.0, 0.025, 0.012);
const float coreWidth = 0.075;
const float glowStrength = 0.36;
const float pulseSpeed = 21.0; // tiles per second
const float pulseStrength = 0.4;
const float flicker = 0.055;

void main()
{
    vec3 beamColor = mix(redBeam, vec3(0.12, 1.0, 0.15), u._GreenBeam);
    vec3 pulseColor = mix(vec3(1.0, 0.42, 0.16), vec3(0.48, 1.0, 0.52), u._GreenBeam);
    vec3 coreColor = mix(vec3(1.0, 0.91, 0.84), vec3(0.88, 1.0, 0.91), u._GreenBeam);
    float lengthTiles = u._Beam.x;
    float time = u._Beam.y;
    float phase = u._Beam.z * 2.4;
    float along = vUv.y * lengthTiles;
    float d = abs(2.0 * vUv.x - 1.0);

    // Broaden subpixel cores while conserving their brightness at distant zooms.
    float pixelWidth = length(vec2(dFdx(vUv.x), dFdy(vUv.x)));
    float width = max(coreWidth, pixelWidth);
    float pulse = pulseStrength * pow(max(0.0, cos((along - pulseSpeed * time) * 1.35 + phase)), 5.0);
    width *= 1.0 + pulse;
    float core = exp(-d * d / (width * width)) * (coreWidth * (1.0 + pulse) / width);
    float inner = exp(-32.0 * d * d);
    float halo = exp(-5.5 * d * d);

    float intensity = 1.0 + flicker * sin(time * 87.0 + phase);

    float ends = smoothstep(0.0, min(0.055, 0.45 * lengthTiles), min(along, lengthTiles - along));
    vec3 light = coreColor * core
               + beamColor * (inner + glowStrength * halo) * (1.0 + 1.2 * pulse);
    light += pulseColor * pulse * exp(-12.0 * d * d);
    float fade = 1.0 - smoothstep(1.0, 6.0, u._Beam.w);
    outColor = vec4(light * intensity * ends * fade, 1.0);
}

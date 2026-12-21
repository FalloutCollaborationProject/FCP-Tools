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

// Triangular waves at unrelated frequencies give the arcs sharp corners.
float zig(float x)
{
    return abs(fract(x) * 2.0 - 1.0) - 0.5;
}

void main()
{
    float t = u._AgeSecs;
    float seed = mod(u._RandomPerObject, 4093.0) * 0.017;
    float h = p.y * 0.5 + 0.4;
    float flow = h + (1.0 - 2.0 * u._Departure) * t * 0.85;
    float phase = seed + flow * 4.0;
    float jitter = zig(phase) + 0.45 * zig(phase * 3.7) + 0.2 * zig(phase * 11.3);
    float collapse = smoothstep(0.56 + 0.1 * u._Departure, 0.87, t);
    // Sharp onset followed by two weaker pressure pulses travelling up the shaft.
    float flare = 1.0 - smoothstep(0.0, 0.13, t);
    float travel = t - 0.16 * h - 0.035 * fract(seed);
    float surge = 1.0 - smoothstep(0.0, 0.075, abs(travel - 0.19));
    surge += 0.72 * (1.0 - smoothstep(0.0, 0.055, abs(travel - 0.46)));
    float kick = (flare + surge) * smoothstep(0.04, 0.24, h);
    float radius = mix(0.23 + 0.07 * jitter + 0.1 * flare, 0.012, collapse);
    float x = p.x + jitter * (0.035 + 0.07 * collapse);
    radius += 0.075 * kick;
    x += kick * (0.09 * jitter + 0.04 * sin(phase * 4.0));
    // Rolling lobes feed into the foot and soften the shaft's jagged outline.
    float foot = (1.0 - smoothstep(0.05, 0.26, h)) * (1.0 - collapse);
    float roll = seed + 14.0 * t + 21.0 * h;
    float ripple = sin(roll + 5.0 * x + 0.8 * sin(roll * 0.7 - 8.0 * x));
    float eddy = sin(12.0 * x - 28.0 * h - 14.0 * t + seed);
    radius += foot * (0.058 * ripple + 0.028 * eddy - 0.06 * jitter);
    x += foot * 0.035 * sin(roll * 0.85);
    radius += 0.26 * (1.0 - smoothstep(0.045, 0.24, h)) * (1.0 - collapse);
    radius *= 1.0 - 0.55 * smoothstep(0.53, 0.86, h);
    float d = length(vec2(x, min(h - 0.055 + foot * 0.012 * eddy, 0.0) * 3.65));
    float aa = max(fwidth(p.x), 0.002);
    float core = 1.0 - smoothstep(radius * 0.52, radius + aa, d);
    float halo = exp(-d * 1.8 / (radius + 0.06));
    vec3 light = vec3(1.0, 1.18, 1.22) * core + cyan * halo * 1.65;

    light *= 1.0 - 0.56 * foot;
    float folds = 1.0 - smoothstep(0.0, 0.09, abs(d - radius + 0.07 * eddy));
    light += cyan * foot * folds * (0.28 + 0.16 * ripple);

    // Roots span 0.22–0.64 with at most 0.17 reach in either direction.
    if (collapse < 1.0 && h >= 0.05 && h <= 0.81)
    {
        // Separate clocks and free-floating paths let sparks drift off the shaft.
        float side = seed + step(0.0, p.x) * 7.31;
        float sparks = 0.0;
        for (int i = 0; i < 3; i++)
        {
            float id = side + float(i) * 11.9;
            float burst = t * (5.0 + 6.0 * fract(id * 0.743)) + fract(id * 0.319);
            float age = fract(burst);
            if (age >= 0.74)
                continue;

            float path = id + floor(burst) * 3.71;
            vec4 variation = fract(sin(path * vec4(1.1, 2.3, 3.7, 5.9)) * 437.5);
            float root = 0.22 + 0.42 * variation.x;
            float reach = mix(0.07, 0.17, variation.y);
            float y = (h - root) / reach * (2.0 * step(0.5, variation.z) - 1.0);
            if (y <= -0.05 || y >= 1.0)
                continue;

            float bend = 0.21 * zig(y * 2.7 + path) + 0.08 * zig(y * 6.1 - path);
            // Choose radial direction independently of the vertical direction.
            float direction = fract(sin(path * 6.83) * 731.7) * 2.0 - 1.0;
            float start = 0.18 + 0.24 * variation.w + 0.17 * mix(1.0 - age, age, step(0.0, direction));
            float offset = abs(p.x) - start - 0.42 * direction * y - bend;
            float fork = offset + sign(direction) * 0.36 * (y - 0.38);
            float bolt = exp(-abs(offset) / (0.009 + aa));
            bolt += 0.7 * smoothstep(0.38, 0.48, y) * exp(-abs(fork) / (0.006 + aa));
            bolt *= smoothstep(-0.05, 0.04, y) * (1.0 - smoothstep(0.68, 1.0, y));
            sparks += bolt * (1.0 - smoothstep(0.14, 0.74, age));
        }
        light += vec3(0.56, 1.4, 1.6) * sparks * (1.0 - collapse);
    }
    float mask = smoothstep(-0.095, -0.025, h) * (1.0 - smoothstep(0.58, 0.89, h));
    mask *= (1.0 - smoothstep(0.8, 1.0, d)) * (1.0 - smoothstep(0.78, 0.94, t));
    outColor = vec4(light * mask * u._Color.a, 1.0);
}

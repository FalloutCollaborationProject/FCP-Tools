#version 450
layout(location = 0) in vec3 inPosition; // @vertex Position required
layout(location = 0) out vec2 p;
layout(push_constant) uniform Push { mat4 modelMatrix; } push;
layout(set = 0, binding = 0) uniform VertexUniforms { mat4 ViewProj; } camera;

void main()
{
    vec3 pos = inPosition;
    p = pos.xz * 2.0;
    // Anchor the shaft near the south edge of the quad, leaving room for the flare.
    pos.z += 0.40;
    gl_Position = camera.ViewProj * push.modelMatrix * vec4(pos, 1.0);
}

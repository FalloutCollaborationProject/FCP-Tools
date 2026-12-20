#version 450

layout(location = 0) in vec3 inPosition; // @vertex Position required
layout(push_constant) uniform Push { mat4 modelMatrix; } push;
layout(set = 0, binding = 0) uniform VertexUniforms
{
    mat4 ViewProj;
} uVertex;

layout(location = 0) out vec2 vUv;
layout(location = 1) flat out float vBeamWidth;

void main()
{
    gl_Position = uVertex.ViewProj * push.modelMatrix * vec4(inPosition, 1.0);
    vBeamWidth = length(push.modelMatrix[0].xyz);
    vUv = inPosition.xz + 0.5;
}

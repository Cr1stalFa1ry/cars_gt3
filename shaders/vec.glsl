#version 330 core

layout (location = 0) in vec3 aPosition;
layout (location = 1) in vec3 aNormals;
layout (location = 2) in vec2 aTexture;

uniform mat4 uProjection;
uniform mat4 uModel;
uniform mat4 uView;

out vec2 TexCoord;
out vec3 normal;
out vec3 f_pos;

void main()
{
    normal = normalize(mat3(uModel) * aNormals);

    f_pos = vec3 (uModel * vec4(aPosition, 1.0));

    gl_Position = uProjection * uView * uModel * vec4(aPosition, 1.0);

    TexCoord = aTexture;
}

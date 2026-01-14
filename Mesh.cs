using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

public class Mesh : IDisposable
{
    // Основа по отрисовке меша
    private int _vao;
    private int _vboVertices;
    private int _vboNormals;
    private int _vboUvs;
    private int _ebo;
    private int _indexCount;

    // 
    private int _textureId; 
    private int _normalMapId;    // Normal
    private int _ormMapId; // AO + Metallic + Roughness

    // Параметры материала
    private Vector3 _diffuseColor; 
    private Vector3 _specularColor;
    private Vector3 _ambientColor;
    private float _shininess;
    private float _opacity;

    //public Vector3 Center { get; private set; }
    // float minX = float.MaxValue, minY = float.MaxValue, minZ = float.MaxValue; 
    // float maxX = float.MinValue, maxY = float.MinValue, maxZ = float.MinValue; 
    // for (int i = 0; i < vertices.Length; i += 3) 
    // { 
    //     minX = Math.Min(minX, vertices[i]); 
    //     minY = Math.Min(minY, vertices[i+1]); 
    //     minZ = Math.Min(minZ, vertices[i+2]); 
    //     maxX = Math.Max(maxX, vertices[i]); 
    //     maxY = Math.Max(maxY, vertices[i+1]); 
    //     maxZ = Math.Max(maxZ, vertices[i+2]); 
    // } 
    // Center = new Vector3((minX + maxX) / 2, (minY + maxY) / 2, (minZ + maxZ) / 2);
    public Mesh(
        float[] vertices, 
        float[] normals, 
        float[] uvs, 
        int[] indices, 
        
        Vector3 diffuseColor,
        Vector3 specularColor,
        Vector3 ambientColor,
        float shininess,
        float opacity,
        
        int textureId, 
        int normalMapId = 0, 
        int ormMapId = 0)
    {
        _indexCount = indices.Length;

        _diffuseColor = diffuseColor;
        _specularColor = specularColor;
        _ambientColor = ambientColor;
        _shininess = shininess;
        _opacity = opacity;

        _textureId = textureId;
        _normalMapId = normalMapId;
        _ormMapId = ormMapId;

        _vao = GL.GenVertexArray();
        GL.BindVertexArray(_vao);

        _vboVertices = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vboVertices);
        GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.StaticDraw);
        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
        GL.EnableVertexAttribArray(0);

        _vboNormals = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vboNormals);
        GL.BufferData(BufferTarget.ArrayBuffer, normals.Length * sizeof(float), normals, BufferUsageHint.StaticDraw);
        GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
        GL.EnableVertexAttribArray(1);

        _vboUvs = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vboUvs);
        GL.BufferData(BufferTarget.ArrayBuffer, uvs.Length * sizeof(float), uvs, BufferUsageHint.StaticDraw);
        GL.VertexAttribPointer(2, 2, VertexAttribPointerType.Float, false, 2 * sizeof(float), 0);
        GL.EnableVertexAttribArray(2);

        _ebo = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ElementArrayBuffer, _ebo);
        GL.BufferData(BufferTarget.ElementArrayBuffer, indices.Length * sizeof(int), indices, BufferUsageHint.StaticDraw);

        GL.BindVertexArray(0);
    }

    public void Draw(int shaderProgram, int modelMatrixLocation, Matrix4 modelMat)
    {
        GL.UniformMatrix4(modelMatrixLocation, false, ref modelMat);

        GL.BindVertexArray(_vao);

        GL.Uniform3(GL.GetUniformLocation(shaderProgram, "material.ambient"), _ambientColor);
        GL.Uniform3(GL.GetUniformLocation(shaderProgram, "material.diffuse"), _diffuseColor);
        GL.Uniform3(GL.GetUniformLocation(shaderProgram, "material.specular"), _specularColor);
        GL.Uniform1(GL.GetUniformLocation(shaderProgram, "material.shininess"), 128f * 0.5f);
        GL.Uniform1(GL.GetUniformLocation(shaderProgram, "material.opacity"), _opacity);
        
        GL.ActiveTexture(TextureUnit.Texture0);
        GL.BindTexture(TextureTarget.Texture2D, _textureId);

        if (_normalMapId > 0) {
            GL.ActiveTexture(TextureUnit.Texture1);
            GL.BindTexture(TextureTarget.Texture2D, _normalMapId);
        }

        if (_ormMapId > 0) {
            GL.ActiveTexture(TextureUnit.Texture2);
            GL.BindTexture(TextureTarget.Texture2D, _ormMapId);
        }
        
        // Рисуем меш
        GL.DrawElements(PrimitiveType.Triangles, _indexCount, DrawElementsType.UnsignedInt, 0);
        GL.BindVertexArray(0);
        
        GL.BindTexture(TextureTarget.Texture2D, 0);
    }

    public void Dispose()
    {
        GL.DeleteVertexArray(_vao);
        GL.DeleteBuffer(_vboVertices);
        GL.DeleteBuffer(_vboNormals);
        GL.DeleteBuffer(_vboUvs);
        GL.DeleteBuffer(_ebo);
    }
}
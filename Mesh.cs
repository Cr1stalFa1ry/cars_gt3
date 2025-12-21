using OpenTK.Graphics.OpenGL4;

public class Mesh : IDisposable
{
    private int _vao;
    private int _vboVertices;
    private int _vboNormals;
    private int _vboUvs;
    private int _ebo;
    private int _indexCount;
    private int _textureId; // Diffuse
    private int _normalMapId;    // Normal
    private int _ormMapId; // Ambient

    public Mesh(float[] vertices, float[] normals, float[] uvs, int[] indices, int textureId, int normalMapId = 0, int ormMapId = 0)
    {
        _indexCount = indices.Length;
        _textureId = textureId;
        _normalMapId = normalMapId;
        _ormMapId = ormMapId;

        // 1. Генерация VAO
        _vao = GL.GenVertexArray();
        GL.BindVertexArray(_vao);

        // 2. Вершины (Location = 0)
        _vboVertices = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vboVertices);
        GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.StaticDraw);
        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
        GL.EnableVertexAttribArray(0);

        // 3. Нормали (Location = 1)
        _vboNormals = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vboNormals);
        GL.BufferData(BufferTarget.ArrayBuffer, normals.Length * sizeof(float), normals, BufferUsageHint.StaticDraw);
        GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
        GL.EnableVertexAttribArray(1);

        // 4. Текстурные координаты (Location = 2)
        _vboUvs = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vboUvs);
        GL.BufferData(BufferTarget.ArrayBuffer, uvs.Length * sizeof(float), uvs, BufferUsageHint.StaticDraw);
        GL.VertexAttribPointer(2, 2, VertexAttribPointerType.Float, false, 2 * sizeof(float), 0);
        GL.EnableVertexAttribArray(2);

        // 5. Индексы (EBO)
        _ebo = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ElementArrayBuffer, _ebo);
        GL.BufferData(BufferTarget.ElementArrayBuffer, indices.Length * sizeof(int), indices, BufferUsageHint.StaticDraw);

        GL.BindVertexArray(0);
    }

    public void Draw()
    {
        GL.BindVertexArray(_vao);
        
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
using System.Numerics;
using OpenTK.Graphics.OpenGL4;

public struct Vertex
{
    public Vector3 Position;
    public Vector3 Normal;
    public Vector2 TexCoords;
}

public struct Texture
{
    public uint Id;
    public string Type;
}

public class Mesh
{
    private int _vao, _vbo, _ebo;
    public List<Vertex>? Vertices;  
    public List<uint>? Indices;
    public List<Texture>? Textures;

    public Mesh(List<Vertex> vertices, List<uint> indices, List<Texture>? textures)
    {
        Vertices = vertices;
        Indices = indices;
        Textures = textures;

        SetupMesh();
    }

    // инициализируем VAO, VBO, EBO
    private void SetupMesh()
    {
        _vao = GL.GenVertexArray();
        _vbo = GL.GenBuffer();
        _ebo = GL.GenBuffer();

        GL.BindVertexArray(_vao);
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);

        //GL.BufferData(BufferTarget.ArrayBuffer, Vertices.Count , Vertices, BufferUsageHint.StaticDraw);
    }   
}

using System.Numerics;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

using Loader;

public class Grid
{
    private int _vao;
    private int _vbo;
    private int _shaderProgram;
    private int _vertexCount;
    private ShaderLoader _loader = new ShaderLoader();
    
    public Grid(int size = 10, float step = 1.0f)
    {
        GenerateGrid(size, step);
        CompileShaders();
    }
    
    private void GenerateGrid(int size, float step)
    {
        var vertices = new List<float>();
        
        // Генерация линий сетки
        for (int i = -size; i <= size; i++)
        {
            // Горизонтальные линии
            vertices.AddRange(new[] { -size * step, 0f, i * step });
            vertices.AddRange(new[] { size * step, 0f, i * step });
            
            // Вертикальные линии
            vertices.AddRange(new[] { i * step, 0f, -size * step });
            vertices.AddRange(new[] { i * step, 0f, size * step });
        }
        
        _vertexCount = vertices.Count / 3;
        
        // Создание VAO и VBO
        _vao = GL.GenVertexArray();
        _vbo = GL.GenBuffer();
        
        GL.BindVertexArray(_vao);
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, vertices.Count * sizeof(float), 
                     vertices.ToArray(), BufferUsageHint.StaticDraw);
        
        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
        GL.EnableVertexAttribArray(0);
        
        GL.BindVertexArray(0);
    }
    
    private void CompileShaders()
    {
        string vertexShader = _loader.ReadShaderFile("vertexShaderGrid.glsl");
        string fragmentShader = _loader.ReadShaderFile("fragmentShaderGrid.frag");
            
        _shaderProgram = ShaderProgramProvider.CreateProgram(vertexShader, fragmentShader);
    }
    
    public void Render(Matrix4 projection, Matrix4 view, Matrix4 model)
    {
        GL.UseProgram(_shaderProgram);
        
        // Установка uniform-переменных
        int projLoc = GL.GetUniformLocation(_shaderProgram, "uProjection");
        int viewLoc = GL.GetUniformLocation(_shaderProgram, "uView");
        int modelLoc = GL.GetUniformLocation(_shaderProgram, "uModel");
        int colorLoc = GL.GetUniformLocation(_shaderProgram, "uColor");
        
        GL.UniformMatrix4(projLoc, false, ref projection);
        GL.UniformMatrix4(viewLoc, false, ref view);
        GL.UniformMatrix4(modelLoc, false, ref model);
        
        GL.BindVertexArray(_vao);
        GL.Uniform3(colorLoc, 0.3f, 0.3f, 0.3f);
        GL.DrawArrays(PrimitiveType.Lines, 0, _vertexCount);
        
        GL.Uniform3(colorLoc, 1.0f, 0.0f, 0.0f); // Красный для X
        GL.DrawArrays(PrimitiveType.Lines, 0, 2); // Первые 2 точки - ось X
        
        GL.Uniform3(colorLoc, 0.0f, 0.0f, 1.0f); // Синий для Z
        GL.DrawArrays(PrimitiveType.Lines, 2, 2); // Следующие 2 точки - ось Z
    }
}
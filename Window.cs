// OpenTK
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

// директивы всмопогательных классов
using Loader;

namespace LabWindow;

class Lab6Window : GameWindow
{
    private Grid? _grid = null;
    private Camera _camera;
    private ShaderLoader _loader;
    private Model _model;
    private const string path_to_ferrari_296 = "C:/Users/User/Desktop/ferrari-296-gt3-verstappen/source/ferrari__296_gt3_20_lives_nd_verstappen_com.glb";
    //private Object _model

    /// <summary>
    /// vao, vbo, ebo, шейдерная программа
    /// </summary>
    private int _vao;
    private int _vboVert;
    private int _vboNorm;
    private int _vboUV;
    private int _ebo;
    private int _shaderProgram;

    /// <summary>
    /// Матрицы модели, вида, проецирования
    /// </summary>
    private Matrix4 _projectionMat;
    private Matrix4 _modelMat;
    private Matrix4 _viewMat;
    private Matrix4 _projectionMatGrid;
    private Matrix4 _modelMatGrid;
    private int _locProjectionMat;
    private int _locModelMat;
    private int _locViewMat;

    private float _deltaTime;
    private float _fov = 25.0f;

    private float _modelXPosition = 0f;
    private float _modelYPosition = 0f;
    private float _modelZPosition = -5f;
    private float _modelXRotation = 0f;
    private float _modelYRotation = 0f;

    private float _gridYPosition = -9f;

    private float _pointLightXPosition = 0.0f;
    private float _pointLightYPosition = 5.0f;
    private float _pointLightZPosition = -5.0f;

    private float _task = 0f;

    public Lab6Window(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings)
        : base(gameWindowSettings, nativeWindowSettings)
    {
        _camera = new Camera(new Vector3(0f, 0f, 3f));
        _loader = new ShaderLoader();
        _model = new Model(path_to_ferrari_296);
        //_model = new ObjModel("vikings_room.obj");
    }

    protected override void OnLoad()
    {
        base.OnLoad();
        GL.ClearColor(0.1f, 0.1f, 0.1f, 0f);
        CursorState = CursorState.Grabbed;

        _grid = new Grid(200, 10.0f);

        Console.WriteLine("Model loaded:");
        Console.WriteLine($"Vertices count: {_model.Vertices.Count / 3}");
        Console.WriteLine($"Normals count: {_model.Normals.Count / 3}");
        Console.WriteLine($"Textures count: {_model.Textures.Count / 2}");
        Console.WriteLine($"Indices count: {_model.Indices.Count / 3}");

        // foreach (string path in _model.TexturePaths)
        // {
        //     int textureId = TextureLoader.LoadTexture(path); 
        //     _model.TextureIds.Add(textureId);
        // }

        _vao = GL.GenVertexArray();
        _vboVert = GL.GenBuffer();
        _vboNorm = GL.GenBuffer();
        _vboUV = GL.GenBuffer();
        _ebo = GL.GenBuffer();

        // _shaderProgram = ShaderProgramProvider.CreateProgram(
        //     _loader.ReadShaderFile("vertexShader.glsl"),
        //     _loader.ReadShaderFile("fragmentShader.frag")
        // );

        _shaderProgram = ShaderProgramProvider.CreateProgram(
            _loader.ReadShaderFile("vec.glsl"),
            _loader.ReadShaderFile("frag.frag")
        );

        RebuildGeometry();
    }


    protected override void OnRenderFrame(FrameEventArgs args)
    {
        base.OnRenderFrame(args);
        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
        GL.Enable(EnableCap.DepthTest);

        _deltaTime = (float)args.Time;

        _projectionMatGrid = Matrix4.CreatePerspectiveFieldOfView(
            MathHelper.DegreesToRadians(_fov),
            (float)Size.X / Size.Y,
            3f,
            400f
        );

        _modelMatGrid = Matrix4.Identity
                    * Matrix4.CreateScale(0.5f)
                    * Matrix4.CreateTranslation(0f, _gridYPosition, 0f);

        _viewMat = _camera.GetViewMatrix();

        if (_grid != null)
            _grid.Render(_projectionMatGrid, _viewMat, _modelMatGrid);

        GL.BindVertexArray(_vao);
        GL.UseProgram(_shaderProgram);

        _projectionMat = Matrix4.CreatePerspectiveFieldOfView(
                MathHelper.DegreesToRadians(_fov),
                (float)Size.X / Size.Y,
                3f,
                400f
            );

        _modelMat = Matrix4.Identity
                    * Matrix4.CreateScale(1f)
                    * Matrix4.CreateRotationY(MathHelper.DegreesToRadians(_modelYRotation))
                    * Matrix4.CreateRotationX(MathHelper.DegreesToRadians(_modelXRotation))
                    * Matrix4.CreateTranslation(_modelXPosition, _modelYPosition, _modelZPosition);

        _locProjectionMat = GL.GetUniformLocation(_shaderProgram, "uProjection");
        _locModelMat = GL.GetUniformLocation(_shaderProgram, "uModel");
        _locViewMat = GL.GetUniformLocation(_shaderProgram, "uView");
        GL.UniformMatrix4(_locProjectionMat, false, ref _projectionMat);
        GL.UniformMatrix4(_locModelMat, false, ref _modelMat);
        GL.UniformMatrix4(_locViewMat, false, ref _viewMat);

        // инициализация юниформ перменных
        InitUniformVariables();

        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "materialIndex"), 0);

        // if (_model.TextureIds.Count > 0)
        // {
        //     // Активируем первый текстурный слот (текстурный юнит 0)
        //     GL.ActiveTexture(TextureUnit.Texture0); 
        //     // Привязываем ID вашей текстуры (для простоты берем первую)
        //     GL.BindTexture(TextureTarget.Texture2D, _model.TextureIds[0]);
        // }

        GL.PolygonMode(TriangleFace.FrontAndBack, PolygonMode.Fill);
        GL.DrawElements(PrimitiveType.Triangles, _model.Indices.Count, DrawElementsType.UnsignedInt, 0);

        // GL.PolygonMode(TriangleFace.FrontAndBack, PolygonMode.Fill);
        // GL.DrawElements(PrimitiveType.Triangles, Indices.Count, DrawElementsType.UnsignedInt, 0);

        SwapBuffers();
    }


    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);
        var kb = KeyboardState;
        var mouse = MouseState;

        var deltaX = mouse.Delta.X;
        var deltaY = mouse.Delta.Y;

        _camera.ProcessMouseMovement(deltaX, deltaY);

        if (kb.IsKeyPressed(Keys.Escape))
            Close();

        if (kb.IsKeyPressed(Keys.Tab))
            _task++;

        if (kb.IsKeyDown(Keys.Minus) && _fov > 5)
            _fov -= 0.5f;
        if (kb.IsKeyDown(Keys.Equal) && _fov < 179)
            _fov += 0.5f;

        // if (kb.IsKeyDown(Keys.Minus) && _x > 1)
        //     _x -= 0.5f;
        // if (kb.IsKeyDown(Keys.Equal) && _x < 5)
        //     _x += 0.5f;

        if (kb.IsKeyDown(Keys.O))
            _gridYPosition += 0.1f;
        else if (kb.IsKeyDown(Keys.L))
            _gridYPosition -= 0.1f;

        if (_task % 3 == 0)
            ControlObject(kb);
        else if (_task % 3 == 1)
            ControlCamera(kb);
        else if (_task % 3 == 2)
            ControlPointLight(kb);
    }

    private void RebuildGeometry()
    {
        GL.BindVertexArray(_vao);

        GL.BindBuffer(BufferTarget.ArrayBuffer, _vboVert);
        GL.BufferData(
            BufferTarget.ArrayBuffer,
            _model.Vertices.Count * sizeof(float),
            _model.Vertices.ToArray(),
            BufferUsageHint.StaticDraw
        );
        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 0, 0);
        GL.EnableVertexAttribArray(0);

        GL.BindBuffer(BufferTarget.ArrayBuffer, _vboNorm);
        GL.BufferData(
            BufferTarget.ArrayBuffer,
            _model.Normals.Count * sizeof(float),
            _model.Normals.ToArray(),
            BufferUsageHint.StaticDraw
        );
        GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, 0, 0);
        GL.EnableVertexAttribArray(1);

        GL.BindBuffer(BufferTarget.ArrayBuffer, _vboUV);
        GL.BufferData(
            BufferTarget.ArrayBuffer,
            _model.Textures.Count * sizeof(float),
            _model.Textures.ToArray(),
            BufferUsageHint.StaticDraw
        );
        GL.VertexAttribPointer(2, 2, VertexAttribPointerType.Float, false, 0, 0);
        GL.EnableVertexAttribArray(2);

        GL.BindBuffer(BufferTarget.ElementArrayBuffer, _ebo);
        GL.BufferData(
            BufferTarget.ElementArrayBuffer,
            _model.Indices.Count * sizeof(uint),
            _model.Indices.ToArray(),
            BufferUsageHint.StaticDraw
        );

        // отвязываем vao
        GL.BindVertexArray(0);
    }

    private void ControlPointLight(KeyboardState kb)
    {
        // Перемещение по Z
        if (kb.IsKeyDown(Keys.W))
            _pointLightZPosition -= 0.1f;
        if (kb.IsKeyDown(Keys.S))
            _pointLightZPosition += 0.1f;

        // Перемещение по X
        if (kb.IsKeyDown(Keys.A))
            _pointLightXPosition -= 0.1f;
        if (kb.IsKeyDown(Keys.D))
            _pointLightXPosition += 0.1f;

        // Перемещение по Y
        if (kb.IsKeyDown(Keys.Z))
            _pointLightYPosition -= 0.1f;
        if (kb.IsKeyDown(Keys.X))
            _pointLightYPosition += 0.1f;
    }

    private void ControlObject(KeyboardState kb)
    {
        // Перемещение по Z
        if (kb.IsKeyDown(Keys.W))
            _modelZPosition -= 0.1f;
        if (kb.IsKeyDown(Keys.S))
            _modelZPosition += 0.1f;

        // Перемещение по X
        if (kb.IsKeyDown(Keys.A))
            _modelXPosition -= 0.1f;
        if (kb.IsKeyDown(Keys.D))
            _modelXPosition += 0.1f;

        // Перемещение по Y
        if (kb.IsKeyDown(Keys.Z))
            _modelYPosition -= 0.1f;
        if (kb.IsKeyDown(Keys.X))
            _modelYPosition += 0.1f;

        // Вращение по оси X
        if (kb.IsKeyDown(Keys.F))
            _modelXRotation -= 1f;
        if (kb.IsKeyDown(Keys.G))
            _modelXRotation += 1f;

        // Вращение по оси Y
        if (kb.IsKeyDown(Keys.C))
            _modelYRotation -= 1f;
        if (kb.IsKeyDown(Keys.V))
            _modelYRotation += 1f;
    }

    private void ControlCamera(KeyboardState kb)
    {
        if (kb.IsKeyDown(Keys.S))
            _camera.ProcessKeyboard(CameraMovement.BACKWARD, _deltaTime);
        if (kb.IsKeyDown(Keys.W))
            _camera.ProcessKeyboard(CameraMovement.FORWARD, _deltaTime);
        if (kb.IsKeyDown(Keys.A))
            _camera.ProcessKeyboard(CameraMovement.LEFT, _deltaTime);
        if (kb.IsKeyDown(Keys.D))
            _camera.ProcessKeyboard(CameraMovement.RIGHT, _deltaTime);
    }

    private void InitUniformVariables()
    {
        // обсидиан  
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "material1.ambient"), new Vector3(0.05375f, 0.05f, 0.06625f));
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "material1.diffuse"), new Vector3(0.18275f, 0.17f, 0.22525f));
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "material1.specular"), new Vector3(0.332741f, 0.328634f, 0.346435f));
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "material1.shininess"), 128f * 0.3f); // степень отражения материала

        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "material2.ambient"), 0.05f, 0f, 0f);
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "material2.diffuse"), 0.6f, 0f, 0f);
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "material2.specular"), 1f, 0.9f, 0.9f);
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "material2.shininess"), 200f);

        // красная резина
        // GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "material2.ambient"), 0.05f, 0.0f, 0.00f);
        // GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "material2.diffuse"), 0.5f, 0.4f, 0.4f);
        // GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "material2.specular"), 0.7f * 10f, 0.04f * 10f, 0.04f * 10f);
        // GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "material2.shininess"), 128f * 0.078125f);

        // отслеживаем позицию камеры
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "campos"), 
            _camera.Position[0], _camera.Position[1], _camera.Position[2]);

        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "dirLight.direction"), 0.3f, 0.6f, 0.2f);
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "dirLight.ambient"), 0.1f, 0.1f, 0.1f); 
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "dirLight.diffuse"), 0.8f, 0.8f, 0.8f);  
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "dirLight.specular"), 1f, 1f, 1f);

        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.numPLights"), 2);

        // 
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[0].position"), 
            _pointLightXPosition, _pointLightYPosition, _pointLightZPosition);
            
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[0].constant"), 1.0f);
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[0].linear"), 0.09f);     
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[0].quadratic"), 0.032f); 
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[0].ambient"), 0.5f * 10f, 0.5f * 10f, 0.5f * 10f); 
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[0].diffuse"), 3.0f, 3.0f, 3.0f);  
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[0].specular"), 1.0f, 1f, 1f); 

        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[1].position"), 0.0f, -5.0f, -5.0f);
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[1].constant"), 1.0f);
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[1].linear"), 0.09f);     
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[1].quadratic"), 0.032f);
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[1].ambient"), 1.4f, 1.4f, 1.4f); 
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[1].diffuse"), 1.2f, 1.2f, 1.2f);  
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[1].specular"), 1.0f, 1.0f, 1.0f); 

        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.numSLights"), 1);

        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.spotLights[0].position"), -2.0f, 50.0f, 5.0f);
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.spotLights[0].direction"), 0.0f, -1.0f, 0.0f);
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.spotLights[0].cutOff"), 0.92f);
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.spotLights[0].outerCutOff"), 0.98f);
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.spotLights[0].constant"), 1.0f);  
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.spotLights[0].linear"), 0.09f);
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.spotLights[0].quadratic"), 0.032f); 
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.spotLights[0].ambient"), 1.4f, 1.4f, 1.4f); 
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.spotLights[0].diffuse"), 1.2f, 1.2f, 1.2f);  
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.spotLights[0].specular"), 1.0f, 1.0f, 1.0f); 
    }

    protected override void OnUnload()
    {
        base.OnUnload();
        GL.DeleteVertexArray(_vao);
        GL.DeleteBuffer(_vboVert);
        GL.DeleteBuffer(_vboNorm);
        GL.DeleteBuffer(_vboUV);
        GL.DeleteBuffer(_ebo);
        GL.DeleteProgram(_shaderProgram);
    }

    protected override void OnResize(ResizeEventArgs e)
    {
        base.OnResize(e);
        GL.Viewport(0, 0, Size.X, Size.Y);
    }
}

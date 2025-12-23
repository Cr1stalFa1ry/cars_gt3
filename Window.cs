using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using Loader;
using System.Diagnostics;

namespace LabWindow;

class Lab6Window : GameWindow
{
    // Вспомогательные объекты
    private Grid? _grid = null;
    private Camera _camera;
    private ShaderLoader _loader;
    
    // Модели
    private Model? _model1;
    private Model? _model2;
    private Model? _model3;
    //private Model? _model4;
    //private Model? _model5;
    
    // пути к моделям
    private const string path_to_ferrari_296 = "models/ferrari_gltf/ferrari__296_gt3_20_lives_nd_verstappen_com.gltf";
    private const string path_to_mclaren_720s = "models/mclaren_720s_gltf/2019_mclaren_720s_gt3.gltf";
    private const string path_to_mercedes_clk = "models/mercedes-benz_clk_lm_ams2.glb";
    private const string path_to_toyota_gr_supra = "models/toyota_supra_gltf/toyota_gr_supra_gt_gt300.gltf";
    private const string path_to_ford_mustang = "models/ford_mustang_gltf/ford_gt3_10livis.gltf";

    // 
    private int _shaderProgram;

    // Матрицы
    private Matrix4 _projectionMat;
    private Matrix4 _modelMat;
    private Matrix4 _viewMat;
    private Matrix4 _projectionMatGrid;
    private Matrix4 _modelMatGrid;
    
    // 
    private int _locProjectionMat;
    private int _locModelMat;
    private int _locViewMat;

    //
    private float _deltaTime;
    private float _fov = 25.0f;

    // Параметры модели
    private float _modelXPosition = 0f;
    private float _modelYPosition = -9f;
    private float _modelZPosition = -5.0f;
    private float _modelXRotation = 90f;
    private float _modelYRotation = 0f;
    private float _modelZRotation = 0f;

   
    private Vector3 _position = new Vector3(0, -9.0f, -5.0f); 
    private float _carAngle = 0f; 
    private float _fixModelRotationX = 90.0f; 
    private float _fixModelRotationY = 0.0f;

    private float _gridYPosition = -9.0f;

    // Свет
    private float _pointLightXPosition = 0.0f;
    private float _pointLightYPosition = -6.0f;
    private float _pointLightZPosition = -5.0f;

    private float _task = 0f;

    public Lab6Window(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings)
        : base(gameWindowSettings, nativeWindowSettings)
    {
        _camera = new Camera(new Vector3(0f, 0f, 3f));
        _loader = new ShaderLoader();
    }

    protected override void OnLoad()
    {
        base.OnLoad();
        GL.ClearColor(0.1f, 0.1f, 0.1f, 0f);
        CursorState = CursorState.Grabbed;

        GL.Enable(EnableCap.Blend);
        GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

        _grid = new Grid(200, 3.0f);

        _shaderProgram = ShaderProgramProvider.CreateProgram(
            _loader.ReadShaderFile("vec.glsl"),
            _loader.ReadShaderFile("frag.frag")
        );

        // Инициализация моделей
        try 
        {
            var sw = Stopwatch.StartNew();
            _model1 = Model.CreateModel(path_to_ferrari_296);
            // _model2 = Model.CreateModel(path_to_toyota_gr_supra);
            // _model3 = Model.CreateModel(path_to_ford_mustang);
            //_model4 = Model.CreateModel(path_to_toyota_gr_supra);
            //_model5 = Model.CreateModel(path_to_ford_mustang);

            sw.Stop();
            Console.WriteLine($"Время загрузки всех моделей: {sw.Elapsed.TotalSeconds} с");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка загрузки модели: {ex.Message}");
        }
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
            0.1f, // повторить что это такое
            400f // это тоже
        );

        _modelMatGrid = Matrix4.Identity
                    * Matrix4.CreateScale(0.5f)
                    * Matrix4.CreateTranslation(0f, _gridYPosition, 0f);

        _viewMat = _camera.GetViewMatrix();

        if (_grid != null)
            _grid.Draw(_projectionMatGrid, _viewMat, _modelMatGrid);

        GL.UseProgram(_shaderProgram);

        _projectionMat = Matrix4.CreatePerspectiveFieldOfView(
                MathHelper.DegreesToRadians(_fov),
                (float)Size.X / Size.Y,
                0.1f, 400f
            );

        // _modelMat = Matrix4.Identity
        //             * Matrix4.CreateScale(0.8f)
        //             * Matrix4.CreateRotationZ(MathHelper.DegreesToRadians(_modelZRotation))
        //             * Matrix4.CreateRotationY(MathHelper.DegreesToRadians(_modelYRotation))
        //             * Matrix4.CreateRotationX(MathHelper.DegreesToRadians(_modelXRotation))
        //             * Matrix4.CreateTranslation(_position);

        Matrix4 matFix = Matrix4.CreateRotationX(MathHelper.DegreesToRadians(_fixModelRotationX))
               * Matrix4.CreateRotationY(MathHelper.DegreesToRadians(_fixModelRotationY));

        Matrix4 matSteering = Matrix4.CreateRotationY(_carAngle);

        Matrix4 matTranslation = Matrix4.CreateTranslation(_position);

        _modelMat = Matrix4.CreateScale(1f) * matFix * matSteering * matTranslation;

        _locProjectionMat = GL.GetUniformLocation(_shaderProgram, "uProjection");
        _locModelMat = GL.GetUniformLocation(_shaderProgram, "uModel");
        _locViewMat = GL.GetUniformLocation(_shaderProgram, "uView");
        
        GL.UniformMatrix4(_locProjectionMat, false, ref _projectionMat);
        GL.UniformMatrix4(_locModelMat, false, ref _modelMat);
        GL.UniformMatrix4(_locViewMat, false, ref _viewMat);

        // Инициализация uniform переменных для освещения
        InitLights();

        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "uTexture"), 0);
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "uNormalMap"), 1);
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "uORMMap"), 2);

        if (_model1 != null)
        {
            _model1.Draw();
        }

        // _modelMat = Matrix4.Identity 
        //             * Matrix4.CreateScale(1f)
        //             * Matrix4.CreateRotationX(MathHelper.DegreesToRadians(_modelXRotation))
        //             * Matrix4.CreateTranslation(0 + 5.0f, -9f, -5.0f);
        
        // GL.UniformMatrix4(GL.GetUniformLocation(_shaderProgram, "uModel"), false, ref _modelMat);

        // if (_model2 != null)
        // {
        //     _model2.Draw();
        // }

        // _modelMat = Matrix4.Identity 
        //             * Matrix4.CreateScale(1f)
        //             * Matrix4.CreateRotationX(MathHelper.DegreesToRadians(_modelXRotation))
        //             * Matrix4.CreateTranslation(0 + 2.5f, -9f, -5.0f);
        
        // GL.UniformMatrix4(GL.GetUniformLocation(_shaderProgram, "uModel"), false, ref _modelMat);

        // if (_model3 != null)
        // {
        //     _model3.Draw();
        // }

        // if (_model5 != null)
        // {
        //     _model5.Draw();
        // }


        SwapBuffers();
    }

    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);
        var kb = KeyboardState;
        var mouse = MouseState;

        if(IsFocused)
            _camera.ProcessMouseMovement(mouse.Delta.X, mouse.Delta.Y);     

        if (kb.IsKeyPressed(Keys.Escape)) Close();

        if (kb.IsKeyPressed(Keys.Tab)) _task++;

        // Изменение FOV
        if (kb.IsKeyDown(Keys.Minus) && _fov > 5) _fov -= 0.5f;
        if (kb.IsKeyDown(Keys.Equal) && _fov < 179) _fov += 0.5f;

        // Управление сеткой
        if (kb.IsKeyDown(Keys.O)) _gridYPosition += 0.1f;
        else if (kb.IsKeyDown(Keys.L)) _gridYPosition -= 0.1f;

        // Управление в зависимости от задачи
        if (_task % 3 == 0) ControlObject(kb);
        else if (_task % 3 == 1) ControlCamera(kb);
        else if (_task % 3 == 2) ControlPointLight(kb);
    }

    private void ControlPointLight(KeyboardState kb)
    {
        if (kb.IsKeyDown(Keys.W)) _pointLightZPosition -= 0.1f;
        if (kb.IsKeyDown(Keys.S)) _pointLightZPosition += 0.1f;
        if (kb.IsKeyDown(Keys.A)) _pointLightXPosition -= 0.1f;
        if (kb.IsKeyDown(Keys.D)) _pointLightXPosition += 0.1f;
        if (kb.IsKeyDown(Keys.Z)) _pointLightYPosition -= 0.1f;
        if (kb.IsKeyDown(Keys.X)) _pointLightYPosition += 0.1f;
    }

    private void ControlObject(KeyboardState kb)
    {
        float moveSpeed = 0.14f;
        float turnSpeed = 0.02f; // скорость поворота в радианах

        if (kb.IsKeyDown(Keys.LeftShift)) moveSpeed = 0.6f;

        // 1. Поворот (меняем угол _carAngle)
        // ВАЖНО: Просто меняем число, не думаем о матрицах здесь
        if ((kb.IsKeyDown(Keys.W) || kb.IsKeyDown(Keys.S)) && (kb.IsKeyDown(Keys.A) || kb.IsKeyDown(Keys.Left))) 
            _carAngle += turnSpeed;
            
        if ((kb.IsKeyDown(Keys.W) || kb.IsKeyDown(Keys.S)) && (kb.IsKeyDown(Keys.D) || kb.IsKeyDown(Keys.Right))) 
            _carAngle -= turnSpeed;

        // 2. Движение
        // Вычисляем вектор направления на основе угла
        // Стандартная формула для OpenTK (Z - это глубина)
        float dx = MathF.Sin(_carAngle);
        float dz = MathF.Cos(_carAngle);

        if (kb.IsKeyDown(Keys.W) || kb.IsKeyDown(Keys.Up))
        {
            _position.X += dx * moveSpeed;
            _position.Z += dz * moveSpeed;
        }

        if (kb.IsKeyDown(Keys.S) || kb.IsKeyDown(Keys.Down))
        {
            _position.X -= dx * moveSpeed;
            _position.Z -= dz * moveSpeed;
        }
    }

    private void ControlCamera(KeyboardState kb)
    {
        if (kb.IsKeyDown(Keys.S)) _camera.ProcessKeyboard(CameraMovement.BACKWARD, _deltaTime);
        if (kb.IsKeyDown(Keys.W)) _camera.ProcessKeyboard(CameraMovement.FORWARD, _deltaTime);
        if (kb.IsKeyDown(Keys.A)) _camera.ProcessKeyboard(CameraMovement.LEFT, _deltaTime);
        if (kb.IsKeyDown(Keys.D)) _camera.ProcessKeyboard(CameraMovement.RIGHT, _deltaTime);
    }

    private void InitLights()
    {        
        // просто материал
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "material1.ambient"), new Vector3(0.05375f, 0.05f, 0.06625f));
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "material1.diffuse"), new Vector3(0.18275f, 0.17f, 0.22525f));
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "material1.specular"), new Vector3(0.332741f, 0.328634f, 0.346435f));
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "material1.shininess"), 128f * 0.3f);

        // позиция камеры
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "campos"), 
            _camera.Position[0], _camera.Position[1], _camera.Position[2]);

        // Directional Light
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "dirLight.direction"), 0.3f, 0.6f, 0.2f);
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "dirLight.ambient"), 0.5f, 0.5f, 0.5f); 
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "dirLight.diffuse"), 0.8f, 0.8f, 0.8f);  
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "dirLight.specular"), 1f, 1f, 1f);

        // Point Lights 
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.numPLights"), 1);

        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[0].position"), 
            _pointLightXPosition, _pointLightYPosition, _pointLightZPosition);
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[0].constant"), 1.0f);
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[0].linear"), 0.045f);     
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[0].quadratic"), 0.016f); 
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[0].ambient"), 0.1f, 0.1f, 0.1f); 
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[0].diffuse"), 3.0f, 3.0f, 3.0f);  
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[0].specular"), 3f, 3f, 3f); 

        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[1].position"), 0.0f, -5.0f, -5.0f);
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[1].constant"), 1.0f);
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[1].linear"), 0.09f);     
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[1].quadratic"), 0.032f);
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[1].ambient"), 0.1f, 0.1f, 0.1f); 
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[1].diffuse"), 0.5f, 0.5f, 0.5f);  
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[1].specular"), 1.0f, 1.0f, 1.0f); 

        // Spot Light
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.numSLights"), 1);
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.spotLights[0].position"), 0.0f, 30.0f, -5.0f);
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.spotLights[0].direction"), 0.0f, -1.0f, 0.0f);
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.spotLights[0].cutOff"), 0.92f);
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.spotLights[0].outerCutOff"), 0.98f);
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.spotLights[0].constant"), 1.0f);  
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.spotLights[0].linear"), 0.045f);
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.spotLights[0].quadratic"), 0.016f); 
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.spotLights[0].ambient"), 0.2f, 0.2f, 0.2f); 
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.spotLights[0].diffuse"), 0.5f, 0.5f, 0.5f);  
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.spotLights[0].specular"), 1.0f, 1.0f, 1.0f); 
    }

    protected override void OnUnload()
    {
        base.OnUnload();
        
        // освобождаем управляемые ресурсы
        if (_model1 != null) _model1.Dispose();
        if (_model2 != null) _model2.Dispose();
        if (_model3 != null) _model3.Dispose();
        //if (_model4 != null) _model4.Dispose();
        //if (_model5 != null) _model5.Dispose();
        
        GL.DeleteProgram(_shaderProgram);
    }

    protected override void OnResize(ResizeEventArgs e)
    {
        base.OnResize(e);
        GL.Viewport(0, 0, Size.X, Size.Y);
    }
}
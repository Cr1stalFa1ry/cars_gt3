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
    // Камера, сетка и загрузчик шейдеров
    private Grid? _grid = null;
    private Camera _camera;
    private ShaderLoader _loader;
    
    // Модели
    //private Model? _model1;
    //private Model? _model2;
    private Model? _model3;
    private Model? _model4;
    private Model? _model5;
    
    // пути к файлам моделей .gltf
    private const string path_to_ferrari_296 = "models/ferrari_gltf/ferrari__296_gt3_20_lives_nd_verstappen_com.gltf";
    private const string path_to_mclaren_720s = "models/mclaren_720s_gltf/2019_mclaren_720s_gt3.gltf";
    private const string path_to_mercedes_clk = "models/mercedes_gtr_clk_gltf/mercedes-benz_clk_lm_ams2.gltf";
    private const string path_to_toyota_gr_supra = "models/toyota_supra_gltf/toyota_gr_supra_gt_gt300.gltf";
    private const string path_to_ford_mustang = "models/ford_mustang_gltf/ford_gt3_10livis.gltf";
    private const string path_to_corvette_c8 = "models/corvette_c8_gt3_gltf/corvette_c8r_gt3-tf_sport.gltf";

    // шейдерная программа
    private int _shaderProgram;

    // Матрицы
    private Matrix4 _projectionMat;
    private Matrix4 _viewMat;
    private Matrix4 _projectionMatGrid;
    private Matrix4 _modelMatGrid;
    
    // указатели на матрицы (их местонахождение в памяти)
    private int _locProjectionMat;
    private int _locModelMat;
    private int _locViewMat;

    // время между кадрами, угол обзора, параметр поворота
    private float _deltaTime;
    private float _fov = 25.0f;
    private float _steeringValue = 0f;

    // поле выбора для управления машинами, камерой и светом
    private int _controlMode = 0;

    // позиция сетки по y
    private float _gridYPosition = -9.0f;

    // Свет начальная позиция света на сцене
    private float _pointLightXPosition = 0.0f;
    private float _pointLightYPosition = -6.0f;
    private float _pointLightZPosition = -5.0f;

    public Lab6Window(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings)
        : base(gameWindowSettings, nativeWindowSettings)
    {
        _camera = new Camera(new Vector3(0f, -5f, 8f));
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
            //_model1 = Model.CreateModel(path_to_ferrari_296);
            // _model2 = Model.CreateModel(path_to_toyota_gr_supra);
            _model3 = Model.CreateModel(path_to_ford_mustang, -5.0f, -9.0f, -5.0f);
            // _model3 = Model.CreateModel(path_to_mercedes_clk, -5.0f, -9.0f, -5.0f);
            //_model3 = Model.CreateModel(path_to_mercedes_clk, -5.0f, -9.0f, -5.0f);
            //_model3 = Model.CreateModel(path_to_corvette_c8, -5.0f, -9.0f, -5.0f);
            _model4 = Model.CreateModel(path_to_toyota_gr_supra, 5.0f, -9.0f, -5.0f);
            _model5 = Model.CreateModel(path_to_ferrari_296, 0.0f, -9.0f, -5.0f);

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
            0.1f,
            400f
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
                0.1f, 
                400f
            );

        _locProjectionMat = GL.GetUniformLocation(_shaderProgram, "uProjection");
        _locModelMat = GL.GetUniformLocation(_shaderProgram, "uModel");
        _locViewMat = GL.GetUniformLocation(_shaderProgram, "uView");

        GL.UniformMatrix4(_locProjectionMat, false, ref _projectionMat);
        GL.UniformMatrix4(_locViewMat, false, ref _viewMat);

        InitLights();

        float engineVibration = 0.002f * MathF.Sin((float)args.Time * 25.0f);

        if (_model5 != null)
        {
            Matrix4 matFerrari = Matrix4.Identity
                * Matrix4.CreateScale(100f) // Масштаб
                * Matrix4.CreateRotationX(_model5.PitchAngle) //  наклон
                * Matrix4.CreateRotationZ(_model5.LeanAngle)  //  крен
                * Matrix4.CreateRotationY(_model5.CarAngle)   
                * Matrix4.CreateTranslation(_model5.Position.X, _model5.Position.Y + engineVibration, _model5.Position.Z);

            _model5.Draw(_locModelMat, matFerrari);
        }

        if (_model4 != null)
        {
            Matrix4 matSupra = Matrix4.Identity
                * Matrix4.CreateRotationX(_model4.PitchAngle)
                * Matrix4.CreateRotationZ(_model4.LeanAngle)
                * Matrix4.CreateRotationY(_model4.CarAngle)
                * Matrix4.CreateTranslation(_model4.Position.X, _model4.Position.Y + engineVibration, _model4.Position.Z);

            _model4.Draw(_locModelMat, matSupra);
        }

        if (_model3 != null)
        {
            Matrix4 matMustang = Matrix4.Identity
                * Matrix4.CreateScale(100f)
                * Matrix4.CreateRotationX(_model3.PitchAngle)
                * Matrix4.CreateRotationZ(_model3.LeanAngle)
                * Matrix4.CreateRotationY(_model3.CarAngle)
                * Matrix4.CreateTranslation(_model3.Position.X, _model3.Position.Y + engineVibration, _model3.Position.Z);

            _model3.Draw(_locModelMat, matMustang);
        }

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

        if (kb.IsKeyPressed(Keys.D1)) _controlMode = 0; // Ferrari
        if (kb.IsKeyPressed(Keys.D2)) _controlMode = 1; // Supra
        if (kb.IsKeyPressed(Keys.D3)) _controlMode = 2; // Supra
        if (kb.IsKeyPressed(Keys.D4)) _controlMode = 3; // Камера
        if (kb.IsKeyPressed(Keys.D5)) _controlMode = 4; // Свет

        // Изменение FOV
        if (kb.IsKeyDown(Keys.Minus) && _fov > 5) _fov -= 0.5f;
        if (kb.IsKeyDown(Keys.Equal) && _fov < 179) _fov += 0.5f;

        // Управление
        switch (_controlMode)
        {
            case 0:
                if (_model5 != null) 
                {
                    ControlObject(kb, _model5); //  Ferrari
                    UpdateCameraFirstPerson(_model5);
                }
                break;
            case 1:
                if (_model4 != null) 
                {
                    ControlObject(kb, _model4); //  Supra
                }
                break;
            case 2:
                if (_model3 != null)
                {
                    ControlObject(kb, _model3); //  Mustang
                }
                break;
            case 3:
                if (IsFocused) 
                    _camera.ProcessMouseMovement(mouse.Delta.X, mouse.Delta.Y);
                ControlCamera(kb);
                break;
            case 4:
                ControlPointLight(kb);
                break;
        }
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

    private void ControlObject(KeyboardState kb, Model model)
    {
        float maxSpeed = kb.IsKeyDown(Keys.LeftShift) ? 30.0f : 15.0f;
        float accelerationTime = 3.0f;
        float brakingTime = 1.0f;
        float coastingTime = 3.0f;
        
        float steeringResponseSpeed = 5.0f; 
        
        float accelRate = _deltaTime / accelerationTime;
        float brakeRate = _deltaTime / brakingTime;
        float coastRate = _deltaTime / coastingTime;
        
        float maxTurnSpeed = 2.5f * _deltaTime; 

        bool isGasPressed = kb.IsKeyDown(Keys.W) || kb.IsKeyDown(Keys.Up);
        bool isBrakePressed = kb.IsKeyDown(Keys.S) || kb.IsKeyDown(Keys.Down);

        if (isGasPressed) model.CurrentSpeed += accelRate;
        else if (isBrakePressed) model.CurrentSpeed -= brakeRate;
        else
        {
            if (model.CurrentSpeed > 0) 
            {
                model.CurrentSpeed -= coastRate;
                if (model.CurrentSpeed < 0) model.CurrentSpeed = 0;
            }
            else if (model.CurrentSpeed < 0)
            {
                model.CurrentSpeed += coastRate;
                if (model.CurrentSpeed > 0) model.CurrentSpeed = 0;
            }
        }
        model.CurrentSpeed = MathHelper.Clamp(model.CurrentSpeed, -0.5f, 2.0f);

        float targetSteer = 0f;
        
        // определение поворота машины
        if (kb.IsKeyDown(Keys.A) || kb.IsKeyDown(Keys.Left)) targetSteer = 1f;
        else if (kb.IsKeyDown(Keys.D) || kb.IsKeyDown(Keys.Right)) targetSteer = -1f;

        // Плавно меняем текущее положение руля к целевому
        _steeringValue = MathHelper.Lerp(_steeringValue, targetSteer, steeringResponseSpeed * _deltaTime);

        // Применяем поворот к машине только если она движется
        if (Math.Abs(model.CurrentSpeed) > 0.1f)
        {
            // при езде назад повороты будут интуитивны
            float directionFactor = Math.Sign(model.CurrentSpeed);
           
            model.CarAngle += _steeringValue * maxTurnSpeed * directionFactor;
        }

        float currentMoveStep = maxSpeed * model.CurrentSpeed * _deltaTime;
        model.Position.X += MathF.Sin(model.CarAngle) * currentMoveStep;
        model.Position.Z += MathF.Cos(model.CarAngle) * currentMoveStep;

        // Pitch - падение и поднятие носа машины при ускорении и торможнеии
        float targetPitch = 0f;
        if (isGasPressed && model.CurrentSpeed > 0) targetPitch = -0.03f;
        else if (isBrakePressed && model.CurrentSpeed > 0) targetPitch = 0.02f;
        model.PitchAngle = MathHelper.Lerp(model.PitchAngle, targetPitch, _deltaTime * 5f);

        // Roll - крен
        float leanFactor = 0.025f * Math.Abs(model.CurrentSpeed);
        float targetLean = -_steeringValue * leanFactor; 
        model.LeanAngle = MathHelper.Lerp(model.LeanAngle, targetLean, _deltaTime * 5f);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="kb"></param>
    private void ControlCamera(KeyboardState kb)
    {
        if (kb.IsKeyDown(Keys.S)) _camera.ProcessKeyboard(CameraMovement.BACKWARD, _deltaTime);
        if (kb.IsKeyDown(Keys.W)) _camera.ProcessKeyboard(CameraMovement.FORWARD, _deltaTime);
        if (kb.IsKeyDown(Keys.A)) _camera.ProcessKeyboard(CameraMovement.LEFT, _deltaTime);
        if (kb.IsKeyDown(Keys.D)) _camera.ProcessKeyboard(CameraMovement.RIGHT, _deltaTime);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="model"></param>
    private void UpdateCameraFirstPerson(Model model)
    {
        float distance = 0.4f;
        float height = 0.9f;
        float lookDownAngle = -2.0f;
        float followSpeed = 20.0f;
        
        float driverSeatOffset = 0.3f;
        
        float leftOffsetX = MathF.Cos(model.CarAngle) * driverSeatOffset; 
        float leftOffsetZ = -MathF.Sin(model.CarAngle) * driverSeatOffset; 
        
        float offsetX = MathF.Sin(model.CarAngle + MathF.PI) * distance;
        float offsetZ = MathF.Cos(model.CarAngle + MathF.PI) * distance;
        
        Vector3 targetPosition = new Vector3(
            model.Position.X + offsetX + leftOffsetX,
            model.Position.Y + height,
            model.Position.Z + offsetZ + leftOffsetZ
        );

        _camera.Position = targetPosition;
        
        float targetYaw = 90.0f - MathHelper.RadiansToDegrees(model.CarAngle);
        
        _camera.Yaw = MathHelper.Lerp(_camera.Yaw, targetYaw, followSpeed * _deltaTime);
        _camera.Pitch = MathHelper.Lerp(_camera.Pitch, lookDownAngle, followSpeed * _deltaTime);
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
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "dirLight.ambient"), 0.8f, 0.8f, 0.8f); 
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "dirLight.diffuse"), 0.8f, 0.8f, 0.8f);  
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "dirLight.specular"), 1f, 1f, 1f);

        // Point Lights 
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.numPLights"), 3);

        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[0].position"), 
            _pointLightXPosition, _pointLightYPosition, _pointLightZPosition);
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[0].constant"), 1.0f);
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[0].linear"), 0.045f);     
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[0].quadratic"), 0.016f); 
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[0].ambient"), 0.5f, 0.5f, 0.5f); 
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[0].diffuse"), 4.0f, 4.0f, 4.0f);  
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[0].specular"), 1.5f, 1.5f, 1.5f); 

        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[1].position"), 0.0f, -5.0f, 5.0f);
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[1].constant"), 1.0f);
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[1].linear"), 0.045f);     
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[1].quadratic"), 0.016f);
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[1].ambient"), 0.5f, 0.5f, 0.3f); 
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[1].diffuse"), 1.5f, 1.5f, 0.5f);  
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[1].specular"), 1.5f, 1.5f, 0.5f); 

        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[2].position"), 0.0f, -5.0f, -5.0f);
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[2].constant"), 1.0f);
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[2].linear"), 0.045f);     
        GL.Uniform1(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[2].quadratic"), 0.016f);
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[2].ambient"), 0.3f, 0.5f, 0.5f); 
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[2].diffuse"), 0.5f, 1.5f, 1.5f);  
        GL.Uniform3(GL.GetUniformLocation(_shaderProgram, "lights.pointLights[2].specular"), 0.5f, 1.5f, 1.5f); 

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
        //if (_model1 != null) _model1.Dispose();
        //if (_model2 != null) _model2.Dispose();
        if (_model3 != null) _model3.Dispose();
        if (_model4 != null) _model4.Dispose();
        if (_model5 != null) _model5.Dispose();
        
        GL.DeleteProgram(_shaderProgram);
    }

    protected override void OnResize(ResizeEventArgs e)
    {
        base.OnResize(e);
        GL.Viewport(0, 0, Size.X, Size.Y);
    }
}
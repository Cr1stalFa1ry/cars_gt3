using OpenTK.Mathematics;

public enum CameraMovement
{
    FORWARD,
    BACKWARD,
    LEFT,
    RIGHT
}


public class Camera
{
    public Vector3 Position;
    public Vector3 Front = -Vector3.UnitZ;
    public Vector3 Up = Vector3.UnitY;
    public Vector3 Right = Vector3.UnitX;
    public Vector3 WorldUp = Vector3.UnitY;

    public float Yaw;
    public float Pitch;

    public float MovementSpeed = 10.0f;
    public float MouseSensitivity = 0.05f;

    public Camera(Vector3 position, float yaw = -90f, float pitch = 0f)
    {
        Position = position;
        Yaw = yaw;
        Pitch = pitch;
        UpdateVectors();
    }

    public Matrix4 GetViewMatrix()
    {
        return Matrix4.LookAt(Position, Position + Front, Up);
    }

    public void ProcessKeyboard(CameraMovement input, float deltaTime)
    {
        var velocity = MovementSpeed * deltaTime;

        if (input == CameraMovement.FORWARD)
            Position += Front * velocity;
        if (input == CameraMovement.BACKWARD)
            Position -= Front * velocity;
        if (input == CameraMovement.LEFT)
            Position -= Right * velocity;
        if (input == CameraMovement.RIGHT)
            Position += Right * velocity;
    }

    public void ProcessMouseMovement(float offsetX, float offsetY)
    {
        offsetX *= MouseSensitivity;
        offsetY *= MouseSensitivity;

        Yaw += offsetX;
        Pitch -= offsetY;

        // ограничиваем обзор камеры вверх/вниз
        if (Pitch > 89f) Pitch = 89f;
        if (Pitch < -89f) Pitch = -89f;
        if (Position.Y < -8.8f) Position.Y = -8.8f;

        UpdateVectors();
    }

    private void UpdateVectors()
    {
        Vector3 front;
        front.X = MathF.Cos(MathHelper.DegreesToRadians(Yaw)) *
                  MathF.Cos(MathHelper.DegreesToRadians(Pitch));
        front.Y = MathF.Sin(MathHelper.DegreesToRadians(Pitch));
        front.Z = MathF.Sin(MathHelper.DegreesToRadians(Yaw)) *
                  MathF.Cos(MathHelper.DegreesToRadians(Pitch));

        Front = Vector3.Normalize(front);
        Right = Vector3.Normalize(Vector3.Cross(Front, WorldUp));
        Up = Vector3.Normalize(Vector3.Cross(Right, Front));
    }
}

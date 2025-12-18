using Assimp;

public class ModelLoader
{
    private AssimpContext _importer;

    public ModelLoader()
    {
        _importer = new AssimpContext();
    }

    public Scene LoadModel(string path)
    {
        var scene = _importer.ImportFile(
            path, 
            PostProcessSteps.Triangulate |              // Убеждаемся, что все геометрии представлены треугольниками
            PostProcessSteps.FlipUVs |                  // Переворачиваем UV-координаты для совместимости с OpenGL
            PostProcessSteps.GenerateSmoothNormals |    // Если модель не имеет нормалей, сгенерируем их
            PostProcessSteps.CalculateTangentSpace      // Для PBR-текстурирования (нормаль-маппинга)
        );

        if (scene == null || scene.MeshCount == 0)
        {
            throw new ApplicationException("Failed to load model or model contains no meshes.");
        }

        return scene;
    }

    // public void Dispose()
    // {
    //     _importer.Dispose();
    // }

    // ~ModelLoader()
    // {
    //     Dispose();
    // }
}
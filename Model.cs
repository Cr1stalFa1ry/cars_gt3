using Assimp;

public class Model
{
    public List<int> TextureIds = new List<int>(); // ID текстур OpenGL
    public List<string> TexturePaths = new List<string>(); // Пути к файлам

    public List<float> Vertices = new List<float>();
    public List<float> Normals = new List<float>();
    public List<float> Textures = new List<float>();
    public List<int> Indices = new List<int>();
    
    private ModelLoader _modelLoader = new ModelLoader();
    private Scene _scene;

    public Model(string path)
    {
        try
        {
            _scene = _modelLoader.LoadModel(path);
            //TexturePaths = LoadTexturePaths(_scene);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading model: {ex.Message}");
            throw;
        }

        int vertexOffset = 0;
                
        foreach (var mesh in _scene.Meshes)
        {
            var vertices = mesh.Vertices;
            var normals = mesh.Normals;
            var uvs = mesh.HasTextureCoords(0) ? mesh.TextureCoordinateChannels[0] : null;
            
            for (int i = 0; i < vertices.Count; i++)
            {
                // Позиция
                Vertices.Add(vertices[i].X);
                Vertices.Add(vertices[i].Y);
                Vertices.Add(vertices[i].Z);
                
                // Нормаль
                Normals.Add(normals[i].X);
                Normals.Add(normals[i].Y);
                Normals.Add(normals[i].Z);

                // UV-координаты
                if (uvs != null)
                {
                    Textures.Add(uvs[i].X);
                    Textures.Add(uvs[i].Y);
                }
            }

            for (int i = 0; i < mesh.FaceCount; i++)
            {
                var face = mesh.Faces[i];
                if (face.IndexCount != 3)
                {
                    Console.WriteLine($"Warning: Face has {face.IndexCount} indices, expected 3.");
                    continue;
                }

                foreach (var index in face.Indices)
                {
                    Indices.Add(index + vertexOffset);
                }
            }
            vertexOffset += vertices.Count;
        }
    }

    public List<string> LoadTexturePaths(Scene scene)
    {
        var texturePaths = new List<string>();
        
        foreach (var material in scene.Materials)
        {
            // 1. Попробуем найти текстуру Base Color (Основной цвет)
            // material.GetMaterialTexture(TextureType.BaseColor, 0, out TextureSlot baseColorTexture);
            // if (baseColorTexture.FilePath != null)
            // {
            //     texturePaths.Add(baseColorTexture.FilePath);
            // }
            
            material.GetMaterialTexture(TextureType.Normals, 0, out TextureSlot normalMap);
            if (normalMap.FilePath != null)
            {
                texturePaths.Add(normalMap.FilePath);
            }
        }
        
        return texturePaths.Distinct().ToList();
    }
}
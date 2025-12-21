using Assimp;
using OpenTK.Graphics.OpenGL4;
using System.IO;
using System.Collections.Generic;
using System;
using System.Linq;

public class Model : IDisposable
{
    private List<Mesh> _meshes = new List<Mesh>();
    // Кэш текстур: "имя_файла.png" -> ID текстуры OpenGL
    private Dictionary<string, int> _loadedTextures = new Dictionary<string, int>(); 
    private ModelLoader _modelLoader = new ModelLoader();
    private string _directory; // Папка, где лежит модель

    public Model(string path)
    {
        // Сохраняем папку, где лежит файл модели, чтобы искать текстуры рядом
        _directory = Path.GetDirectoryName(path);

        var scene = _modelLoader.LoadModel(path);

        // Обрабатываем каждый меш
        foreach (var mesh in scene.Meshes)
        {
            var vertices = new List<float>();
            var normals = new List<float>();
            var uvs = new List<float>();
            var indices = new List<int>();

            // --- 1. Вершины, Нормали, UV ---
            for (int i = 0; i < mesh.VertexCount; i++)
            {
                vertices.Add(mesh.Vertices[i].X);
                vertices.Add(mesh.Vertices[i].Y);
                vertices.Add(mesh.Vertices[i].Z);

                if (mesh.HasNormals)
                {
                    normals.Add(mesh.Normals[i].X);
                    normals.Add(mesh.Normals[i].Y);
                    normals.Add(mesh.Normals[i].Z);
                }
                else 
                {
                    normals.Add(0); normals.Add(1); normals.Add(0);
                }

                // Проверяем наличие текстурных координат (канал 0)
                if (mesh.HasTextureCoords(0))
                {
                    uvs.Add(mesh.TextureCoordinateChannels[0][i].X);
                    uvs.Add(mesh.TextureCoordinateChannels[0][i].Y);
                }
                else
                {
                    uvs.Add(0); uvs.Add(0);
                }
            }

            // --- 2. Индексы ---
            foreach (var face in mesh.Faces)
            {
                if (face.IndexCount == 3)
                {
                    indices.Add(face.Indices[0]);
                    indices.Add(face.Indices[1]);
                    indices.Add(face.Indices[2]);
                }
            }

            // --- 3. Загрузка материалов (Текстур) ---
            int textureId = 0; // 0 = нет текстуры

            if (mesh.MaterialIndex >= 0)
            {
                var material = scene.Materials[mesh.MaterialIndex];
                
                // Проверяем, есть ли у материала Diffuse текстура
                if (material.HasTextureDiffuse)
                {
                    // Получаем имя файла (например "car_body.png")
                    string relativePath = material.TextureDiffuse.FilePath;
                    
                    string fileName = Path.GetFileName(relativePath);

                    // Пытаемся загрузить
                    textureId = LoadMaterialTexture(fileName);
                }
            }

            // Создаем меш
            _meshes.Add(new Mesh(
                vertices.ToArray(), 
                normals.ToArray(), 
                uvs.ToArray(), 
                indices.ToArray(), 
                textureId
            ));
        }
    }

    private int LoadMaterialTexture(string fileName)
    {
        // Если мы уже грузили эту текстуру для другой части машины, возвращаем готовый ID
        if (_loadedTextures.ContainsKey(fileName))
        {
            return _loadedTextures[fileName];
        }

        string fullPath = Path.Combine(_directory, fileName);

        if (File.Exists(fullPath))
        {
            Console.WriteLine($"Загрузка текстуры: {fullPath}");
            try 
            {
                // Используем твой TextureLoader для загрузки с диска
                int id = TextureLoader.LoadTexture(fullPath);
                _loadedTextures.Add(fileName, id);
                return id;
            }
            catch (Exception e)
            {
                Console.WriteLine($"Ошибка загрузки текстуры {fileName}: {e.Message}");
                return 0;
            }
        }
        else
        {
            Console.WriteLine($"!!! Текстура не найдена: {fullPath}");
            return 0;
        }
    }

    public void Draw()
    {
        foreach (var mesh in _meshes)
        {
            mesh.Draw();
        }
    }

    public void Dispose()
    {
        foreach (var mesh in _meshes) 
            mesh.Dispose();
    }
}
using Assimp;
using OpenTK.Graphics.OpenGL4;
using System.IO;
using System.Collections.Generic;
using System;
using System.Linq;

public class Model : IDisposable
{
    private List<Mesh> _meshes = new List<Mesh>();
    private Dictionary<string, int> _loadedTextures = new Dictionary<string, int>(); 
    private ModelLoader _modelLoader = new ModelLoader();
    private string? _directory;

    public Model(string path)
    {
        _directory = Path.GetDirectoryName(path);
    }

    public static Model CreateModel(string path)
    {
        var model = new Model(path);
        model.LoadData(path);
        return model;
    }

    private void LoadData(string path)
    {
        var scene = _modelLoader.LoadModel(path);

        foreach (var mesh in scene.Meshes)
        {
            var vertices = new List<float>();
            var normals = new List<float>();
            var uvs = new List<float>();
            var indices = new List<int>();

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

            foreach (var face in mesh.Faces)
            {
                if (face.IndexCount == 3)
                {
                    indices.Add(face.Indices[0]);
                    indices.Add(face.Indices[1]);
                    indices.Add(face.Indices[2]);
                }
            }

            int textureId = 0; // 0 = нет текстуры
            int normalId = 0; // 0 = нет текстуры
            int ormId = 0; // 0 = нет текстуры

            if (mesh.MaterialIndex >= 0)
            {
                var material = scene.Materials[mesh.MaterialIndex];

                if (material.HasTextureDiffuse)
                    textureId = LoadMaterialTexture(material.TextureDiffuse.FilePath);

                if (material.HasTextureNormal)
                    normalId = LoadMaterialTexture(material.TextureNormal.FilePath);
                
                if (material.HasTextureAmbient)
                    ormId = LoadMaterialTexture(material.TextureAmbient.FilePath);
                else if (material.GetMaterialTexture(TextureType.Unknown, 0, out var texSlot))
                    ormId = LoadMaterialTexture(texSlot.FilePath);
            }

            _meshes.Add(new Mesh(
                vertices.ToArray(), 
                normals.ToArray(), 
                uvs.ToArray(), 
                indices.ToArray(), 
                textureId,
                normalId,
                ormId
            ));
        }
    } 

    private int LoadMaterialTexture(string fileName)
    {
        if (_loadedTextures.ContainsKey(fileName))
        {
            return _loadedTextures[fileName];
        }

        string fullPath = Path.Combine(_directory!, fileName);

        if (File.Exists(fullPath))
        {
            //Console.WriteLine($"Загрузка текстуры: {fullPath}");
            try 
            {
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
            Console.WriteLine($"Текстура не найдена {fileName}: {fullPath}");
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
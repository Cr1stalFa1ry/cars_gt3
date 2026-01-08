using Assimp;
using OpenTK.Graphics.OpenGL4;
using System.IO;
using System.Collections.Generic;
using System;
using System.Linq;
using OpenTK.Mathematics;

public class Model : IDisposable
{
    private List<Mesh> _meshes = new List<Mesh>();
    private Dictionary<string, int> _loadedTextures = new Dictionary<string, int>(); 
    private ModelLoader _modelLoader = new ModelLoader();
    private string? _directory;
    private Scene? _scene;
    public Vector3 Position;
    public float CurrentSpeed { get; set; } = 0f;
    public float CarAngle { get; set; } = 0f;    // Угол поворота (Y)
    public float PitchAngle { get; set; } = 0f;  // Наклон вперед-назад
    public float LeanAngle { get; set; } = 0f;   // Крен вбок

    public Model(string path, float x, float y, float z)
    {
        Position = new Vector3(x, y, z);
        _directory = Path.GetDirectoryName(path);
    }

    public Model(string path, Vector3 position)
    {
        Position = position;
        _directory = Path.GetDirectoryName(path);
    }

    public static Model CreateModel(string path, float x, float y, float z)
    {
        var model = new Model(path, x, y, z);
        model.LoadData(path);
        return model;
    }

    public static Model CreateModel(string path, Vector3 position)
    {
        var model = new Model(path, position);
        model.LoadData(path);
        return model;
    }


    private void LoadData(string path)
    {
        _scene = _modelLoader.LoadModel(path);

        foreach (var mesh in _scene.Meshes)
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
                var material = _scene.Materials[mesh.MaterialIndex];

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

    public void Draw(int modelMatrixLocation, Matrix4 worldMatrix)
    {
        if (_scene == null) return;
        DrawNode(_scene.RootNode, worldMatrix, modelMatrixLocation);
    }

    private void DrawNode(Assimp.Node node, Matrix4 parentTransform, int loc)
    {
        Matrix4 nodeLocalTransform = ConvertMatrix(node.Transform);
        Matrix4 nodeWorldMatrix = nodeLocalTransform * parentTransform;

        foreach (var meshIdx in node.MeshIndices)
        {
            var mesh = _meshes[meshIdx];
            mesh.Draw(loc, nodeWorldMatrix);
        }

        foreach (var child in node.Children)
        {
            DrawNode(child, nodeWorldMatrix, loc);
        }
    }

    private Matrix4 ConvertMatrix(Assimp.Matrix4x4 m)
    {
        return new Matrix4(
            m.A1, m.A2, m.A3, m.A4,
            m.B1, m.B2, m.B3, m.B4,
            m.C1, m.C2, m.C3, m.C4,
            m.D1, m.D2, m.D3, m.D4).Transposed();
    }

    public void Dispose()
    {
        foreach (var mesh in _meshes) 
            mesh.Dispose();
    }
}
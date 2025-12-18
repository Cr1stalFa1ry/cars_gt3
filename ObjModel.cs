using ObjLoader.Loader.Data.Elements;
using ObjLoader.Loader.Loaders;

public class ObjModel
{
    public float[] Vertices;
    public float[] Normals;
    public float[] TexCoords;
    public uint[] Indices;

    public ObjModel(string path)
    {
        var factory = new ObjLoaderFactory();
        var loader = factory.Create();

        try
        {
            using var file = File.OpenRead("models" + path);
            var result = loader.Load(file);

            var vertices = new List<float>();
            var normals = new List<float>();
            var texCoords = new List<float>();
            var indices = new List<uint>();

            foreach (var group in result.Groups)
            {
                foreach (var face in group.Faces)
                {
                    for (int i = 0; i < face.Count; i++)
                    {
                        var vertex = face[i];

                        var v = result.Vertices[vertex.VertexIndex - 1];
                        vertices.Add(v.X);
                        vertices.Add(v.Y);
                        vertices.Add(v.Z);

                        if (vertex.TextureIndex > 0)
                        {
                            var uv = result.Textures[vertex.TextureIndex - 1];
                            texCoords.Add(uv.X);
                            texCoords.Add(uv.Y);
                        }

                        if (vertex.NormalIndex > 0)
                        {
                            var n = result.Normals[vertex.NormalIndex - 1];
                            normals.Add(n.X);
                            normals.Add(n.Y);
                            normals.Add(n.Z);
                        }

                        indices.Add((uint)indices.Count);
                    }
                }
            }

            Vertices = vertices.ToArray();
            Normals = normals.ToArray();
            TexCoords = texCoords.ToArray();
            Indices = indices.ToArray();
        }
        catch (Exception ex)
        {
            throw new ApplicationException($"Не удалось открыть файл: {ex.Message}", ex);
        }
    }
}

using System.Text;

namespace Loader;

public class ShaderLoader
{
    private string shaderDirectory;

    public ShaderLoader(string basePath = "shaders") => shaderDirectory = basePath;

    public string ReadShaderFile(string filename)
    {
        try
        {
            string fullPath = Path.Combine(shaderDirectory, filename);

            if (!File.Exists(fullPath))
            {
                throw new FileNotFoundException($"Shader file not found: {fullPath}");
            }

            return File.ReadAllText(fullPath, Encoding.UTF8);
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to read file: {ex.Message}");
        }
    }
}
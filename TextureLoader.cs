using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using OpenTK.Graphics.OpenGL4;
using System.IO;

public class TextureLoader
{
    // для обычных файлов
    public static int LoadTexture(string path)
    {
        if (!File.Exists(path)) throw new FileNotFoundException(path);
        using (var image = Image.Load<Rgba32>(path))
        {
            return Upload(image);
        }
    }

    // для byte array
    public static int LoadTextureFromMemory(byte[] data)
    {
        using (var image = Image.Load<Rgba32>(data))
        {
            return Upload(image);
        }
    }

    private static int Upload(Image<Rgba32> image)
    {
        int id = GL.GenTexture();
        GL.BindTexture(TextureTarget.Texture2D, id);

        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.Repeat);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.LinearMipmapLinear);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);

        var pixels = new byte[image.Width * image.Height * 4];
        image.CopyPixelDataTo(pixels);

        GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba,
            image.Width, image.Height, 0, PixelFormat.Rgba, PixelType.UnsignedByte, pixels);

        GL.GenerateMipmap(GenerateMipmapTarget.Texture2D);
        
        return id;
    }
}
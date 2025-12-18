using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using OpenTK.Graphics.OpenGL4;

public class TextureLoader
{
    public static int LoadTexture(string path)
    {
        using (Image<Rgba32> image = (Image<Rgba32>)Image.Load(path))
        {
            int textureId = GL.GenTexture();
            GL.BindTexture(TextureTarget.Texture2D, textureId);

            var pixels = new byte[image.Width * image.Height * 4];
            image.CopyPixelDataTo(pixels);

            // Загружаем данные в OpenGL
            GL.TexImage2D(
                TextureTarget.Texture2D,        // Цель
                0,                              // Уровень детализации
                PixelInternalFormat.Rgba,       // Внутренний формат хранения
                image.Width,                    // Ширина
                image.Height,                   // Высота
                0,
                PixelFormat.Rgba,               // Формат входных данных (из ImageSharp)
                PixelType.UnsignedByte,         // Тип данных
                pixels                          // Пиксельные данные
            );
            
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.Repeat);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.LinearMipmapLinear);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);

            GL.GenerateMipmap(GenerateMipmapTarget.Texture2D);

            return textureId;
        }
    }
}

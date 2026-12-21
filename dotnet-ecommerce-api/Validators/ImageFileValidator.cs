using ImageMagick;

namespace dotnet_ecommerce_api.Validators;

public static class ImageFileValidator
{
    public const long MaxFileSizeBytes = 5 * 1024 * 1024;

    private const int MaxImageDimension = 10_000;
    private const long MaxPixelCount = 40_000_000;

    private static readonly Dictionary<string, (string MimeType, string[] Extensions)>
        AllowedFormats = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Jpeg"] = ("image/jpeg", [".jpg", ".jpeg"]),
            ["Jpg"] = ("image/jpeg", [".jpg", ".jpeg"]),
            ["Png"] = ("image/png", [".png"]),
            ["WebP"] = ("image/webp", [".webp"]),
            ["Gif"] = ("image/gif", [".gif"])
        };

    public static bool IsValid(IFormFile? file)
    {
        if (file is null || file.Length <= 0 || file.Length > MaxFileSizeBytes)
            return false;
        
        try
        {
            using var inputStream = file.OpenReadStream();
            using var memoryStream = new MemoryStream();

            inputStream.CopyTo(memoryStream);

            var imageData = memoryStream.ToArray();

            using var infoStream = new MemoryStream(imageData);
            var info = new MagickImageInfo(infoStream);

            var formatName = info.Format.ToString();

            if (!AllowedFormats.TryGetValue(formatName, out var format))
                return false;

            if (!string.Equals(format.MimeType, file.ContentType, StringComparison.OrdinalIgnoreCase))
                return false;

            var extension = Path.GetExtension(file.FileName);

            if (!format.Extensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
                return false;
            
            if (!HasValidDimensions(info.Width, info.Height))
                return false;

            using var imageStream = new MemoryStream(imageData);
            using var images = new MagickImageCollection();

            images.Read(imageStream);

            if (images.Count == 0)
                return false;

            foreach (var image in images)
            {
                if (!HasValidDimensions(image.Width, image.Height))
                    return false;
            }

            return true;
        }
        catch (MagickException)
        {
            return false;
        }
        catch (IOException)
        {
            return false;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    private static bool HasValidDimensions(uint width, uint height)
    {
        return width > 0 && height > 0 && width <= MaxImageDimension && height <= MaxImageDimension && (long)width * height <= MaxPixelCount;
    }
}
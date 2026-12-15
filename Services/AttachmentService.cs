namespace GymManagement.Services;

public class AttachmentService : IAttachmentService
{
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<AttachmentService> _logger;
    private const int MaxSize = 5 * 1024 * 1024;

    public AttachmentService(IWebHostEnvironment environment, ILogger<AttachmentService> logger)
    {
        _environment = environment;
        _logger = logger;
    }

    private string GetFolderPath(string folder)
    {
        return Path.Combine(_environment.ContentRootPath, folder);
    }

    private static bool SafeName(string? name)
    {
        return !string.IsNullOrWhiteSpace(name) && name == Path.GetFileName(name)
            && !name.Contains('\\') && Guid.TryParseExact(Path.GetFileNameWithoutExtension(name), "N", out _)
            && Path.GetExtension(name) is ".jpg" or ".jpeg" or ".png";
    }

    private string? Reject()
    {
        _logger.LogWarning("Invalid photo format, size or destination.");
        return null;
    }

    public async Task<string?> UploadAsync(Stream stream, string originalName, string folder, CancellationToken ct)
    {
        var extension = Path.GetExtension(originalName)?.ToLowerInvariant();
        if (folder != "members" || stream == null || !stream.CanRead || !stream.CanSeek
            || extension is not (".jpg" or ".jpeg" or ".png")) return Reject();

        var name = Guid.NewGuid().ToString("N") + extension;
        try
        {
            if (stream.Length < 8 || stream.Length > MaxSize) return Reject();
            var header = new byte[8];
            stream.Position = 0;
            await stream.ReadExactlyAsync(header, ct);
            bool png = header.SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
            bool jpeg = header[0] == 255 && header[1] == 216 && header[2] == 255;
            if (extension == ".png" ? !png : !jpeg) return Reject();

            stream.Position = 0;
            var root = GetFolderPath(folder);
            Directory.CreateDirectory(root);
            await using var output = new FileStream(Path.Combine(root, name), FileMode.CreateNew,
                FileAccess.Write, FileShare.None, 81920, useAsync: true);
            await stream.CopyToAsync(output, ct);
            return name;
        }
        catch (Exception error)
        {
            _logger.LogError(error, "Could not save photo.");
            Delete(name, folder);
            return null;
        }
    }

    public bool Delete(string? name, string folder)
    {
        if (folder != "members" || !SafeName(name)) return false;
        try
        {
            var path = Path.Combine(GetFolderPath(folder), Path.GetFileName(name!));
            if (!File.Exists(path)) return false;
            File.Delete(path);
            return true;
        }
        catch (Exception error)
        {
            _logger.LogError(error, "Could not delete photo.");
            return false;
        }
    }

    public (Stream Stream, string ContentType)? GetFile(string name, string folder)
    {
        if (folder != "members" || !SafeName(name)) return null;
        try
        {
            var path = Path.Combine(GetFolderPath(folder), Path.GetFileName(name));
            if (!File.Exists(path)) return null;
            var type = Path.GetExtension(name) == ".png" ? "image/png" : "image/jpeg";
            return (File.OpenRead(path), type);
        }
        catch (Exception error)
        {
            _logger.LogError(error, "Could not open photo.");
            return null;
        }
    }
}

namespace GymManagement.Services;

public interface IAttachmentService
{
    Task<string?> UploadAsync(Stream stream, string originalName, string folder, CancellationToken ct);
    bool Delete(string? name, string folder);
    (Stream Stream, string ContentType)? GetFile(string name, string folder);
}

namespace SocialScale.Application.Abstractions;

public interface IObjectStorage
{
    Task EnsureBucketAsync(CancellationToken cancellationToken = default);
    Task<string> UploadAsync(Stream content, string objectKey, string contentType, CancellationToken cancellationToken = default);
    string GetPublicUrl(string objectKey);
}

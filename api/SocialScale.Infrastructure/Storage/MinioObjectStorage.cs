using Microsoft.Extensions.Options;
using Minio;
using Minio.DataModel.Args;
using SocialScale.Application.Abstractions;
using SocialScale.Infrastructure.Options;

namespace SocialScale.Infrastructure.Storage;

public class MinioObjectStorage : IObjectStorage
{
    private readonly IMinioClient _client;
    private readonly MinioOptions _options;
    private bool _bucketReady;

    public MinioObjectStorage(IMinioClient client, IOptions<MinioOptions> options)
    {
        _client = client;
        _options = options.Value;
    }

    public async Task EnsureBucketAsync(CancellationToken cancellationToken = default)
    {
        if (_bucketReady)
        {
            return;
        }

        var exists = await _client.BucketExistsAsync(
            new BucketExistsArgs().WithBucket(_options.Bucket),
            cancellationToken);

        if (!exists)
        {
            await _client.MakeBucketAsync(
                new MakeBucketArgs().WithBucket(_options.Bucket),
                cancellationToken);

            var policy =
                "{\"Version\":\"2012-10-17\",\"Statement\":[{\"Effect\":\"Allow\",\"Principal\":{\"AWS\":[\"*\"]},\"Action\":[\"s3:GetObject\"],\"Resource\":[\"arn:aws:s3:::"
                + _options.Bucket
                + "/*\"]}]}";

            await _client.SetPolicyAsync(
                new SetPolicyArgs().WithBucket(_options.Bucket).WithPolicy(policy),
                cancellationToken);
        }

        _bucketReady = true;
    }

    public async Task<string> UploadAsync(Stream content, string objectKey, string contentType, CancellationToken cancellationToken = default)
    {
        await EnsureBucketAsync(cancellationToken);

        var putArgs = new PutObjectArgs()
            .WithBucket(_options.Bucket)
            .WithObject(objectKey)
            .WithStreamData(content)
            .WithObjectSize(content.Length)
            .WithContentType(contentType);

        await _client.PutObjectAsync(putArgs, cancellationToken);
        return GetPublicUrl(objectKey);
    }

    public string GetPublicUrl(string objectKey)
    {
        var baseUrl = _options.PublicBaseUrl.TrimEnd('/');
        return $"{baseUrl}/{_options.Bucket}/{objectKey}";
    }
}

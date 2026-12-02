namespace SocialScale.Infrastructure.Options;

public class MinioOptions
{
    public const string SectionName = "Minio";

    public string Endpoint { get; set; } = "localhost:9000";
    public string AccessKey { get; set; } = "minioadmin";
    public string SecretKey { get; set; } = "minioadmin";
    public string Bucket { get; set; } = "socialscale";
    public bool UseSsl { get; set; }
    public string PublicBaseUrl { get; set; } = "http://localhost:9000";
}

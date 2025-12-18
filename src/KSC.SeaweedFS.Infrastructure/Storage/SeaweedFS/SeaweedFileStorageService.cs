using System.Net.Http.Headers;
using System.Text.Json;
using KSC.SeaweedFS.Core.Interfaces;
using KSC.SeaweedFS.Core.Models;
using Microsoft.Extensions.Options;

namespace KSC.SeaweedFS.Infrastructure.Storage.SeaweedFS;

public sealed class SeaweedFileStorageService : IFileStorageService
{
    private readonly HttpClient _httpClient;
    private readonly SeaweedFsOptions _options;

    public SeaweedFileStorageService(HttpClient httpClient, IOptions<SeaweedFsOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<FileUploadResult> UploadAsync(
        Stream fileStream,
        string fileName,
        string contentType,
        CancellationToken cancellationToken)
    {
        var assignResponse = await _httpClient.GetAsync($"{_options.MasterUrl}/dir/assign", cancellationToken);
        assignResponse.EnsureSuccessStatusCode();

        var assignJson = await assignResponse.Content.ReadAsStringAsync(cancellationToken);
        var assign = JsonSerializer.Deserialize<AssignResponse>(assignJson)!;

        var uploadUrl = $"http://{assign.PublicUrl}/{assign.Fid}";

        using var content = new MultipartFormDataContent();
        var streamContent = new StreamContent(fileStream);
        streamContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        content.Add(streamContent, "file", fileName);

        var uploadResponse = await _httpClient.PostAsync(uploadUrl, content, cancellationToken);
        uploadResponse.EnsureSuccessStatusCode();

        return new FileUploadResult(assign.Fid, uploadUrl);
    }

    private sealed class AssignResponse
    {
        public string Fid { get; set; } = default!;
        public string PublicUrl { get; set; } = default!;
    }
}
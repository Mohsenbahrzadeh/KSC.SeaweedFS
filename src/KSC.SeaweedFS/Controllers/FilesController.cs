
using KSC.SeaweedFS.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace KSC.ChatBot.WebApi.Controllers;

[ApiController]
[Route("api/files")]
public class FilesController : ControllerBase
{
    private readonly IFileStorageService _storage;

    public FilesController(IFileStorageService storage)
    {
        _storage = storage;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file, CancellationToken ct)
    {
        if (file == null || file.Length == 0)
            return BadRequest();

        await using var stream = file.OpenReadStream();
        var result = await _storage.UploadAsync(stream, file.FileName, file.ContentType, ct);
        return Ok(result);
    }
}
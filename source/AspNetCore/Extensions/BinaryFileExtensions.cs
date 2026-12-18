using DotNetCore.Objects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace DotNetCore.AspNetCore;

public static class BinaryFileExtensions
{
    private static readonly FileExtensionContentTypeProvider ContentTypeProvider = new();

    public static async Task<IActionResult> FileResult(this Task<BinaryFile> binaryFile)
    {
        if (binaryFile is null) return new NotFoundResult();

        var file = await binaryFile.ConfigureAwait(false);

        if (file is null) return new NotFoundResult();

        return ContentTypeProvider.TryGetContentType(file.ContentType, out var contentType) ? new FileContentResult(file.Bytes, contentType) { FileDownloadName = file.Name } : new NotFoundResult();
    }
}

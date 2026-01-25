using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace FlashLearnerApi.Features.Materials
{
    public static class UploadMaterialEndpoint
    {
        // Accepts multipart/form-data with fields: title, content and optional file (name = "file")
        public static async Task<IResult> HandleUpload(HttpRequest request, IMaterialStore store)
        {
            if (!request.HasFormContentType)
                return Results.BadRequest("Expected multipart/form-data");

            var form = await request.ReadFormAsync();

            var title = form["title"].ToString();
            var content = form["content"].ToString();

            if (string.IsNullOrWhiteSpace(title))
                return Results.BadRequest("Field 'title' is required.");

            var file = form.Files.GetFile("file");
            string? savedFileName = null;

            if (file != null && file.Length > 0)
            {
                // In-memory example: we only store the original filename.
                // Replace this block to persist files to disk/cloud if needed.
                savedFileName = Path.GetFileName(file.FileName);
            }

            var created = await store.AddAsync(title, content ?? string.Empty, savedFileName);
            return Results.Created($"/materials/{created.Id}", created);
        }
    }
}

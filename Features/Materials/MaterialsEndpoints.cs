using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FlashLearnerApi.Features.Materials
{
    public static class MaterialsEndpoints
    {
        public static void MapMaterials(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/materials").WithTags("Materials");

            group.MapGet("/", GetMaterialsEndpoint.HandleGetAll)
                 .WithName("GetMaterials");

            group.MapGet("/{id:int}", GetMaterialsEndpoint.HandleGetById)
                 .WithName("GetMaterialById");

            group.MapPost("/", UploadMaterialEndpoint.HandleUpload)
                 .Accepts<IFormFile>("multipart/form-data")
                 .WithName("UploadMaterial");

            group.MapDelete("/{id:int}", DeleteMaterial)
                 .WithName("DeleteMaterial");
        }

        private static async Task<IResult> DeleteMaterial(int id, IMaterialStore store)
        {
            var removed = await store.DeleteAsync(id);
            return removed ? Results.NoContent() : Results.NotFound();
        }
    }

    // Domain / DTOs and store registration types
    public record MaterialDto(int Id, string Title, string Content, string? FileName, DateTime CreatedAt);

    internal record Material(int Id, string Title, string Content, string? FileName, DateTime CreatedAt);

    public interface IMaterialStore
    {
        Task<IEnumerable<MaterialDto>> GetAllAsync();
        Task<MaterialDto?> GetByIdAsync(int id);
        Task<MaterialDto> AddAsync(string title, string content, string? fileName);
        Task<bool> DeleteAsync(int id);
    }
}
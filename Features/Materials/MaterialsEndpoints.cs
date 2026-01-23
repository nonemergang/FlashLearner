using System;

namespace FlashLearnerApi.Features.Materials;

public static class MaterialsEndpoints
{
    public static void MapMaterials(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/materials").WithTags("Materials");

        group.MapPost("/", CreateMaterial);
        group.MapGet("/{materialId:int}", GetMaterialById);
        // ...
    }

    private static async Task<IResult> CreateMaterial(HttpContext ctx, AppDbContext db)
    {
        // логика
        return Results.Ok();
    }

    private static async Task<IResult> GetMaterialById(int materialId, AppDbContext db)
    {
        // логика
        return Results.Ok();
    }
}

internal class AppDbContext
{
}
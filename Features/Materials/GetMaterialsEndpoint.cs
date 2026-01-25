using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace FlashLearnerApi.Features.Materials
{
    public static class GetMaterialsEndpoint
    {
        public static async Task<IResult> HandleGetAll(IMaterialStore store)
        {
            var list = await store.GetAllAsync();
            return Results.Ok(list);
        }

        public static async Task<IResult> HandleGetById(int id, IMaterialStore store)
        {
            var item = await store.GetByIdAsync(id);
            return item is null ? Results.NotFound() : Results.Ok(item);
        }
    }
}

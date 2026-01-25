using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace FlashLearnerApi.Features.Materials
{
    public static class GetMaterialsEndpoint
    {Features/Materials/InMemoryMaterialStore.cs
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FlashLearnerApi.Features.Materials
{
    // Thread-safe in-memory store. Сохраняет только метаданные (для примера).
    public class InMemoryMaterialStore : IMaterialStore
    {
        private readonly ConcurrentDictionary<int, Material> _items = new();
        private int _idCounter = 0;

        public Task<IEnumerable<MaterialDto>> GetAllAsync()
        {
            var list = _items.Values
                .OrderByDescending(m => m.CreatedAt)
                .Select(m => new MaterialDto(m.Id, m.Title, m.Content, m.FileName, m.CreatedAt));
            return Task.FromResult<IEnumerable<MaterialDto>>(list);
        }

        public Task<MaterialDto?> GetByIdAsync(int id)
        {
            if (_items.TryGetValue(id, out var m))
                return Task.FromResult<MaterialDto?>(new MaterialDto(m.Id, m.Title, m.Content, m.FileName, m.CreatedAt));

            return Task.FromResult<MaterialDto?>(null);
        }

        public Task<MaterialDto> AddAsync(string title, string content, string? fileName)
        {
            var id = System.Threading.Interlocked.Increment(ref _idCounter);
            var m = new Material(id, title, content, fileName, DateTime.UtcNow);
            _items[id] = m;
            var dto = new MaterialDto(m.Id, m.Title, m.Content, m.FileName, m.CreatedAt);
            return Task.FromResult(dto);
        }

        public Task<bool> DeleteAsync(int id)
        {
            return Task.FromResult(_items.TryRemove(id, out _));
        }
    }
}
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

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<FlashLearnerApi.Features.Materials.IMaterialStore, FlashLearnerApi.Features.Materials.InMemoryMaterialStore>();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}




app.MapGet("/", () => "Hello World!");
app.Run();

          


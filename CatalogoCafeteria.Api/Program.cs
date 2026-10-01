using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options => 
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Catálogo Cafetería API",
        Version = "v1",
        Description = "API para el menú diario y catálogo de productos",
    });
});


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorWasm", policy =>
    {
        policy.WithOrigins("https://localhost:7001", "http://localhost:5000") // URLs exactas de tu Blazor WASM
              .AllowAnyMethod()
              .AllowAnyHeader(); // Permite todos los headers, incluyendo 'Authorization'
    });
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Catálogo Cafetería API v1");
    });
}

app.UseHttpsRedirection();



app.UseAuthorization();

app.MapControllers();

app.Run();

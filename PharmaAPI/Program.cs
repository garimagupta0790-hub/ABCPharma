using PharmaAPI.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<IDataService, DataService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Web",
        policy => policy
            .WithOrigins("https://localhost:7176") // Web project port
            .AllowAnyHeader()
            .AllowAnyMethod());
});

// Add Swagger for testing
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "PharmacyApp.API v1");
        c.RoutePrefix = string.Empty; // Swagger UI at root
    });
}

app.UseHttpsRedirection();

app.UseRouting();
app.UseCors("Web");
app.UseAuthorization();

app.MapControllers();

app.Run();

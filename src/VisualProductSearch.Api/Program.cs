using VisualProductSearch.Application.Interfaces;
using VisualProductSearch.Application.Services;
using VisualProductSearch.Common.Middleware;
using VisualProductSearch.Infrastructure;
using VisualProductSearch.Repository.Implementations;
using VisualProductSearch.Repository.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Presentation
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Infrastructure (DbContext, HttpClient ke ml-service, options)
builder.Services.AddInfrastructure(builder.Configuration);

// Repository
builder.Services.AddScoped<IModelRepository, ModelRepository>();

// Application
builder.Services.AddScoped<IProductSearchService, ProductSearchService>();

var app = builder.Build();

// Cross-cutting: global exception handling (requirement 4a & 6b)
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

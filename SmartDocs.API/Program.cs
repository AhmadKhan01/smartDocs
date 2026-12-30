using Microsoft.EntityFrameworkCore;
using SmartDocs.Infrastructure.Persistence;
using SmartDocs.Application.Interfaces;
using SmartDocs.Infrastructure.Persistence.Repositories;    
using SmartDocs.Infrastructure.Services;
using SmartDocs.Application.Services;
using Azure.Storage.Blobs;
using SmartDocs.Infrastructure.Storage;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<SmartDocsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();
builder.Services.AddScoped<IPdfTextExtractor, PdfTextExtractor>();
builder.Services.AddScoped<ITextChunker, TextChunker>();
builder.Services.AddHttpClient<IEmbeddingService, GeminiEmbeddingService>();
builder.Services.AddHttpClient<IChatService, GeminiChatService>();
builder.Services.AddSingleton(_ =>
    new BlobContainerClient(
        builder.Configuration["BlobStorage:ConnectionString"],
        "documents"));
builder.Services.AddScoped<IFileStorageService, BlobFileStorageService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        // policy.WithOrigins("http://localhost:4200") // Replace with your frontend URL
        //        .AllowAnyHeader()
        //        .AllowAnyMethod();
        policy.WithOrigins(
          "http://localhost:4200",
          "https://black-meadow-033c74e00.3.azurestaticapps.net")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseCors("AllowAngular");

app.MapControllers();

app.Run();

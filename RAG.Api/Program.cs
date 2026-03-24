using Npgsql;
using RAG.Api.Data;
using RAG.Api.Helpers;
using RAG.Api.Services;
NpgsqlConnection.GlobalTypeMapper.UseVector();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddScoped<DatabaseService>();
builder.Services.AddHttpClient<OllamaService>();
builder.Services.AddScoped<RAGService>();
builder.Services.AddScoped<RAGService>();
builder.Services.AddScoped<PromptBuilder>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


// Configure the HTTP request pipeline.
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();


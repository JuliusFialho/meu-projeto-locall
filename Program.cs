using Microsoft.EntityFrameworkCore;
using MeuProjetoLocal;
var builder = WebApplication.CreateBuilder(args);

// Configurar conexão com o MySQL
var connectionString = "Server=localhost;Port=3306;Database=loja;User=root;Password=senha123;";
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// --- ENDPOINTS DE TESTE ---




// 1. Listar todos os produtos
app.MapGet("/produtos", async (AppDbContext db) =>
{
    return await db.Produtos.ToListAsync();
});

// 2. Cadastrar um novo produto
app.MapPost("/produtos", async (Produto produto, AppDbContext db) =>
{
    db.Produtos.Add(produto);
    await db.SaveChangesAsync();
    return Results.Created($"/produtos/{produto.Id}", produto);
});

app.Run();
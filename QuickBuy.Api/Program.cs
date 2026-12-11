using Microsoft.EntityFrameworkCore;
using QuickBuy.Api.Services;
using QuickBuy.Dominio.Contratos;
using QuickBuy.Dominio.Entidades;
using QuickBuy.Repositorio.Contexto;
using QuickBuy.Repositorio.Repositorios;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("QuickBuy")
    ?? throw new InvalidOperationException("Configure a connection string named 'QuickBuy'.");
var databaseProvider = builder.Configuration["Database:Provider"] ?? "SqlServer";
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? ["http://localhost:4200"];

builder.Services.AddDbContext<QuickBuyContexto>(options =>
{
    switch (databaseProvider.ToLowerInvariant())
    {
        case "sqlite":
            options.UseSqlite(connectionString);
            break;
        case "sqlserver":
            options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure());
            break;
        default:
            throw new InvalidOperationException($"Unsupported database provider '{databaseProvider}'.");
    }
});
builder.Services.AddCors(options => options.AddPolicy("Storefront", policy =>
    policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddControllers();
builder.Services.AddScoped<IProdutoRepositorio, ProdutoRepositorios>();
builder.Services.AddScoped<IProdutoService, ProdutoService>();

var app = builder.Build();

app.UseCors("Storefront");
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapControllers();

if (builder.Configuration.GetValue<bool>("Demo:InitializeDatabase"))
{
    await using var scope = app.Services.CreateAsyncScope();
    var context = scope.ServiceProvider.GetRequiredService<QuickBuyContexto>();
    await context.Database.EnsureCreatedAsync();
    if (!await context.Produtos.AnyAsync())
    {
        context.Produtos.AddRange(
            new Produto { Nome = "Vans Old Skool", Descricao = "Clássico de skate para a rotina e o rolê.", Preco = 429.90m, Categoria = "calcados", ImagemUrl = "/images/products/sneaker-01.jpg" },
            new Produto { Nome = "Tênis Skate Canvas", Descricao = "Silhueta casual com sola de borracha.", Preco = 289.90m, Categoria = "calcados", ImagemUrl = "/images/products/sneaker-02.jpg" },
            new Produto { Nome = "Capacete BMX Street", Descricao = "Proteção leve para sessões na pista.", Preco = 199.90m, Categoria = "bmx", ImagemUrl = "/images/products/bmx-01.jpg" },
            new Produto { Nome = "BMX Urban 20", Descricao = "Montagem demonstrativa para as ruas.", Preco = 1499.90m, Categoria = "bmx", ImagemUrl = "/images/products/bmx-02.jpg" },
            new Produto { Nome = "Smartphone Pixel", Descricao = "Celular demonstrativo com câmera ampla.", Preco = 2499.90m, Categoria = "telefones", ImagemUrl = "/images/products/phone-01.jpg" },
            new Produto { Nome = "Telefone Compacto", Descricao = "Um modelo leve para o dia a dia.", Preco = 899.90m, Categoria = "telefones", ImagemUrl = "/images/products/phone-02.jpg" },
            new Produto { Nome = "Garrafa Térmica", Descricao = "Acompanha você da cidade à trilha.", Preco = 119.90m, Categoria = "outros", ImagemUrl = "/images/products/accessory-02.jpg" },
            new Produto { Nome = "Fone Bluetooth", Descricao = "Som para a próxima volta no quarteirão.", Preco = 259.90m, Categoria = "outros", ImagemUrl = "/images/products/accessory-01.jpg" }
        );
        await context.SaveChangesAsync();
    }
}

await app.RunAsync();

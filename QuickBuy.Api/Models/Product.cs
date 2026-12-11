namespace QuickBuy.Api.Models;

public sealed class Product
{
    public int Id { get; set; }
    public required string Nome { get; set; }
    public required string Descricao { get; set; }
    public decimal Preco { get; set; }
    public required string Categoria { get; set; }
    public string? ImagemUrl { get; set; }
}

using QuickBuy.Api.Models;
using QuickBuy.Dominio.Contratos;

namespace QuickBuy.Api.Services;

public sealed class ProdutoService(IProdutoRepositorio repositorio) : IProdutoService
{
    public async Task<IReadOnlyList<Product>> ObterCatalogoAsync(CancellationToken cancellationToken)
    {
        var produtos = await repositorio.ObterCatalogoAsync(cancellationToken);
        return produtos.Select(produto => new Product
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Descricao = produto.Descricao,
            Preco = produto.Preco,
            Categoria = produto.Categoria,
            ImagemUrl = produto.ImagemUrl
        }).ToList();
    }
}

using QuickBuy.Api.Models;

namespace QuickBuy.Api.Services;

public interface IProdutoService
{
    Task<IReadOnlyList<Product>> ObterCatalogoAsync(CancellationToken cancellationToken);
}

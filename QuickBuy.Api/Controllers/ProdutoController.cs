using Microsoft.AspNetCore.Mvc;
using QuickBuy.Api.Models;
using QuickBuy.Api.Services;

namespace QuickBuy.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProdutoController(IProdutoService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<Product>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<Product>>> Get(CancellationToken cancellationToken)
    {
        var products = await service.ObterCatalogoAsync(cancellationToken);

        return Ok(products);
    }
}

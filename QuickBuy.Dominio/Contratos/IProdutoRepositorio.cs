using QuickBuy.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace QuickBuy.Dominio.Contratos
{
    public interface IProdutoRepositorio : IBaseRepositorio<Produto>
    {
        Task<IReadOnlyList<Produto>> ObterCatalogoAsync(CancellationToken cancellationToken);
    }
}

using QuickBuy.Dominio.Contratos;
using QuickBuy.Dominio.Entidades;
using QuickBuy.Repositorio.Contexto;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace QuickBuy.Repositorio.Repositorios
{
    public class ProdutoRepositorios : BaseRepositorio<Produto>, IProdutoRepositorio
    {
        public ProdutoRepositorios(QuickBuyContexto quickBuyContexto) : base(quickBuyContexto)
        {

        }

        public async Task<IReadOnlyList<Produto>> ObterCatalogoAsync(CancellationToken cancellationToken)
        {
            return await QuickBuyContexto.Produtos.AsNoTracking()
                .OrderBy(produto => produto.Id)
                .ToListAsync(cancellationToken);
        }
    }
}

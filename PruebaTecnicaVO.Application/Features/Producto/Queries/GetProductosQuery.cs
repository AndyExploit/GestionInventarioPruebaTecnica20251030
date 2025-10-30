using MediatR;
using PruebaTecnicaVO.Domain.Entities.Base;
using PruebaTecnicaVO.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PruebaTecnicaVO.Application.UseCases.Interfaces;

namespace PruebaTecnicaVO.Application.Features.Producto.Queries
{
    public class GetProductosQuery : IRequest<ListResponse<ProductoEntity>>
    {
        public class GetProductosQueryHandler : IRequestHandler<GetProductosQuery, ListResponse<ProductoEntity>>
        {
            private readonly IProductoUseCase _productoUseCase;

            public GetProductosQueryHandler(IProductoUseCase productoUseCase)
            {
                _productoUseCase = productoUseCase ?? throw new ArgumentNullException(nameof(productoUseCase));
            }

            public async Task<ListResponse<ProductoEntity>> Handle(GetProductosQuery query, CancellationToken cancellationToken)
            {
                var res = new ListResponse<ProductoEntity>();

                var lista = await _productoUseCase.GetProductos();

                if (lista.Count == 0)
                {
                    res.Items = null;
                    res.Code = 1;
                    res.Message = "Negativo";
                }
                else
                {
                    res.Items = lista;
                    res.Code = 1;
                    res.Message = "Positivo";
                }

                return res;
            }

        }
    }
}

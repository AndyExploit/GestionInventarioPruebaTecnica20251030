using PruebaTecnicaVO.Application.Interfaces.Queries;
using PruebaTecnicaVO.Application.Interfaces.Commands;
using PruebaTecnicaVO.Application.UseCases.Interfaces;
using PruebaTecnicaVO.Domain.Entities;
using PruebaTecnicaVO.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PruebaTecnicaVO.Application.Features.Producto.Commands;

namespace PruebaTecnicaVO.Application.UseCases
{
    public class ProductoUseCase : IProductoUseCase
    {
        private readonly IProductoQuery _productoQuery;
        private readonly IProductoCommand _productoCommand;

        public ProductoUseCase(IProductoQuery productoQuery, IProductoCommand productoCommand)
        {
            _productoQuery = productoQuery ?? throw new ArgumentNullException(nameof(productoQuery));
            _productoCommand = productoCommand ?? throw new ArgumentNullException(nameof(productoCommand));
        }

        public async Task<IList<ProductoEntity>> GetProductos()
        {
            return await _productoQuery.GetProductos();
        }

        public async Task<ExecuteQueryResponse<decimal>> CreateProducto(CreateProductoCommand param)
        {
            return await _productoCommand.CreateProducto(param);
        }
    }
}

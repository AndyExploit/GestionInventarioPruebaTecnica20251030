using PruebaTecnicaVO.Application.Features.Producto.Commands;
using PruebaTecnicaVO.Domain.Entities;
using PruebaTecnicaVO.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnicaVO.Application.UseCases.Interfaces
{
    public interface IProductoUseCase
    {
        Task<IList<ProductoEntity>> GetProductos();
        Task<ExecuteQueryResponse<decimal>> CreateProducto(CreateProductoCommand param);
    }
}

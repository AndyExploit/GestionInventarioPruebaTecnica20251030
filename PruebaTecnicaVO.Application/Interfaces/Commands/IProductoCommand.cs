using PruebaTecnicaVO.Application.Features.Producto.Commands;
using PruebaTecnicaVO.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnicaVO.Application.Interfaces.Commands
{
    public interface IProductoCommand
    {
        Task<ExecuteQueryResponse<decimal>> CreateProducto(CreateProductoCommand param);
    }
}

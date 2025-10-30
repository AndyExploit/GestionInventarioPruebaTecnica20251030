using PruebaTecnicaVO.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnicaVO.Application.Interfaces.Queries
{
    public interface IProductoQuery
    {
        Task<IList<ProductoEntity>> GetProductos();
    }
}

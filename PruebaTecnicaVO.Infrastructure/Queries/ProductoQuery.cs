using Dapper;
using PruebaTecnicaVO.Application.Interfaces.Queries;
using PruebaTecnicaVO.Domain.Entities;
using PruebaTecnicaVO.Infrastructure.DbContext.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnicaVO.Infrastructure.Queries
{
    public class ProductoQuery : IProductoQuery
    {
        private readonly IAppDbContext _appContext;

        public ProductoQuery(IAppDbContext appDbContext)
        {
            _appContext = appDbContext;
        }

        public async Task<IList<ProductoEntity>> GetProductos()
        {
            string storedProcedure = "sp_GetProductos";
            try
            {
                using var connection = _appContext.GetConnection();
                return (await connection.QueryAsync<ProductoEntity>(
                    storedProcedure,
                    commandType: CommandType.StoredProcedure
                )).ToList();
            }
            catch (Exception e)
            {
                string error = "Proceso en " + e.Message;
                throw new Exception(error);
            }
        }
    }
}

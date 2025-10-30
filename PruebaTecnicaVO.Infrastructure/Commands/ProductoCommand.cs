using Dapper;
using PruebaTecnicaVO.Application.Features.Producto.Commands;
using PruebaTecnicaVO.Application.Interfaces.Commands;
using PruebaTecnicaVO.Domain.Entities.Base;
using PruebaTecnicaVO.Infrastructure.DbContext.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnicaVO.Infrastructure.Commands
{
    public class ProductoCommand : IProductoCommand
    {
        private readonly IAppDbContext _appContext;

        public ProductoCommand(IAppDbContext appDbContext)
        {
            _appContext = appDbContext;
        }

        public async Task<ExecuteQueryResponse<decimal>> CreateProducto(CreateProductoCommand param)
        {
            string _query = @"
        INSERT INTO Productos (
            Codigo,
            Nombre,
            Descripcion,
            Precio,
            Cantidad,
            Bitacora,
            Activo
        )
        VALUES (
            @Codigo,
            @Nombre,
            @Descripcion,
            @Precio,
            @Cantidad,
            @Bitacora,
            @Activo
        );

        SELECT CAST(SCOPE_IDENTITY() AS DECIMAL(18,0));";

            ExecuteQueryResponse<decimal> executeQueryResponse = new ExecuteQueryResponse<decimal>();

            using var connection = _appContext.GetConnection();

            // Ejecutamos la inserción y obtenemos el ID del nuevo producto
            var newId = await connection.ExecuteScalarAsync<decimal>(_query, new
            {
                Codigo = param.Codigo,
                Nombre = param.Nombre,
                Descripcion = param.Descripcion,
                Precio = param.Precio,
                Cantidad = param.Cantidad,
                Bitacora = param.Bitacora,
                Activo = param.Activo
            });

            executeQueryResponse.ReturnValue = newId;
            executeQueryResponse.RowsAffected = newId > 0 ? 1 : 0;

            return executeQueryResponse;
        }

    }
}

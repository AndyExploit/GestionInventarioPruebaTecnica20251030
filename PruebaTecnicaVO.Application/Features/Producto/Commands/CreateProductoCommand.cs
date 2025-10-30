using MediatR;
using PruebaTecnicaVO.Application.UseCases.Interfaces;
using PruebaTecnicaVO.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnicaVO.Application.Features.Producto.Commands
{
    public class CreateProductoCommand : IRequest<ObjectResponse<decimal>>
    {
        public string Codigo { get; set; } = null!;

        public string Nombre { get; set; } = null!;

        public string? Descripcion { get; set; }

        public decimal Precio { get; set; }

        public int Cantidad { get; set; }

        public string? Bitacora { get; set; }

        public bool Activo { get; set; } = true;

        public class CreateProductoCommandHandler : IRequestHandler<CreateProductoCommand, ObjectResponse<decimal>>
        {
            #region ATRIBUTOS
            private readonly IProductoUseCase _productoUseCase;
            #endregion

            #region CONTRUCTOR
            public CreateProductoCommandHandler(IProductoUseCase productoUseCase)
            {
                _productoUseCase = productoUseCase ?? throw new ArgumentNullException(nameof(productoUseCase));
            }
            #endregion

            #region METODOS
            public async Task<ObjectResponse<decimal>> Handle(CreateProductoCommand query, CancellationToken cancellationToken)
            {
                var response = new ObjectResponse<decimal>();

                var data = await _productoUseCase.CreateProducto(query);

                if (data == null || data.RowsAffected == 0 || data.ReturnValue == 0)
                {
                    response.Code = 0;
                    response.Message = "Error en la creación del Producto";
                    response.Item = 0;
                }
                else
                {
                    response.Code = 1;
                    response.Message = "Producto Creado Con éxito";
                    response.Item = data.ReturnValue;
                }

                return response;
            }
            #endregion
        }
    }
}

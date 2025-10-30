using Microsoft.AspNetCore.Mvc;
using PruebaTecnicaVO.Application.Features.Producto.Queries;
using PruebaTecnicaVO.Domain.Entities.Base;
using PruebaTecnicaVO.Domain.Entities;
using PruebaTecnicaVO.Application.Features.Producto.Commands;

namespace PruebaTecnicaVO.WebApi.Controllers.v1
{
    public class ProductoController : BaseApiController
    {
        public ProductoController()
        {
        }

        [HttpGet("ObtenerProductos")]
        [ProducesResponseType(typeof(ObjectResponse<ProductoEntity>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProductos()
        {
            try
            {
                return Ok(await Mediator.Send(new GetProductosQuery()));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.StackTrace);
            }
        }

        [HttpPost("GuardarProducto")]
        [ProducesResponseType(typeof(ResponseGeneric), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ResponseGeneric))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ResponseGeneric))]
        public async Task<IActionResult> GuardarProducto([FromBody] CreateProductoCommand command)
        {
            try
            {
                // Validaciones básicas antes de ejecutar el comando
                if (string.IsNullOrWhiteSpace(command.Codigo) ||
                    string.IsNullOrWhiteSpace(command.Nombre) ||
                    command.Precio <= 0 ||
                    command.Cantidad < 0)
                {
                    return BadRequest(new ResponseGeneric
                    {
                        Code = StatusCodes.Status400BadRequest,
                        Message = "Debe ingresar todos los campos obligatorios: Código, Nombre, Precio (>0) y Cantidad (>=0)."
                    });
                }

                var result = await Mediator.Send(command);
                return Ok(result);
            }
            catch (Exception ex)
            {

                var response = new ResponseGeneric
                {
                    Code = 0,
                    Message = "Ha ocurrido un error al crear el producto."
                };

                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }
    }
}

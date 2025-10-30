using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnicaVO.Domain.Entities
{
    public class PedidoEntity
    {
        public int Id { get; set; }

        public string CodigoPedido { get; set; } = null!;

        public DateTime FechaPedido { get; set; } = DateTime.Now;

        public string Estado { get; set; } = "Pendiente"; // Pendiente, Completado, Cancelado, Rechazado

        public decimal Total { get; set; }

        // 🔗 Relación: un pedido tiene muchos detalles
        public ICollection<PedidoDetalleEntity>? PedidoDetalles { get; set; }
    }

    public class PedidoDetalleEntity
    {
        public int Id { get; set; }

        public int PedidoId { get; set; }

        public int ProductoId { get; set; }

        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

        public decimal Subtotal => Cantidad * PrecioUnitario;

        // 🔗 Relaciones de navegación
        public PedidoEntity? Pedido { get; set; }

        public ProductoEntity? Producto { get; set; }
    }
}

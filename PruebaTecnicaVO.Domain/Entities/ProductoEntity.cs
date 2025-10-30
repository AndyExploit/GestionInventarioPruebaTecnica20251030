using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnicaVO.Domain.Entities
{
    public class ProductoEntity
    {
        public int Id { get; set; }

        public string Codigo { get; set; } = null!;

        public string Nombre { get; set; } = null!;

        public string? Descripcion { get; set; }

        public decimal Precio { get; set; }

        public int Cantidad { get; set; }

        public string? Bitacora { get; set; }

        public bool Activo { get; set; } = true;

        // 🔗 Relación: un producto puede tener muchos detalles de pedido
        public ICollection<PedidoDetalleEntity>? PedidoDetalles { get; set; }
    }
}

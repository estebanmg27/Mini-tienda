using System;
using System.Collections.Generic;
using System.Text;

namespace MiniTienda.Model
{
    public class Venta
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Today;
        public int? ClienteId { get; set; }
        public decimal? Total { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace MiniTienda.Model
{
    public class Producto
    {
        public int id { get; set; }
        public string nombre { get; set; } = string.Empty;
        public decimal precio { get; set; }
        public int stock { get; set; }
        public int? CategoriaId { get; set; }
    }
}

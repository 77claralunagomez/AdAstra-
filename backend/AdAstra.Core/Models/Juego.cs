using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdAstra.Core.Models
{
    public class Juego
    {
        public int JuegoId { get; set; }
        public string Titulo { get; set; }
        public string Categoria { get; set; } // Matemática, Lengua
        public string Tema { get; set; } // Ej: Vocales, Sumas, Series
        public int SeccionEdadId { get; set; }
    }
}


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoogleScrapper
{
    public class ResultadoImagen
    {
        public ResultadoImagen(string resultadoImagen)
        {
            URL = resultadoImagen;
        }
        public string URL { get; set; } = string.Empty;
    }
}

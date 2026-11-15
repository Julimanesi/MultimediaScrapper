using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoogleScrapper
{
    internal static class Configuraciones
    {
        public static string YoutubeApiKey { get; set; } = "";
        public static string YtDlpExe { get; set; } = "";
    }

    internal class ConfiguracionesApp
    {
        public string YoutubeApiKey { get; set; } = "";
        public string PathExeFileYtDlp { get; set; } = "";
    }
}

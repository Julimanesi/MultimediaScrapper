using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoogleScrapper
{
    public class ResultadoVideo
    {
        public string URLVideo { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;

        public string Duration { get; set; } = string.Empty;
        public string Thumbnail { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;

        public string DatosAMostrar
        { 
            get { return $"Titulo: {Title}| Duración: {Duration}| Fecha: {Date}"; }
        }

        public ResultadoVideo(string uRLVideo, string title,string duration,string thumbnail,string date)
        {
            URLVideo = uRLVideo;
            Title = title;
            Duration = duration;
            Thumbnail = thumbnail;
            Date = date;
        }
    }
}

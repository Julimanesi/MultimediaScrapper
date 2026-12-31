using HtmlAgilityPack;
using SerpApi;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoogleScrapper
{
    public class ImagenScrapper
    {
        private const string videoURLSelect = "&tbm=isch";
        private static HtmlWeb web = new HtmlWeb();

        private int IndexTamanio;
        private int IndexColor;
        private int IndexTipo;
        private int IndexFecha;
        private string NombreImagen = "";

        public SerpApiResponse? ResultadoActual { get; set; } = null;

        public ImagenScrapper(string nombreImagen, int indexTamanio, int indexColor, int indexTipo, int indexFecha)
        {
            NombreImagen = nombreImagen;
            IndexTamanio = indexTamanio;
            IndexColor = indexColor;
            IndexTipo = indexTipo;
            IndexFecha = indexFecha;
        }

        public List<ResultadoImagen> ObtenerLinksImagenesViejo(bool desdeURL = false)
        {
            List<ResultadoImagen> resultadoImagenList = new List<ResultadoImagen>();
            string request = desdeURL ? NombreImagen : MainForm.URLGoogle + NombreImagen.Replace(" ", "+") + videoURLSelect;

            if (IndexTamanio > 0 || IndexColor > 0 || IndexTipo > 0 || IndexFecha > 0)
            {
                request += "&tbs=";
                List<string> tbsParam = new List<string>();
                if (IndexTamanio > 0)
                    tbsParam.Add("isz:" + GetCodigoTamanio(IndexTamanio));
                //if (IndexColor != 0)
                //    tbsParam.Add();
                if (IndexTipo > 0)
                    tbsParam.Add("itp:" + GetCodigoTipo(IndexTipo));
                if (IndexFecha > 0)
                    tbsParam.Add("qdr:" + GetCodigoFecha(IndexFecha));
                request += string.Join("%2C", tbsParam);
            }



            var htmlDoc = web.Load(request);
            var htmlNodePosBody = htmlDoc.DocumentNode.SelectSingleNode("/html/body");
            if (htmlNodePosBody != null)
            {
                foreach (var imagen in htmlNodePosBody.Descendants("img").Where(x => x.NodeType == HtmlNodeType.Element && x.HasAttributes))
                {
                    var href = desdeURL ? imagen.Attributes.Where(x => x.Name == "src" || x.Name == "data-src").FirstOrDefault() : imagen.Attributes.Where(x => x.Name == "data-src").FirstOrDefault();
                    if (href != null)
                    {
                        string link = href.Value;
                        resultadoImagenList.Add(new ResultadoImagen(link));
                    }
                }
            }

            return resultadoImagenList.DistinctBy(x => x.URL).ToList();
        }

        #region SerpApi

        public async Task<List<ResultadoImagen>> ObtenerLinksImagenes(int pagina = 0)
        {
            List<ResultadoImagen> resultadoImagenList = new List<ResultadoImagen>();

            using var client = GetSerpApiClient();
            string tbs = "";
            if (IndexTamanio != 0 || IndexColor != 0 || IndexTipo != 0 || IndexFecha != 0)
            {
                List<string> tbsParam = new List<string>();
                if (IndexTamanio != 0)
                    tbsParam.Add("isz:" + GetCodigoTamanio(IndexTamanio));
                if (IndexColor != 0)
                    tbsParam.Add(GetCodigoColor(IndexColor));
                if (IndexTipo != 0)
                    tbsParam.Add("itp:" + GetCodigoTipo(IndexTipo));
                if (IndexFecha != 0)
                    tbsParam.Add("qdr:" + GetCodigoFecha(IndexFecha));
                tbs += string.Join(",", tbsParam);
            }

            var parameters = new Dictionary<string, string>
            {
                ["engine"] = "google_images_light",
                ["q"] = NombreImagen,
                ["start"] = (pagina * 10).ToString(),
                ["safe"] = "off",
                ["tbs"] = tbs
            };
            if (pagina == 0)
            {
                var results = await client.SearchAsync(parameters);
                ResultadoActual = results;
            }
            else
            {
                await GetSiguienteResultado(client);
            }
            if (ResultadoActual == null)
            {
                return resultadoImagenList;
            }
            var image_results = ResultadoActual.Root.GetProperty("images_results");
            image_results.EnumerateArray().ToList().ForEach(image =>
            {
                string link = image.TryGetProperty("link", out var linkProperty) ? linkProperty.GetString() : string.Empty;
                string title = image.TryGetProperty("title", out var titleProperty) ? titleProperty.GetString() : string.Empty;
                string thumbnail = image.TryGetProperty("thumbnail", out var thumbnailProperty) ? thumbnailProperty.GetString() : string.Empty;
                string original = image.TryGetProperty("original", out var originalProperty) ? originalProperty.GetString() : string.Empty;
                resultadoImagenList.Add(new ResultadoImagen(!string.IsNullOrWhiteSpace(original) ? original : thumbnail));
            });
            return resultadoImagenList;
        }

        private SerpApiClient GetSerpApiClient()
        {
            if (string.IsNullOrWhiteSpace(Configuraciones.SerpApiKey))
            {
                throw new Exception("Api Key de SerpApi Vacia");
            }
            return new SerpApiClient(Configuraciones.SerpApiKey);
        }

        public async Task<SerpApiResponse?> GetSiguienteResultado(SerpApiClient client)
        {
            try
            {
                if (ResultadoActual == null)
                {
                    return null;
                }
                ResultadoActual = await client.NextPageAsync(ResultadoActual);
                return ResultadoActual;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public int GetNroPaginas(BackgroundWorker worker)
        {
            int nroPaginas = 10;
            if (worker != null)
            {
                worker.ReportProgress(0, new ProgresoTotal(0, 0, nroPaginas));
            }
            return nroPaginas;
        }

        #endregion

        private string GetCodigoTamanio(int IndexTamanio)
        {
            string cod = "";
            switch (IndexTamanio)
            {
                case 1: //Grandes
                    cod = "l";
                    break;
                case 2: //medianas
                    cod = "m";
                    break;
                case 3: //Iconos
                    cod = "i";
                    break;
            }
            return cod;
        }

        private string GetCodigoColor(int IndexColor)
        {
            string cod = "";
            switch (IndexColor)
            {
                case 1: //blanco
                    cod = "white";
                    break;
                case 2: //negro
                    cod = "black";
                    break;
                case 3: //amarillo
                    cod = "yellow";
                    break;
                case 4: //rojo
                    cod = "red";
                    break;
                case 5: //azul
                    cod = "blue";
                    break;
                case 6: //verde
                    cod = "green";
                    break;
                case 7: //morado
                    cod = "purple";
                    break;
                case 8: //naranja
                    cod = "orange";
                    break;
                case 9: //rosa
                    cod = "pink";
                    break;
                case 10: //gris
                    cod = "gray";
                    break;
            }
            return cod;
        }

        private string GetCodigoTipo(int IndexTipo)
        {
            string cod = "";
            switch (IndexTipo)
            {
                case 1: //Imagenes prediseñadas
                    cod = "clipart";
                    break;
                case 2: //Dibujo de lineas
                    cod = "lineart";
                    break;
                case 3: //Gif
                    cod = "animated";
                    break;
            }
            return cod;
        }

        private string GetCodigoFecha(int IndexFecha)
        {
            string cod = "";
            switch (IndexFecha)
            {
                case 1: // ultimas 24 horas
                    cod = "d";
                    break;
                case 2: //ultima semana
                    cod = "w";
                    break;
                case 3: //ultimo mes
                    cod = "m";
                    break;
                case 4: //ultimo año
                    cod = "y";
                    break;
            }
            return cod;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using System.Web.UI;
using System.Xml;
using WebAppPoliMusicV4.Models;

namespace WebAppPoliMusicV4
{
    public partial class Song : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindData();
                BindDataSet();
                RegisterAsyncTask(new PageAsyncTask(LoadSongsRestXml));
            }
        }

        private async Task LoadSongsRestXml()
        {
            string apiSongUrl = ConfigurationManager.AppSettings["ApiSongUrl"];
            try
            {
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xml"));
                    using (HttpResponseMessage response = await client.GetAsync(apiSongUrl))
                    {
                        response.EnsureSuccessStatusCode();
                        var serializer = new DataContractSerializer(typeof(List<SongModel>));

                        using (var stream = await response.Content.ReadAsStreamAsync())
                        {
                            gridViewSongRestXml.DataSource = (List<SongModel>)serializer.ReadObject(stream);
                            gridViewSongRestXml.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException ||
                                       ex is SerializationException || ex is XmlException)
            {
                Trace.Warn("REST", "No se pudo cargar el XML de canciones.", ex);
                gridViewSongRestXml.EmptyDataText = "No se pudieron cargar las canciones del servicio REST.";
                gridViewSongRestXml.DataSource = new SongModel[0];
                gridViewSongRestXml.DataBind();
            }
        }

        private void BindData()
        {
            ServiceReferenceSong.Song[] songs = new ServiceReferenceSong.WebServiceSongSoapClient().Read();
            if (songs != null && songs.Length > 0)
            {
                gridViewSong.DataSource = songs;
                gridViewSong.DataBind();
            }
        }
        private void BindDataSet()
        {
            DataTable dtSong = new ServiceReferenceSong.WebServiceSongSoapClient().ReadDataSet().Tables[0];
            if (dtSong != null && dtSong.Rows.Count > 0)
            {
                gridViewSong1.DataSource = dtSong;
                gridViewSong1.DataBind();
            }
        }
    }



}

using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Web.Http;
using System.Web.Http.Description;
using WebApiPoliMusicRestXMLV4.Models;
using WebApiPoliMusicRestXMLV4.Repositories;

namespace WebApiPoliMusicRestXMLV4.Controllers
{
    [RoutePrefix("api/song")]
    public class SongController : ApiController
    {
        private readonly SongRepository songRepository = new SongRepository();

        [HttpGet]
        [Route("")]
        public List<Song> Get()
        {
            return songRepository.GetSongs();
        }

        [HttpGet]
        [Route("{id:int}", Name = "SongById")]
        [ResponseType(typeof(Song))]
        public IHttpActionResult Get(int id)
        {
            Song song = songRepository.GetSongById(id);
            return song == null ? (IHttpActionResult)NotFound() : Ok(song);
        }

        [HttpPost]
        [Route("")]
        [ResponseType(typeof(Song))]
        public IHttpActionResult Post([FromBody] Song song)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (song == null)
            {
                return BadRequest("Envía una canción en el cuerpo XML.");
            }

            song.Id = songRepository.AddSong(song);
            return CreatedAtRoute("SongById", new { id = song.Id }, song);
        }

        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult Put(int id, [FromBody] Song song)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (song == null)
            {
                return BadRequest("Envía una canción en el cuerpo XML.");
            }

            if (song.Id != 0 && song.Id != id)
            {
                return BadRequest("El Id del XML debe coincidir con el de la ruta.");
            }

            song.Id = id;
            return songRepository.UpdateSong(song) > 0
                ? (IHttpActionResult)StatusCode(HttpStatusCode.NoContent)
                : NotFound();
        }

        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                return songRepository.DeleteSong(id) > 0
                    ? (IHttpActionResult)StatusCode(HttpStatusCode.NoContent)
                    : NotFound();
            }
            catch (SqlException exception) when (exception.Number == 547)
            {
                return Content(HttpStatusCode.Conflict, "La canción tiene registros relacionados.");
            }
        }
    }
}

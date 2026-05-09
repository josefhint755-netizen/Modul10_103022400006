using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Modul10_103022400006.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameController : ControllerBase
    {
        private static List<Game> games = new List<Game>
        {
            new Game{ Id = 1, Name = "Valorant", Developer = "Riot Games", TahunRilis = 2020, Genre = "FPS", Rating = 8.5,
                Platform = new string[] {"PC"}, Mode = new string[] {"MultiPlayer" }, IsOnline = true, Harga = 0},

            new Game{ Id = 2, Name = "GTA V", Developer = "“Rockstar Games", TahunRilis = 2013, Genre = "Open World", Rating = 9.5,
                Platform = new string[] {"PC","PS4", "PS5","Xbox"}, Mode = new string[] {"SinglePlayer" }, IsOnline = true, Harga = 300000},

            new Game{ Id = 3, Name = "The Witcher 3", Developer = "“CD Projekt Red", TahunRilis = 2015, Genre = "RPG", Rating = 9.7,
                Platform = new string[] {"PC","PS4", "PS5", "Xbox", "Switch"}, Mode = new string[] {"SinglePlayer" }, IsOnline = false, Harga = 250000 },
        };

        // GET: api/<GameController>
        [HttpGet]
        public ActionResult<IEnumerable<Game>> GetAll()
        {
            return Ok(games);
        }

        // GET api/<GameController>/5
        [HttpGet("{id}")]
        public ActionResult<Game> GetById(int id)
        {
            int index = id - 1;
            if(index < 0 || index >= games.Count)
            {
                return NotFound("Games tidak ditemukan. Gunakan index mulai dari 1");
            }
            return games[index];
        }

        // POST api/<GameController>
        [HttpPost]
        public void Post([FromBody] Game newGame)
        {
            games.Add(newGame);
        }

        // PUT api/<GameController>/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, Game newGame)
        {

            int index = id - 1;

            if (index == -1)
            {
                return NotFound();
            }
            games[index] = newGame;
            return Ok(newGame);
        }

        // DELETE api/<GameController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id, Game newGame)
        {
            int index = id - 1;

            if (index < 0 || index >= games.Count)
            {
                return NotFound();
            }
            games.RemoveAt(index);
            return Ok();

        }
    }
}

using GamesApi.Data;
using GamesApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GamesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GamesController(GameDbContext context) : ControllerBase
    {
        private readonly GameDbContext _context = context;

        [HttpGet]
        public async Task<ActionResult<List<Games>>> GetGames()
        {
            return Ok(await _context.Games.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Games>> GetGameById(int id)
        {
            var game = await _context.Games.FindAsync(id);

            if(game is null)
                return NotFound();

            return Ok(game);
        }

        [HttpPost]
        public async Task<ActionResult<Games>> InsertGame(Games g)
        {
            if(g is null)
                return BadRequest();

            var game = new Games
            {
                Title = g.Title,
                Genre = g.Genre,
                ReleaseDate = g.ReleaseDate
            };

            await _context.Games.AddAsync(game);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetGameById), new { id = game.GameId }, game);
        }

        [HttpPatch("{id}")]
        public async Task<ActionResult> UpdateGames(int id, Games g)
        {
            var game = await _context.Games.FindAsync(id);
            if(game is null)
                return NotFound();

            game.Title = g.Title;
            game.Genre = g.Genre;
            game.ReleaseDate = g.ReleaseDate;
          
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteGame(int id)
        {
            var game = await _context.Games.FindAsync(id);
            if (game is null)
                return NotFound();

            _context.Games.Remove(game);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}

using GamesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GamesApi.Data
{
    public class GameDbContext(DbContextOptions<GameDbContext> options) : DbContext(options)
    {
        public DbSet<Games> Games => Set<Games>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Games>(
                //seeddata
                eb =>
                {
                    eb.HasData(
                        new Games
                        {
                            GameId = 1,
                            Title = "The Legend of Zelda: Breath of the Wild",
                            Genre = "Action-adventure",
                            ReleaseDate = new DateTime(2017, 3, 3)
                        },
                        new Games
                        {
                            GameId = 2,
                            Title = "God of War",
                            Genre = "Action-adventure",
                            ReleaseDate = new DateTime(2018, 4, 20)
                        },
                        new Games
                        {
                            GameId = 3,
                            Title = "Red Dead Redemption 2",
                            Genre = "Action-adventure",
                            ReleaseDate = new DateTime(2018, 10, 26)
                        }
                    );
                }
            );
        }
    }
}

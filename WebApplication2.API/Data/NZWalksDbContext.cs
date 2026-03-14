using Microsoft.EntityFrameworkCore;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Data
{
    public class NZWalksDbContext : DbContext
    {
        public NZWalksDbContext(DbContextOptions<NZWalksDbContext> dbContextOptions) : base(dbContextOptions)
        {

        }

        public DbSet<Difficulty> Difficulties { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Walk> Walks { get; set; }
        public DbSet<Image> Images { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Seed data for Difficulties
            var difficulties = new List<Difficulty>
            {
                new Difficulty { Id = Guid.Parse("3b24bfca-c619-4159-b14d-2ab8deefabc5"), Name = "Easy" },
                new Difficulty { Id = Guid.Parse("b34b4888-af21-482b-940b-407473ffdf04"), Name = "Medium" },
                new Difficulty { Id = Guid.Parse("d41e6581-8101-4c14-8162-8a6dad4e2202"), Name = "Hard" }
            };

            modelBuilder.Entity<Difficulty>().HasData(difficulties);

            var regions = new List<Region>
            {
                new Region { Id = Guid.Parse("3b24bfca-c619-4159-b14d-2ab8deefabc5"), Name = "asd", Code = "asda", RegionImageUrl = "image" },
                new Region { Id = Guid.Parse("b34b4888-af21-482b-940b-407473ffdf04"), Name = "dfdf", Code = "asddfga", RegionImageUrl = "imaasge" },
                new Region { Id = Guid.Parse("d41e6581-8101-4c14-8162-8a6dad4e2202"), Name = "Easdfgssy", Code = "asdasa", RegionImageUrl = "imaasge" },
            };

            modelBuilder.Entity<Region>().HasData(regions);


        }
    }
}

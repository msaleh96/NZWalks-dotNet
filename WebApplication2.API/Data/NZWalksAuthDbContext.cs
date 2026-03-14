using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace NZWalks.API.Data
{
    public class NZWalksAuthDbContext : IdentityDbContext
    {
        public NZWalksAuthDbContext(DbContextOptions<NZWalksAuthDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            var readerId = "1120d9f3-a3df-4c1d-a14e-9413532cd6c7";
            var writerId = "a6578d7b-5ca9-41f5-9648-558bfb7941fd";

            var roles = new List<IdentityRole>
            {
                new IdentityRole { Id = readerId, Name = "Reader", NormalizedName = "Reader".ToUpper() },
                new IdentityRole { Id = writerId, Name = "Writer", NormalizedName = "Writer".ToUpper() }
            };

            builder.Entity<IdentityRole>().HasData(roles);
        }
    }
}

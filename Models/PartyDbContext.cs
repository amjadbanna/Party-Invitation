using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PartyProject.Models;

namespace PartyProject.Models
{
    public class PartyDbContext : IdentityDbContext
    {
        public PartyDbContext(DbContextOptions<PartyDbContext> options) : base(options) { }

        public DbSet<Party> Parties { get; set; }
        public DbSet<Invitation> Invitations { get; set; }


    }
}

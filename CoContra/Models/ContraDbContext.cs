using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CovariantContravariant.Models;

public class ContraDbContext(DbContextOptions<ContraDbContext> options): IdentityDbContext<AppUser>(options)
{
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Entity> Entities { get; set; }
}
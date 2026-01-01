using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CoContra.Models;

public class ContraDbContext(DbContextOptions<ContraDbContext> options): IdentityDbContext<AppUser>(options)
{ 
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
                base.OnModelCreating(modelBuilder);
                
                modelBuilder.Entity<Book>().ToTable("Books");
                modelBuilder.Entity<Author>().ToTable("Authors");
                modelBuilder.Entity<Entity>().ToTable("Entities");

                modelBuilder.Entity<Book>()
                        .HasOne(b => b.Author)
                        .WithMany(a => a.Books)
                        .HasForeignKey(b => b.AuthorId)
                        .OnDelete(DeleteBehavior.Restrict); 
        }

}
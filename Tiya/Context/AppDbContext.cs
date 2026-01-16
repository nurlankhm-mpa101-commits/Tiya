using Microsoft.EntityFrameworkCore;
using Tiya.Models;

namespace Tiya.Context;


public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Event> Events { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Event>()
            .HasOne(e => e.Category)         
            .WithMany(c => c.Events)         
            .HasForeignKey(e => e.CategoryId) 
            .OnDelete(DeleteBehavior.Restrict); 

        
        modelBuilder.Entity<Event>()
            .Property(e => e.Title)
            .IsRequired()
            .HasMaxLength(150);
    }
}
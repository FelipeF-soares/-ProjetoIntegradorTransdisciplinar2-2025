using Microsoft.EntityFrameworkCore;
using SimpleInventory.Domain.Entities;

namespace SimpleInventory.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        
    }
    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasColumnType("decimal(18,2)");
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Cupcake Red Velvet Supreme", Quantity = 100, Price=new decimal(7.98), PhotoPath = "/images/NoImagemAvailable.png", Description = "Um clássico aveludado com massa vermelha macia e leve toque de cacau, coberto com creme cheese frosting suave e levemente adocicado." },
            new Product { Id = 2, Name = "Cupcake Choco-Crocante", Quantity = 50, Price=new decimal(8.99), PhotoPath = "/images/NoImagemAvailable.png", Description = "Massa de chocolate intenso com pedaços crocantes de avelã, recheado com ganache cremoso e finalizado com cobertura de chocolate meio amargo." },
            new Product { Id = 3, Name = "Cupcake Morango dos Sonhos", Quantity = 50, Price=new decimal(7.99), PhotoPath = "/images/NoImagemAvailable.png", Description = "Massa de baunilha com pedacinhos de morango fresco, recheio de geleia artesanal e cobertura de chantilly com calda de morango." }
            );
    }
}

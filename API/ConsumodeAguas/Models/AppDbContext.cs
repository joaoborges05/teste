using System;
using Microsoft.EntityFrameworkCore;


namespace ConsumodeAguas.Models;

public class AppDbContext : DbContext
{
    public DbSet<ConsumoAgua> ConsumoAguas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=Joao_Borges.db");
    }
}

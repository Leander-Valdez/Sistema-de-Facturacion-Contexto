using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using SistemaFacturacion.Data.Modelo;

namespace SistemaFacturacion.Data.Context;

public partial class SistemaFacturacionContext : DbContext
{
    public SistemaFacturacionContext()
    {
    }

    public SistemaFacturacionContext(DbContextOptions<SistemaFacturacionContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Factura> Facturas { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=FacturacionDB;Trusted_Connection=True;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

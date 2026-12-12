using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using RGMotors.Models;

namespace RGMotors.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Brida> Bridas { get; set; }

    public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<Compatibilidade> Compatibilidades { get; set; }

    public virtual DbSet<Cotizacione> Cotizaciones { get; set; }

    public virtual DbSet<DetallePedido> DetallePedidos { get; set; }

    public virtual DbSet<DetallePedidoComponente> DetallePedidoComponentes { get; set; }

    public virtual DbSet<Entrega> Entregas { get; set; }

    public virtual DbSet<Frame> Frames { get; set; }

    public virtual DbSet<Marca> Marcas { get; set; }

    public virtual DbSet<Motore> Motores { get; set; }

    public virtual DbSet<MovimientosInventario> MovimientosInventarios { get; set; }

    public virtual DbSet<Pago> Pagos { get; set; }

    public virtual DbSet<ParametrosComerciale> ParametrosComerciales { get; set; }

    public virtual DbSet<Pedido> Pedidos { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<TarifasEnvio> TarifasEnvios { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<VwCatalogo> VwCatalogos { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Brida>(entity =>
        {
            entity.HasKey(e => e.IdProducto).HasName("PK__Bridas__0988921098663E86");

            entity.Property(e => e.IdProducto).ValueGeneratedNever();
            entity.Property(e => e.Rodamiento).HasMaxLength(40);
            entity.Property(e => e.TipoBrida)
                .HasMaxLength(2)
                .IsUnicode(false);

            entity.HasOne(d => d.IdFrameNavigation).WithMany(p => p.Brida)
                .HasForeignKey(d => d.IdFrame)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Bridas__IdFrame__797309D9");

            entity.HasOne(d => d.IdProductoNavigation).WithOne(p => p.Brida)
                .HasForeignKey<Brida>(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Bridas__IdProduc__778AC167");
        });

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.IdCategoria).HasName("PK__Categori__A3C02A10759B41C7");

            entity.HasIndex(e => e.Nombre, "UQ__Categori__75E3EFCFEB6070DB").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<Compatibilidade>(entity =>
        {
            entity.HasKey(e => new { e.IdMotor, e.IdBrida }).HasName("PK__Compatib__98F72C394C03ED47");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.ReferenciaTecnica).HasMaxLength(500);

            entity.HasOne(d => d.IdBridaNavigation).WithMany(p => p.Compatibilidades)
                .HasForeignKey(d => d.IdBrida)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Compatibi__IdBri__7D439ABD");

            entity.HasOne(d => d.IdMotorNavigation).WithMany(p => p.Compatibilidades)
                .HasForeignKey(d => d.IdMotor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Compatibi__IdMot__7C4F7684");
        });

        modelBuilder.Entity<Cotizacione>(entity =>
        {
            entity.HasKey(e => e.IdCotizacion).HasName("PK__Cotizaci__9A6DA9EFFDB3F9FC");

            entity.Property(e => e.AdjuntoRuta).HasMaxLength(500);
            entity.Property(e => e.Correo).HasMaxLength(254);
            entity.Property(e => e.Estado)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasDefaultValue("PENDIENTE");
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.NombreComprador).HasMaxLength(150);
            entity.Property(e => e.Requerimiento).HasMaxLength(2000);
            entity.Property(e => e.Respuesta).HasMaxLength(2000);
            entity.Property(e => e.Telefono).HasMaxLength(30);

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.Cotizaciones)
                .HasForeignKey(d => d.IdProducto)
                .HasConstraintName("FK__Cotizacio__IdPro__367C1819");

            entity.HasOne(d => d.IdUsuarioAtencionNavigation).WithMany(p => p.Cotizaciones)
                .HasForeignKey(d => d.IdUsuarioAtencion)
                .HasConstraintName("FK__Cotizacio__IdUsu__395884C4");
        });

        modelBuilder.Entity<DetallePedido>(entity =>
        {
            entity.HasKey(e => e.IdDetalle).HasName("PK__DetalleP__E43646A5A9EAE515");

            entity.ToTable("DetallePedido");

            entity.HasIndex(e => e.IdPedido, "IX_DetallePedido_Pedido");

            entity.HasIndex(e => new { e.IdPedido, e.Linea }, "UQ__DetalleP__41AFABC18F8A5018").IsUnique();

            entity.Property(e => e.CodigoProducto).HasMaxLength(60);
            entity.Property(e => e.Frame).HasMaxLength(20);
            entity.Property(e => e.Hp)
                .HasColumnType("decimal(9, 3)")
                .HasColumnName("HP");
            entity.Property(e => e.ImportePen)
                .HasComputedColumnSql("(CONVERT([decimal](18,2),[Cantidad]*[PrecioUnitarioPEN]))", true)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ImportePEN");
            entity.Property(e => e.MonedaBase)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.NombreProducto).HasMaxLength(200);
            entity.Property(e => e.PrecioBase).HasColumnType("decimal(19, 8)");
            entity.Property(e => e.PrecioUnitarioPen)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("PrecioUnitarioPEN");

            entity.HasOne(d => d.IdPedidoNavigation).WithMany(p => p.DetallePedidos)
                .HasForeignKey(d => d.IdPedido)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DetallePe__IdPed__18EBB532");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.DetallePedidos)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DetallePe__IdPro__1AD3FDA4");
        });

        modelBuilder.Entity<DetallePedidoComponente>(entity =>
        {
            entity.HasKey(e => e.IdDetalle).HasName("PK__DetalleP__E43646A52BE43FEC");

            entity.Property(e => e.IdDetalle).ValueGeneratedNever();
            entity.Property(e => e.CodigoBrida).HasMaxLength(60);
            entity.Property(e => e.MonedaBase)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.PrecioBase).HasColumnType("decimal(19, 8)");
            entity.Property(e => e.PrecioUnitarioPen)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("PrecioUnitarioPEN");
            entity.Property(e => e.Rodamiento).HasMaxLength(40);
            entity.Property(e => e.TipoBrida)
                .HasMaxLength(2)
                .IsUnicode(false);

            entity.HasOne(d => d.IdBridaNavigation).WithMany(p => p.DetallePedidoComponentes)
                .HasForeignKey(d => d.IdBrida)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DetallePe__IdBri__22751F6C");

            entity.HasOne(d => d.IdDetalleNavigation).WithOne(p => p.DetallePedidoComponente)
                .HasForeignKey<DetallePedidoComponente>(d => d.IdDetalle)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DetallePe__IdDet__2180FB33");
        });

        modelBuilder.Entity<Entrega>(entity =>
        {
            entity.HasKey(e => e.IdPedido).HasName("PK__Entregas__9D335DC3F726E9B8");

            entity.Property(e => e.IdPedido).ValueGeneratedNever();
            entity.Property(e => e.Direccion).HasMaxLength(500);
            entity.Property(e => e.Modalidad)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TarifaPen)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("TarifaPEN");

            entity.HasOne(d => d.IdPedidoNavigation).WithOne(p => p.Entrega)
                .HasForeignKey<Entrega>(d => d.IdPedido)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Entregas__IdPedi__30C33EC3");
        });

        modelBuilder.Entity<Frame>(entity =>
        {
            entity.HasKey(e => e.IdFrame).HasName("PK__Frames__EE144CC9DC2987C6");

            entity.HasIndex(e => e.Codigo, "UQ__Frames__06370DAC09462429").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Codigo).HasMaxLength(20);
        });

        modelBuilder.Entity<Marca>(entity =>
        {
            entity.HasKey(e => e.IdMarca).HasName("PK__Marcas__4076A887F171D608");

            entity.HasIndex(e => e.Nombre, "UQ__Marcas__75E3EFCFDE4217CB").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<Motore>(entity =>
        {
            entity.HasKey(e => e.IdProducto).HasName("PK__Motores__098892105E6FC918");

            entity.HasIndex(e => new { e.Polos, e.Hp, e.IdFrame }, "IX_Motores_PolosHP");

            entity.Property(e => e.IdProducto).ValueGeneratedNever();
            entity.Property(e => e.Hp)
                .HasColumnType("decimal(9, 3)")
                .HasColumnName("HP");
            entity.Property(e => e.Linea)
                .HasMaxLength(40)
                .HasDefaultValue("W22-IE2");

            entity.HasOne(d => d.IdFrameNavigation).WithMany(p => p.Motores)
                .HasForeignKey(d => d.IdFrame)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Motores__IdFrame__74AE54BC");

            entity.HasOne(d => d.IdProductoNavigation).WithOne(p => p.Motore)
                .HasForeignKey<Motore>(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Motores__IdProdu__70DDC3D8");
        });

        modelBuilder.Entity<MovimientosInventario>(entity =>
        {
            entity.HasKey(e => e.IdMovimiento).HasName("PK__Movimien__881A6AE08435E27D");

            entity.ToTable("MovimientosInventario");

            entity.Property(e => e.Fecha).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Motivo).HasMaxLength(300);
            entity.Property(e => e.Tipo)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.IdPedidoNavigation).WithMany(p => p.MovimientosInventarios)
                .HasForeignKey(d => d.IdPedido)
                .HasConstraintName("FK__Movimient__IdPed__3E1D39E1");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.MovimientosInventarios)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Movimient__IdPro__3D2915A8");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.MovimientosInventarios)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Movimient__IdUsu__3F115E1A");
        });

        modelBuilder.Entity<Pago>(entity =>
        {
            entity.HasKey(e => e.IdPago).HasName("PK__Pagos__FC851A3AE63C21D7");

            entity.HasIndex(e => e.IdPedido, "UQ__Pagos__9D335DC2F766071A").IsUnique();

            entity.Property(e => e.ComprobanteRuta).HasMaxLength(500);
            entity.Property(e => e.Estado)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasDefaultValue("PENDIENTE");
            entity.Property(e => e.Medio)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.NumeroOperacion).HasMaxLength(100);

            entity.HasOne(d => d.IdPedidoNavigation).WithOne(p => p.Pago)
                .HasForeignKey<Pago>(d => d.IdPedido)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Pagos__IdPedido__2A164134");

            entity.HasOne(d => d.IdUsuarioRevisionNavigation).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.IdUsuarioRevision)
                .HasConstraintName("FK__Pagos__IdUsuario__2DE6D218");
        });

        modelBuilder.Entity<ParametrosComerciale>(entity =>
        {
            entity.HasKey(e => e.IdParametro).HasName("PK__Parametr__37B016F43D094308");

            entity.Property(e => e.IdParametro).ValueGeneratedNever();
            entity.Property(e => e.FechaActualizacion).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Igv)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("IGV");
            entity.Property(e => e.MargenComercial).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.TipoCambio).HasColumnType("decimal(9, 4)");
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasKey(e => e.IdPedido).HasName("PK__Pedidos__9D335DC3262B0503");

            entity.HasIndex(e => new { e.Estado, e.FechaRegistro }, "IX_Pedidos_EstadoFecha").IsDescending(false, true);

            entity.Property(e => e.Correo).HasMaxLength(254);
            entity.Property(e => e.Documento).HasMaxLength(20);
            entity.Property(e => e.EnvioPen)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EnvioPEN");
            entity.Property(e => e.Estado)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("PENDIENTE");
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Igv)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("IGV");
            entity.Property(e => e.MargenComercial).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.NombreComprador).HasMaxLength(150);
            entity.Property(e => e.Observaciones).HasMaxLength(1000);
            entity.Property(e => e.SubtotalPen)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("SubtotalPEN");
            entity.Property(e => e.Telefono).HasMaxLength(30);
            entity.Property(e => e.TipoCambio).HasColumnType("decimal(9, 4)");
            entity.Property(e => e.TotalPen)
                .HasComputedColumnSql("([SubtotalPEN]+[EnvioPEN])", true)
                .HasColumnType("decimal(19, 2)")
                .HasColumnName("TotalPEN");

            entity.HasOne(d => d.IdUsuarioConfirmacionNavigation).WithMany(p => p.Pedidos)
                .HasForeignKey(d => d.IdUsuarioConfirmacion)
                .HasConstraintName("FK__Pedidos__IdUsuar__151B244E");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.IdProducto).HasName("PK__Producto__098892108AB336AC");

            entity.HasIndex(e => e.Codigo, "UQ__Producto__06370DAC6D715E2A").IsUnique();

            entity.HasIndex(e => e.CodigoMaterial, "UX_Productos_Material")
                .IsUnique()
                .HasFilter("([CodigoMaterial] IS NOT NULL)");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Codigo).HasMaxLength(60);
            entity.Property(e => e.CodigoMaterial).HasMaxLength(40);
            entity.Property(e => e.Descripcion).HasMaxLength(1000);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.ImagenUrl).HasMaxLength(500);
            entity.Property(e => e.MonedaBase)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("USD")
                .IsFixedLength();
            entity.Property(e => e.Nombre).HasMaxLength(200);
            entity.Property(e => e.PrecioBase).HasColumnType("decimal(19, 8)");
            entity.Property(e => e.Tipo)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.IdCategoriaNavigation).WithMany(p => p.Productos)
                .HasForeignKey(d => d.IdCategoria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Productos__IdCat__656C112C");

            entity.HasOne(d => d.IdMarcaNavigation).WithMany(p => p.Productos)
                .HasForeignKey(d => d.IdMarca)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Productos__IdMar__66603565");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.IdRol).HasName("PK__Roles__2A49584C73BBC72C");

            entity.HasIndex(e => e.Nombre, "UQ__Roles__75E3EFCF187437E9").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(30);
        });

        modelBuilder.Entity<TarifasEnvio>(entity =>
        {
            entity.HasKey(e => e.IdFrame).HasName("PK__TarifasE__EE144CC993ED9669");

            entity.ToTable("TarifasEnvio");

            entity.Property(e => e.IdFrame).ValueGeneratedNever();
            entity.Property(e => e.TarifaPen)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("TarifaPEN");

            entity.HasOne(d => d.IdFrameNavigation).WithOne(p => p.TarifasEnvio)
                .HasForeignKey<TarifasEnvio>(d => d.IdFrame)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TarifasEn__IdFra__5FB337D6");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuarios__5B65BF973B3657C2");

            entity.HasIndex(e => e.Correo, "UQ__Usuarios__60695A19CC414E02").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Correo).HasMaxLength(254);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Nombres).HasMaxLength(150);
            entity.Property(e => e.PasswordHash).HasMaxLength(500);

            entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.IdRol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Usuarios__IdRol__06CD04F7");
        });

        modelBuilder.Entity<VwCatalogo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vwCatalogo");

            entity.Property(e => e.Categoria).HasMaxLength(100);
            entity.Property(e => e.Codigo).HasMaxLength(60);
            entity.Property(e => e.CodigoMaterial).HasMaxLength(40);
            entity.Property(e => e.Descripcion).HasMaxLength(1000);
            entity.Property(e => e.Frame).HasMaxLength(20);
            entity.Property(e => e.Hp)
                .HasColumnType("decimal(9, 3)")
                .HasColumnName("HP");
            entity.Property(e => e.ImagenUrl).HasMaxLength(500);
            entity.Property(e => e.Marca).HasMaxLength(100);
            entity.Property(e => e.MonedaBase)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Nombre).HasMaxLength(200);
            entity.Property(e => e.PrecioBase).HasColumnType("decimal(19, 8)");
            entity.Property(e => e.PrecioVentaPen)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("PrecioVentaPEN");
            entity.Property(e => e.Rodamiento).HasMaxLength(40);
            entity.Property(e => e.TarifaEnvioPen)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("TarifaEnvioPEN");
            entity.Property(e => e.Tipo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TipoBrida)
                .HasMaxLength(2)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

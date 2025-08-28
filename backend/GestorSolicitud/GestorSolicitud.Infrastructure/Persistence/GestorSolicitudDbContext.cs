using GestorSolicitud.Domain.Entities;
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GestorSolicitud.Infrastructure.Persistence;

public partial class GestorSolicitudDbContext : DbContext
{
    public GestorSolicitudDbContext()
    {
    }

    public GestorSolicitudDbContext(DbContextOptions<GestorSolicitudDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Solicitud> Solicitudes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__m_usuari__4E3E04ADB0D1833D");

            entity.ToTable("m_usuario");

            entity.HasIndex(e => e.DescNombreUsuario, "UQ__m_usuari__0A8CB048B7143E16").IsUnique();

            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.DescContrasenia)
                .IsUnicode(false)
                .HasColumnName("desc_contrasenia");
            entity.Property(e => e.DescNombreUsuario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("desc_nombre_usuario");
        });

        modelBuilder.Entity<Solicitud>(entity =>
        {
            entity.HasKey(e => e.IdSolicitud).HasName("PK__t_solici__5C0C31F3B27105DE");

            entity.ToTable("t_solicitud", tb => tb.UseSqlOutputClause(false));

            entity.Property(e => e.IdSolicitud).HasColumnName("id_solicitud");
            entity.Property(e => e.CodSolicitud)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("cod_solicitud")
                .ValueGeneratedOnAdd();
            entity.Property(e => e.DescDetalle)
                .IsUnicode(false)
                .HasColumnName("desc_detalle");
            entity.Property(e => e.DescMotivoEliminacion)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("desc_motivo_eliminacion");
            entity.Property(e => e.FecEliminacion)
                .HasColumnType("datetime")
                .HasColumnName("fec_eliminacion");
            entity.Property(e => e.FecModificacion)
                .HasColumnType("datetime")
                .HasColumnName("fec_modificacion");
            entity.Property(e => e.FecRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fec_registro");
            entity.Property(e => e.FlgEstado)
            .HasColumnName("flg_estado")
            .HasDefaultValueSql("1");
            entity.Property(e => e.FlgModificado).HasColumnName("flg_modificado");
            entity.Property(e => e.IdUsuarioEliminacion).HasColumnName("id_usuario_eliminacion");
            entity.Property(e => e.IdUsuarioRegistro).HasColumnName("id_usuario_registro");

            entity.HasOne(d => d.IdUsuarioEliminacionNavigation).WithMany(p => p.TSolicitudIdUsuarioEliminacionNavigations)
                .HasForeignKey(d => d.IdUsuarioEliminacion)
                .HasConstraintName("fk_m_usuario_t_solicitud_id_usuario_eliminacion");

            entity.HasOne(d => d.IdUsuarioRegistroNavigation).WithMany(p => p.TSolicitudIdUsuarioRegistroNavigations)
                .HasForeignKey(d => d.IdUsuarioRegistro)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_m_usuario_t_solicitud_id_usuario_registro");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

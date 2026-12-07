using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace HitelesitesIdentity.Models;

public partial class HitelesitContext : DbContext
{
    public HitelesitContext()
    {
    }

    public HitelesitContext(DbContextOptions<HitelesitContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Befizete> Befizetes { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Userrole> Userroles { get; set; }

  

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Befizete>(entity =>
        {
            entity.HasKey(e => e.Sorszam).HasName("PRIMARY");

            entity.ToTable("befizetes");

            entity.Property(e => e.Sorszam).HasColumnType("int(11)");
            entity.Property(e => e.Nev).HasMaxLength(128);
            entity.Property(e => e.Osszeg).HasColumnType("int(11)");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("role");

            entity.HasIndex(e => e.Megnevezes, "Megnevezes").IsUnique();

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.Leiras)
                .HasMaxLength(255)
                .HasDefaultValueSql("'NULL'");
            entity.Property(e => e.Megnevezes).HasMaxLength(32);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("user");

            entity.HasIndex(e => e.Email, "Email").IsUnique();

            entity.HasIndex(e => e.LoginName, "LoginName").IsUnique();

            entity.HasIndex(e => e.Permission, "Permission");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.Address).HasMaxLength(256);
            entity.Property(e => e.Hash).HasMaxLength(255);
            entity.Property(e => e.Image).HasMaxLength(255);
            entity.Property(e => e.LoginName).HasMaxLength(64);
            entity.Property(e => e.Name).HasMaxLength(64);
            entity.Property(e => e.Permission).HasColumnType("int(11)");
            entity.Property(e => e.Phone)
                .HasMaxLength(32)
                .HasDefaultValueSql("'NULL'");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'''pending'''")
                .HasColumnType("enum('pending','active','suspended','banned')");
        });

        modelBuilder.Entity<Userrole>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("userrole");

            entity.HasIndex(e => e.RoleId, "RoleId");

            entity.HasIndex(e => e.UserId, "UserId");

            entity.Property(e => e.Kezdet)
                .HasDefaultValueSql("'current_timestamp()'")
                .HasColumnType("timestamp");
            entity.Property(e => e.RoleId).HasColumnType("int(11)");
            entity.Property(e => e.UserId).HasColumnType("int(11)");

            entity.HasOne(d => d.Role).WithMany()
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("userrole_ibfk_1");

            entity.HasOne(d => d.User).WithMany()
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("userrole_ibfk_2");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

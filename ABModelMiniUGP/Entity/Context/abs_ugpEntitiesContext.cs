using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using AB.ModelMini.UGP.Entity.Models;

#nullable disable

namespace AB.ModelMini.UGP.Entity.Context
{
    public partial class abs_ugpEntitiesContext : DbContext
    {
        public abs_ugpEntitiesContext()
        {
        }

        public abs_ugpEntitiesContext(DbContextOptions<abs_ugpEntitiesContext> options)
            : base(options)
        {
        }

        public virtual DbSet<ugp_applications> ugp_applications { get; set; }
        public virtual DbSet<ugp_groups> ugp_groups { get; set; }
        public virtual DbSet<ugp_groups2groups> ugp_groups2groups { get; set; }
        public virtual DbSet<ugp_modules> ugp_modules { get; set; }
        public virtual DbSet<ugp_permissions> ugp_permissions { get; set; }
        public virtual DbSet<ugp_permissionsmembers> ugp_permissionsmembers { get; set; }
        public virtual DbSet<ugp_users> ugp_users { get; set; }
        public virtual DbSet<ugp_users2groups> ugp_users2groups { get; set; }
        public virtual DbSet<ugp_usersextraattributes> ugp_usersextraattributes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(System.Configuration.ConfigurationManager.AppSettings["abs_ugpEntitiesConnectionString"]);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ugp_applications>(entity =>
            {
                entity.HasKey(e => e.applications_id);

                entity.Property(e => e.applications_name)
                    .IsRequired()
                    .HasMaxLength(128)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<ugp_groups>(entity =>
            {
                entity.HasKey(e => e.groups_id);

                entity.HasIndex(e => e.groups_name)
                #if NETFRAMEWORK
                    .HasName("IDX_ugp_groups_name")
                #else
                    .HasDatabaseName("IDX_ugp_groups_name")
                #endif
                    
                    .IsUnique();

                entity.Property(e => e.groups_name)
                    .IsRequired()
                    .HasMaxLength(128)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<ugp_groups2groups>(entity =>
            {
                entity.HasKey(e => new { e.groups_id, e.groups_id_members });

                entity.Property(e => e.groups2groups_logusername)
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.HasOne(d => d.groups)
                    .WithMany(p => p.ugp_groups2groupsgroups)
                    .HasForeignKey(d => d.groups_id)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ugp_groups2groups_ugp_groups");

                entity.HasOne(d => d.groups_id_membersNavigation)
                    .WithMany(p => p.ugp_groups2groupsgroups_id_membersNavigation)
                    .HasForeignKey(d => d.groups_id_members)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ugp_groups2groups_ugp_groups1");
            });

            modelBuilder.Entity<ugp_modules>(entity =>
            {
                entity.HasKey(e => e.modules_id);

                entity.Property(e => e.modules_name)
                    .IsRequired()
                    .HasMaxLength(128)
                    .IsUnicode(false);

                entity.HasOne(d => d.applications)
                    .WithMany(p => p.ugp_modules)
                    .HasForeignKey(d => d.applications_id)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ugp_modules_ugp_applications");
            });

            modelBuilder.Entity<ugp_permissions>(entity =>
            {
                entity.HasKey(e => e.permissions_id);

                entity.Property(e => e.permissions_description).HasColumnType("text");

                entity.Property(e => e.permissions_name)
                    .IsRequired()
                    .HasMaxLength(128)
                    .IsUnicode(false);

                entity.HasOne(d => d.modules)
                    .WithMany(p => p.ugp_permissions)
                    .HasForeignKey(d => d.modules_id)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ugp_permissions_ugp_modules");
            });

            modelBuilder.Entity<ugp_permissionsmembers>(entity =>
            {
                entity.HasKey(e => e.permissionsmembers_id);

                entity.Property(e => e.permissionsmembers_allowdeny).HasDefaultValueSql("((1))");

                entity.Property(e => e.permissionsmembers_logusername)
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.permissionsmembers_notes).HasColumnType("text");

                entity.HasOne(d => d.groups)
                    .WithMany(p => p.ugp_permissionsmembers)
                    .HasForeignKey(d => d.groups_id)
                    .HasConstraintName("FK_ugp_permissionsmembers_ugp_groups");

                entity.HasOne(d => d.permissions)
                    .WithMany(p => p.ugp_permissionsmembers)
                    .HasForeignKey(d => d.permissions_id)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ugp_permissionsmembers_ugp_permissions");

                entity.HasOne(d => d.users)
                    .WithMany(p => p.ugp_permissionsmembers)
                    .HasForeignKey(d => d.users_id)
                    .HasConstraintName("FK_ugp_permissionsmembers_ugp_users");
            });

            modelBuilder.Entity<ugp_users>(entity =>
            {
                entity.HasKey(e => e.users_id);

                entity.HasIndex(e => e.users_username)
                #if NETFRAMEWORK
                    .HasName("IDX_ugp_users_usersname")
                #else
                    .HasDatabaseName("IDX_ugp_users_usersname")
                #endif
                    
                    .IsUnique();

                entity.Property(e => e.users_displayname)
                    .IsRequired()
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.users_username)
                    .IsRequired()
                    .HasMaxLength(64)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<ugp_users2groups>(entity =>
            {
                entity.HasKey(e => new { e.users_id, e.groups_id });

                entity.Property(e => e.users2groups_logusername)
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.HasOne(d => d.groups)
                    .WithMany(p => p.ugp_users2groups)
                    .HasForeignKey(d => d.groups_id)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ugp_users2groups_ugp_groups");

                entity.HasOne(d => d.users)
                    .WithMany(p => p.ugp_users2groups)
                    .HasForeignKey(d => d.users_id)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ugp_users2groups_ugp_users");
            });

            modelBuilder.Entity<ugp_usersextraattributes>(entity =>
            {
                entity.HasKey(e => e.usersextraattributes_id);

                entity.Property(e => e.usersextraattributes_key)
                    .IsRequired()
                    .HasMaxLength(128)
                    .IsUnicode(false);

                entity.Property(e => e.usersextraattributes_value)
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.HasOne(d => d.users)
                    .WithMany(p => p.ugp_usersextraattributes)
                    .HasForeignKey(d => d.users_id)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ugp_usersextraattributes_ugp_users");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}

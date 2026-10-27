#if !NETFRAMEWORK
using Microsoft.EntityFrameworkCore;
using System.Configuration;

namespace AB.ModelMini.UGP.Entity
{
    public class DataClasses_ugpDataContext : DbContext
    {
        private readonly string _connectionString;

        public DataClasses_ugpDataContext()
        {
        }

        public DataClasses_ugpDataContext(string connectionString)
        {
            _connectionString = connectionString;
        }

        public DataClasses_ugpDataContext(DbContextOptions<DataClasses_ugpDataContext> options)
            : base(options)
        {
        }

        public virtual DbSet<ugp_application> ugp_applications { get; set; }
        public virtual DbSet<ugp_usersextraattribute> ugp_usersextraattributes { get; set; }
        public virtual DbSet<ugp_group> ugp_groups { get; set; }
        public virtual DbSet<ugp_groups2group> ugp_groups2groups { get; set; }
        public virtual DbSet<ugp_module> ugp_modules { get; set; }
        public virtual DbSet<ugp_permission> ugp_permissions { get; set; }
        public virtual DbSet<ugp_permissionsmember> ugp_permissionsmembers { get; set; }
        public virtual DbSet<ugp_user> ugp_users { get; set; }
        public virtual DbSet<ugp_users2group> ugp_users2groups { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var configuredConnectionString = ConfigurationManager.ConnectionStrings["abs_ugpConnectionString"]?.ConnectionString
                    ?? ConfigurationManager.AppSettings["abs_ugpConnectionString"];
                optionsBuilder.UseSqlServer(_connectionString ?? configuredConnectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ugp_application>(entity =>
            {
                entity.ToTable("ugp_applications", "dbo");
                entity.HasKey(e => e.applications_id);
                entity.Property(e => e.applications_id).ValueGeneratedOnAdd();
                entity.Property(e => e.applications_name).HasMaxLength(128).IsUnicode(false).IsRequired();
            });

            modelBuilder.Entity<ugp_usersextraattribute>(entity =>
            {
                entity.ToTable("ugp_usersextraattributes", "dbo");
                entity.HasKey(e => e.usersextraattributes_id);
                entity.Property(e => e.usersextraattributes_id).ValueGeneratedOnAdd();
                entity.Property(e => e.usersextraattributes_key).HasMaxLength(128).IsUnicode(false).IsRequired();
                entity.Property(e => e.usersextraattributes_value).HasMaxLength(256).IsUnicode(false);
                entity.HasOne(e => e.ugp_user)
                    .WithMany(e => e.ugp_usersextraattributes)
                    .HasForeignKey(e => e.users_id)
                    .OnDelete(DeleteBehavior.ClientSetNull);
            });

            modelBuilder.Entity<ugp_group>(entity =>
            {
                entity.ToTable("ugp_groups", "dbo");
                entity.HasKey(e => e.groups_id);
                entity.Property(e => e.groups_id).ValueGeneratedOnAdd();
                entity.Property(e => e.groups_name).HasMaxLength(128).IsUnicode(false).IsRequired();
            });

            modelBuilder.Entity<ugp_groups2group>(entity =>
            {
                entity.ToTable("ugp_groups2groups", "dbo");
                entity.HasKey(e => new { e.groups_id, e.groups_id_members });
                entity.Property(e => e.groups2groups_logusername).HasMaxLength(256).IsUnicode(false);
                entity.HasOne(e => e.ugp_group)
                    .WithMany(e => e.ugp_groups2groups)
                    .HasForeignKey(e => e.groups_id)
                    .OnDelete(DeleteBehavior.ClientSetNull);
                entity.HasOne(e => e.ugp_group1)
                    .WithMany(e => e.ugp_groups2groups1)
                    .HasForeignKey(e => e.groups_id_members)
                    .OnDelete(DeleteBehavior.ClientSetNull);
            });

            modelBuilder.Entity<ugp_module>(entity =>
            {
                entity.ToTable("ugp_modules", "dbo");
                entity.HasKey(e => e.modules_id);
                entity.Property(e => e.modules_id).ValueGeneratedOnAdd();
                entity.Property(e => e.modules_name).HasMaxLength(128).IsUnicode(false).IsRequired();
                entity.HasOne(e => e.ugp_application)
                    .WithMany(e => e.ugp_modules)
                    .HasForeignKey(e => e.applications_id)
                    .OnDelete(DeleteBehavior.ClientSetNull);
            });

            modelBuilder.Entity<ugp_permission>(entity =>
            {
                entity.ToTable("ugp_permissions", "dbo");
                entity.HasKey(e => e.permissions_id);
                entity.Property(e => e.permissions_id).ValueGeneratedOnAdd();
                entity.Property(e => e.permissions_name).HasMaxLength(128).IsUnicode(false).IsRequired();
                entity.Property(e => e.permissions_description).HasColumnType("text");
                entity.HasOne(e => e.ugp_module)
                    .WithMany(e => e.ugp_permissions)
                    .HasForeignKey(e => e.modules_id)
                    .OnDelete(DeleteBehavior.ClientSetNull);
            });

            modelBuilder.Entity<ugp_permissionsmember>(entity =>
            {
                entity.ToTable("ugp_permissionsmembers", "dbo");
                entity.HasKey(e => e.permissionsmembers_id);
                entity.Property(e => e.permissionsmembers_id).ValueGeneratedOnAdd();
                entity.Property(e => e.permissionsmembers_allowdeny).HasColumnType("tinyint");
                entity.Property(e => e.permissionsmembers_notes).HasColumnType("text");
                entity.Property(e => e.permissionsmembers_logusername).HasMaxLength(256).IsUnicode(false);
                entity.HasOne(e => e.ugp_group)
                    .WithMany(e => e.ugp_permissionsmembers)
                    .HasForeignKey(e => e.groups_id)
                    .OnDelete(DeleteBehavior.ClientSetNull);
                entity.HasOne(e => e.ugp_permission)
                    .WithMany(e => e.ugp_permissionsmembers)
                    .HasForeignKey(e => e.permissions_id)
                    .OnDelete(DeleteBehavior.ClientSetNull);
                entity.HasOne(e => e.ugp_user)
                    .WithMany(e => e.ugp_permissionsmembers)
                    .HasForeignKey(e => e.users_id)
                    .OnDelete(DeleteBehavior.ClientSetNull);
            });

            modelBuilder.Entity<ugp_user>(entity =>
            {
                entity.ToTable("ugp_users", "dbo");
                entity.HasKey(e => e.users_id);
                entity.Property(e => e.users_id).ValueGeneratedOnAdd();
                entity.Property(e => e.users_username).HasMaxLength(64).IsUnicode(false).IsRequired();
                entity.Property(e => e.users_displayname).HasMaxLength(256).IsUnicode(false).IsRequired();
            });

            modelBuilder.Entity<ugp_users2group>(entity =>
            {
                entity.ToTable("ugp_users2groups", "dbo");
                entity.HasKey(e => new { e.users_id, e.groups_id });
                entity.Property(e => e.users2groups_logusername).HasMaxLength(256).IsUnicode(false);
                entity.HasOne(e => e.ugp_group)
                    .WithMany(e => e.ugp_users2groups)
                    .HasForeignKey(e => e.groups_id)
                    .OnDelete(DeleteBehavior.ClientSetNull);
                entity.HasOne(e => e.ugp_user)
                    .WithMany(e => e.ugp_users2groups)
                    .HasForeignKey(e => e.users_id)
                    .OnDelete(DeleteBehavior.ClientSetNull);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
#endif

using System.Data.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using AB.ModelMini.UGP.Entity.Models;

namespace AB.ModelMini.UGP.Entity.Context
{
    public class abs_ugpEntitiesContext : DbContext
    {
        public abs_ugpEntitiesContext() : base("name=abs_ugpEntitiesContext")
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

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ugp_applications>().ToTable("ugp_applications").HasKey(e => e.applications_id);
            modelBuilder.Entity<ugp_applications>().Property(e => e.applications_id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            modelBuilder.Entity<ugp_applications>().Property(e => e.applications_name).IsRequired().HasMaxLength(128).IsUnicode(false);

            modelBuilder.Entity<ugp_groups>().ToTable("ugp_groups").HasKey(e => e.groups_id);
            modelBuilder.Entity<ugp_groups>().Property(e => e.groups_id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            modelBuilder.Entity<ugp_groups>().Property(e => e.groups_name).IsRequired().HasMaxLength(128).IsUnicode(false);

            modelBuilder.Entity<ugp_groups2groups>().ToTable("ugp_groups2groups").HasKey(e => new { e.groups_id, e.groups_id_members });
            modelBuilder.Entity<ugp_groups2groups>().Property(e => e.groups2groups_logusername).HasMaxLength(256).IsUnicode(false);
            modelBuilder.Entity<ugp_groups2groups>().HasRequired(e => e.groups).WithMany(e => e.ugp_groups2groupsgroups).HasForeignKey(e => e.groups_id).WillCascadeOnDelete(false);
            modelBuilder.Entity<ugp_groups2groups>().HasRequired(e => e.groups_id_membersNavigation).WithMany(e => e.ugp_groups2groupsgroups_id_membersNavigation).HasForeignKey(e => e.groups_id_members).WillCascadeOnDelete(false);

            modelBuilder.Entity<ugp_modules>().ToTable("ugp_modules").HasKey(e => e.modules_id);
            modelBuilder.Entity<ugp_modules>().Property(e => e.modules_id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            modelBuilder.Entity<ugp_modules>().Property(e => e.modules_name).IsRequired().HasMaxLength(128).IsUnicode(false);
            modelBuilder.Entity<ugp_modules>().HasRequired(e => e.applications).WithMany(e => e.ugp_modules).HasForeignKey(e => e.applications_id).WillCascadeOnDelete(false);

            modelBuilder.Entity<ugp_permissions>().ToTable("ugp_permissions").HasKey(e => e.permissions_id);
            modelBuilder.Entity<ugp_permissions>().Property(e => e.permissions_id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            modelBuilder.Entity<ugp_permissions>().Property(e => e.permissions_name).IsRequired().HasMaxLength(128).IsUnicode(false);
            modelBuilder.Entity<ugp_permissions>().Property(e => e.permissions_description).HasColumnType("text");
            modelBuilder.Entity<ugp_permissions>().HasRequired(e => e.modules).WithMany(e => e.ugp_permissions).HasForeignKey(e => e.modules_id).WillCascadeOnDelete(false);

            modelBuilder.Entity<ugp_permissionsmembers>().ToTable("ugp_permissionsmembers").HasKey(e => e.permissionsmembers_id);
            modelBuilder.Entity<ugp_permissionsmembers>().Property(e => e.permissionsmembers_id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            modelBuilder.Entity<ugp_permissionsmembers>().Property(e => e.permissionsmembers_allowdeny).HasColumnType("tinyint");
            modelBuilder.Entity<ugp_permissionsmembers>().Property(e => e.permissionsmembers_notes).HasColumnType("text");
            modelBuilder.Entity<ugp_permissionsmembers>().Property(e => e.permissionsmembers_logusername).HasMaxLength(256).IsUnicode(false);
            modelBuilder.Entity<ugp_permissionsmembers>().HasRequired(e => e.permissions).WithMany(e => e.ugp_permissionsmembers).HasForeignKey(e => e.permissions_id).WillCascadeOnDelete(false);
            modelBuilder.Entity<ugp_permissionsmembers>().HasOptional(e => e.groups).WithMany(e => e.ugp_permissionsmembers).HasForeignKey(e => e.groups_id).WillCascadeOnDelete(false);
            modelBuilder.Entity<ugp_permissionsmembers>().HasOptional(e => e.users).WithMany(e => e.ugp_permissionsmembers).HasForeignKey(e => e.users_id).WillCascadeOnDelete(false);

            modelBuilder.Entity<ugp_users>().ToTable("ugp_users").HasKey(e => e.users_id);
            modelBuilder.Entity<ugp_users>().Property(e => e.users_id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            modelBuilder.Entity<ugp_users>().Property(e => e.users_username).IsRequired().HasMaxLength(64).IsUnicode(false);
            modelBuilder.Entity<ugp_users>().Property(e => e.users_displayname).IsRequired().HasMaxLength(256).IsUnicode(false);

            modelBuilder.Entity<ugp_users2groups>().ToTable("ugp_users2groups").HasKey(e => new { e.users_id, e.groups_id });
            modelBuilder.Entity<ugp_users2groups>().Property(e => e.users2groups_logusername).HasMaxLength(256).IsUnicode(false);
            modelBuilder.Entity<ugp_users2groups>().HasRequired(e => e.groups).WithMany(e => e.ugp_users2groups).HasForeignKey(e => e.groups_id).WillCascadeOnDelete(false);
            modelBuilder.Entity<ugp_users2groups>().HasRequired(e => e.users).WithMany(e => e.ugp_users2groups).HasForeignKey(e => e.users_id).WillCascadeOnDelete(false);

            modelBuilder.Entity<ugp_usersextraattributes>().ToTable("ugp_usersextraattributes").HasKey(e => e.usersextraattributes_id);
            modelBuilder.Entity<ugp_usersextraattributes>().Property(e => e.usersextraattributes_id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            modelBuilder.Entity<ugp_usersextraattributes>().Property(e => e.usersextraattributes_key).IsRequired().HasMaxLength(128).IsUnicode(false);
            modelBuilder.Entity<ugp_usersextraattributes>().Property(e => e.usersextraattributes_value).HasMaxLength(256).IsUnicode(false);
            modelBuilder.Entity<ugp_usersextraattributes>().HasRequired(e => e.users).WithMany(e => e.ugp_usersextraattributes).HasForeignKey(e => e.users_id).WillCascadeOnDelete(false);

            base.OnModelCreating(modelBuilder);
        }
    }
}

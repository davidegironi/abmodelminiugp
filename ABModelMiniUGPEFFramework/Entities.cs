using System.Collections.Generic;

namespace AB.ModelMini.UGP.Entity.Models
{
    public class ugp_applications
    {
        public ugp_applications() { ugp_modules = new HashSet<ugp_modules>(); }
        public int applications_id { get; set; }
        public string applications_name { get; set; }
        public virtual ICollection<ugp_modules> ugp_modules { get; set; }
    }

    public class ugp_groups
    {
        public ugp_groups()
        {
            ugp_groups2groupsgroups = new HashSet<ugp_groups2groups>();
            ugp_groups2groupsgroups_id_membersNavigation = new HashSet<ugp_groups2groups>();
            ugp_permissionsmembers = new HashSet<ugp_permissionsmembers>();
            ugp_users2groups = new HashSet<ugp_users2groups>();
        }
        public int groups_id { get; set; }
        public string groups_name { get; set; }
        public virtual ICollection<ugp_groups2groups> ugp_groups2groupsgroups { get; set; }
        public virtual ICollection<ugp_groups2groups> ugp_groups2groupsgroups_id_membersNavigation { get; set; }
        public virtual ICollection<ugp_permissionsmembers> ugp_permissionsmembers { get; set; }
        public virtual ICollection<ugp_users2groups> ugp_users2groups { get; set; }
    }

    public class ugp_groups2groups
    {
        public int groups_id { get; set; }
        public int groups_id_members { get; set; }
        public string groups2groups_logusername { get; set; }
        public virtual ugp_groups groups { get; set; }
        public virtual ugp_groups groups_id_membersNavigation { get; set; }
    }

    public class ugp_modules
    {
        public ugp_modules() { ugp_permissions = new HashSet<ugp_permissions>(); }
        public int modules_id { get; set; }
        public int applications_id { get; set; }
        public string modules_name { get; set; }
        public virtual ugp_applications applications { get; set; }
        public virtual ICollection<ugp_permissions> ugp_permissions { get; set; }
    }

    public class ugp_permissions
    {
        public ugp_permissions() { ugp_permissionsmembers = new HashSet<ugp_permissionsmembers>(); }
        public int permissions_id { get; set; }
        public int modules_id { get; set; }
        public string permissions_name { get; set; }
        public string permissions_description { get; set; }
        public virtual ugp_modules modules { get; set; }
        public virtual ICollection<ugp_permissionsmembers> ugp_permissionsmembers { get; set; }
    }

    public class ugp_permissionsmembers
    {
        public int permissionsmembers_id { get; set; }
        public int permissions_id { get; set; }
        public int? users_id { get; set; }
        public int? groups_id { get; set; }
        public byte permissionsmembers_allowdeny { get; set; }
        public string permissionsmembers_notes { get; set; }
        public string permissionsmembers_logusername { get; set; }
        public virtual ugp_groups groups { get; set; }
        public virtual ugp_permissions permissions { get; set; }
        public virtual ugp_users users { get; set; }
    }

    public class ugp_users
    {
        public ugp_users()
        {
            ugp_permissionsmembers = new HashSet<ugp_permissionsmembers>();
            ugp_users2groups = new HashSet<ugp_users2groups>();
            ugp_usersextraattributes = new HashSet<ugp_usersextraattributes>();
        }
        public int users_id { get; set; }
        public string users_username { get; set; }
        public string users_displayname { get; set; }
        public virtual ICollection<ugp_permissionsmembers> ugp_permissionsmembers { get; set; }
        public virtual ICollection<ugp_users2groups> ugp_users2groups { get; set; }
        public virtual ICollection<ugp_usersextraattributes> ugp_usersextraattributes { get; set; }
    }

    public class ugp_users2groups
    {
        public int users_id { get; set; }
        public int groups_id { get; set; }
        public string users2groups_logusername { get; set; }
        public virtual ugp_groups groups { get; set; }
        public virtual ugp_users users { get; set; }
    }

    public class ugp_usersextraattributes
    {
        public int usersextraattributes_id { get; set; }
        public int users_id { get; set; }
        public string usersextraattributes_key { get; set; }
        public string usersextraattributes_value { get; set; }
        public virtual ugp_users users { get; set; }
    }
}

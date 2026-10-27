#if !NETFRAMEWORK
namespace AB.ModelMini.UGP.Entity
{
    public partial class ugp_permissionsmember
    {
        public int permissionsmembers_id { get; set; }
        public int permissions_id { get; set; }
        public int? users_id { get; set; }
        public int? groups_id { get; set; }
        public byte permissionsmembers_allowdeny { get; set; }
        public string permissionsmembers_notes { get; set; }
        public string permissionsmembers_logusername { get; set; }
        public virtual ugp_group ugp_group { get; set; }
        public virtual ugp_permission ugp_permission { get; set; }
        public virtual ugp_user ugp_user { get; set; }
    }
}
#endif

#if !NETFRAMEWORK
namespace AB.ModelMini.UGP.Entity
{
    public partial class ugp_users2group
    {
        public int users_id { get; set; }
        public int groups_id { get; set; }
        public string users2groups_logusername { get; set; }
        public virtual ugp_group ugp_group { get; set; }
        public virtual ugp_user ugp_user { get; set; }
    }
}
#endif

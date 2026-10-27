#if !NETFRAMEWORK
namespace AB.ModelMini.UGP.Entity
{
    public partial class ugp_groups2group
    {
        public int groups_id { get; set; }
        public int groups_id_members { get; set; }
        public string groups2groups_logusername { get; set; }
        public virtual ugp_group ugp_group { get; set; }
        public virtual ugp_group ugp_group1 { get; set; }
    }
}
#endif

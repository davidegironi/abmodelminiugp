#if !NETFRAMEWORK
namespace AB.ModelMini.UGP.Entity
{
    public partial class ugp_usersextraattribute
    {
        public int usersextraattributes_id { get; set; }
        public int users_id { get; set; }
        public string usersextraattributes_key { get; set; }
        public string usersextraattributes_value { get; set; }
        public virtual ugp_user ugp_user { get; set; }
    }
}
#endif

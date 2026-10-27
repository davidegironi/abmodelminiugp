#if !NETFRAMEWORK
using System.Collections.Generic;

namespace AB.ModelMini.UGP.Entity
{
    public partial class ugp_group
    {
        public ugp_group()
        {
            ugp_groups2groups = new HashSet<ugp_groups2group>();
            ugp_groups2groups1 = new HashSet<ugp_groups2group>();
            ugp_permissionsmembers = new HashSet<ugp_permissionsmember>();
            ugp_users2groups = new HashSet<ugp_users2group>();
        }

        public int groups_id { get; set; }
        public string groups_name { get; set; }
        public virtual ICollection<ugp_groups2group> ugp_groups2groups { get; set; }
        public virtual ICollection<ugp_groups2group> ugp_groups2groups1 { get; set; }
        public virtual ICollection<ugp_permissionsmember> ugp_permissionsmembers { get; set; }
        public virtual ICollection<ugp_users2group> ugp_users2groups { get; set; }
    }
}
#endif

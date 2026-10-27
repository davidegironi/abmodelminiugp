#if !NETFRAMEWORK
using System.Collections.Generic;

namespace AB.ModelMini.UGP.Entity
{
    public partial class ugp_permission
    {
        public ugp_permission()
        {
            ugp_permissionsmembers = new HashSet<ugp_permissionsmember>();
        }

        public int permissions_id { get; set; }
        public int modules_id { get; set; }
        public string permissions_name { get; set; }
        public string permissions_description { get; set; }
        public virtual ICollection<ugp_permissionsmember> ugp_permissionsmembers { get; set; }
        public virtual ugp_module ugp_module { get; set; }
    }
}
#endif

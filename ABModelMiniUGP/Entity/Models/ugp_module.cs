#if !NETFRAMEWORK
using System.Collections.Generic;

namespace AB.ModelMini.UGP.Entity
{
    public partial class ugp_module
    {
        public ugp_module()
        {
            ugp_permissions = new HashSet<ugp_permission>();
        }

        public int modules_id { get; set; }
        public int applications_id { get; set; }
        public string modules_name { get; set; }
        public virtual ICollection<ugp_permission> ugp_permissions { get; set; }
        public virtual ugp_application ugp_application { get; set; }
    }
}
#endif

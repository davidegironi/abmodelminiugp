#if !NETFRAMEWORK
using System.Collections.Generic;

namespace AB.ModelMini.UGP.Entity
{
    public partial class ugp_application
    {
        public ugp_application()
        {
            ugp_modules = new HashSet<ugp_module>();
        }

        public int applications_id { get; set; }
        public string applications_name { get; set; }
        public virtual ICollection<ugp_module> ugp_modules { get; set; }
    }
}
#endif

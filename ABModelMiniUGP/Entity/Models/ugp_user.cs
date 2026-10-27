#if !NETFRAMEWORK
using System.Collections.Generic;

namespace AB.ModelMini.UGP.Entity
{
    public partial class ugp_user
    {
        public ugp_user()
        {
            ugp_usersextraattributes = new HashSet<ugp_usersextraattribute>();
            ugp_permissionsmembers = new HashSet<ugp_permissionsmember>();
            ugp_users2groups = new HashSet<ugp_users2group>();
        }

        public int users_id { get; set; }
        public string users_username { get; set; }
        public string users_displayname { get; set; }
        public virtual ICollection<ugp_usersextraattribute> ugp_usersextraattributes { get; set; }
        public virtual ICollection<ugp_permissionsmember> ugp_permissionsmembers { get; set; }
        public virtual ICollection<ugp_users2group> ugp_users2groups { get; set; }
    }
}
#endif

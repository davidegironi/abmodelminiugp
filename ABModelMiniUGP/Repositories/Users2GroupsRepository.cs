#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.LinqData.Model;
using AB.ModelMini.UGP.Entity.Models;

namespace AB.ModelMini.UGP
{
    public class Users2GroupsRepository : GenericLinqDataRepository<ugp_users2groups, ABModelMiniUGP>
    {
        public Users2GroupsRepository() : base() { }
    }
}

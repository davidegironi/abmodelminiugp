#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.LinqData.Model;
#if NETFRAMEWORK
using AB.ModelMini.UGP.Model.Entity;
#else
using AB.ModelMini.UGP.Model.Entity.Models;
#endif

namespace AB.ModelMini.UGP
{
    public class Groups2GroupsRepository : GenericLinqDataRepository<ugp_groups2groups, ABModelMiniUGP>
    {
        public Groups2GroupsRepository() : base() { }
    }
}

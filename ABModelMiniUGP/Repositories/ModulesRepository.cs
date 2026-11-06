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
    public class ModulesRepository : GenericLinqDataRepository<ugp_modules, ABModelMiniUGP>
    {
        public ModulesRepository() : base() { }
    }
}

#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.LinqData.Model;
using AB.ModelMini.UGP.Entity;

namespace AB.ModelMini.UGP
{
    public class ApplicationsRepository : GenericLinqDataRepository<ugp_application, ABModelMiniUGP>
    {
        public ApplicationsRepository() : base() { }
    }
}

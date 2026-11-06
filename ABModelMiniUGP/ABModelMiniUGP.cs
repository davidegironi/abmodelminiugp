#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.LinqData.Model;
using System;
#if NETFRAMEWORK
using AB.ModelMini.UGP.Model.Entity;
#else
using AB.ModelMini.UGP.Model.Entity.Context;
#endif

namespace AB.ModelMini.UGP
{
    public class ABModelMiniUGP : GenericLinqDataModel
    {
        // Repositories
        public ApplicationsRepository Applications { get; protected set; }
        public Groups2GroupsRepository Groups2Groups { get; protected set; }
        public GroupsRepository Groups { get; protected set; }
        public ModulesRepository Modules { get; protected set; }
        public PermissionsMembersRepository PermissionsMembers { get; protected set; }
        public PermissionsRepository Permissions { get; protected set; }
        public Users2GroupsRepository Users2Groups { get; protected set; }
        public UsersExtraAttributesRepository UsersExtraAttributes { get; protected set; }
        public UsersRepository Users { get; protected set; }

        /// <summary>
        /// Initialize the model
        /// </summary>
        public ABModelMiniUGP()
        {
            Type contextType = typeof(ugpContext);
            object[] contextParameters = new object[] { };

            Initialize(contextType, contextParameters);
        }
    }

}

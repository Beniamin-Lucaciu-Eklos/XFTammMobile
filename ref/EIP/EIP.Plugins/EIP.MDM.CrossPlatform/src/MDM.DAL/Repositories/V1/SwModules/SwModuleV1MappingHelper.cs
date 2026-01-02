using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModules;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XMDL;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwModules
{
    public static class SwModuleV1MappingHelper
    {
        public static SwModuleV1 MapSwModuleV1(XMDL xmdl, ITrnContext context)
        {
            return new SwModuleV1()
            {
                Id = xmdl.GetId(context.Encryptor),
                Code = xmdl.NMDL,
                InternalCode = xmdl.CMDL,
                Description = xmdl.DMDL,
                Application = xmdl.APPN.Wrap(context)
            };
        }

        public static XMDL MapSwModuleV1(SwModuleV1 swModule, ITrnContext context)
        {
            XMDLKEY keyXmdl = TrnModelKey.FromId<XMDLKEY>(swModule.Id, context.Encryptor);

            return new XMDL()
            {
                APPN = keyXmdl.APPN,
                CMDL = keyXmdl.CMDL,
                LNG = keyXmdl.LNG,
                NMDL = swModule.Code,
                DMDL = swModule.Description
            };
        }

        public static List<SwModuleV1> MapSwModuleV1(string xperLmo, List<XMDL> xmdlList, ITrnContext context)
        {
            if (xperLmo.IsNullOrEmpty() || xmdlList == null || xmdlList.Count == 0)
                return null;

            var xperLmoArr = xperLmo.Split('|');

            var dtoList = new List<SwModuleV1>();

            foreach (var cmdl in xperLmoArr)
            {
                var xmdl = xmdlList.Where(x => x.CMDL == cmdl).First();
                dtoList.Add(MapSwModuleV1(xmdl, context));
            }

            return dtoList;
        }
    }
}
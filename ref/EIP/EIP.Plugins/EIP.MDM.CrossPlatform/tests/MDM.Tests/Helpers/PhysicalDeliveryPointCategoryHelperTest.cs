using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.Helpers
{
    [Collection(NonParallelCollection)]
    public class PhysicalDeliveryPointCategoryHelperTest : MdmNonParallelTester
    {
        [Fact]
        public void CheckAlignmentOrmDto()
        {
            var listKeys = Enum.GetNames(typeof(MdmPhysicalDeliveryPointsCategory));

            var listKeysE = GetAllConstantValues<MdmOrmElectricPhysicalDeliveryPointsCategory>().ToDictionary(t => t.Value, t => t.Key);
            var listKeysG = GetAllConstantValues<MdmOrmGasPhysicalDeliveryPointsCategory>().ToDictionary(t => t.Value, t => t.Key);
            var listKeysH = GetAllConstantValues<MdmOrmWaterPhysicalDeliveryPointsCategory>().ToDictionary(t => t.Value, t => t.Key);

            //NB: -1 because ORM has ProductionPhotovoltaic and on DTO ProductionPhotovoltaic and Production are joined
            Assert.True(listKeys.Length == (listKeysE.Count + listKeysG.Count + listKeysH.Count - 1), "MdmPhysicalDeliveryPointsCategory: Number of orm keys not equal dto keys");
            foreach (var item in listKeys)
            {
                var enumDto = (MdmPhysicalDeliveryPointsCategory)Enum.Parse(typeof(MdmPhysicalDeliveryPointsCategory), item);
                var trnEnum = new TrnEnumArrayFilter<MdmPhysicalDeliveryPointsCategory>() { Value = new List<MdmPhysicalDeliveryPointsCategory>
                { enumDto } };
                
                var repo = MdmRepositoryMappingV1Helper.ConvertToOrmPhysicalDeliveryPointsCategory(trnEnum);

                if (item.StartsWith("Electric"))
                {
                    
                    if (repo.Electric?.Value.Count > 0) {
                        Assert.Equal(item , "Electric" + listKeysE[repo.Electric.Value[0].ToString()]);

                        var checkDto = MdmRepositoryMappingV1Helper.MapPhysicalDeliveryPointsCategory(repo.Electric.Value[0], null, null);
                        Assert.Equal(item, checkDto.ToString());
                    }
                    if (repo.Gas?.Value.Count > 0)
                    {
                        Assert.Fail($"Enum {item} not Electric");
                    }
                    if (repo.Water?.Value.Count > 0)
                    {
                        Assert.Fail($"Enum {item} not Electric");
                    }
                }
                else if (item.StartsWith("Gas")) 
                {
                    if (repo.Electric?.Value.Count > 0)
                    {
                        Assert.Fail($"Enum {item} not Gas");
                    }
                    if (repo.Gas?.Value.Count > 0)
                    {
                        Assert.Equal(item, "Gas" + listKeysG[repo.Gas.Value[0].ToString()]);

                        var checkDto = MdmRepositoryMappingV1Helper.MapPhysicalDeliveryPointsCategory(null, repo.Gas.Value[0], null);
                        Assert.Equal(item, checkDto.ToString());                        
                    }
                    if (repo.Water?.Value.Count > 0)
                    {
                        Assert.Fail($"Enum {item} not Gas");
                    }
                }
                else if (item.StartsWith("Water"))
                {
                    if (repo.Electric?.Value.Count > 0)
                    {
                        Assert.Fail($"Enum {item} not Water");
                    }
                    if (repo.Gas?.Value.Count > 0)
                    {
                        Assert.Fail($"Enum {item} not Water");
                    }
                    if (repo.Water?.Value.Count > 0)
                    {
                        Assert.Equal(item, "Water" + listKeysH[repo.Water.Value[0].ToString()]);

                        var checkDto = MdmRepositoryMappingV1Helper.MapPhysicalDeliveryPointsCategory(null, null, repo.Water.Value[0]);
                        Assert.Equal(item, checkDto.ToString()); 
                    }
                }
                else {
                    Assert.Fail($"Enum {item} not exist");
                }

            }
        }

        public List<KeyValuePair<string, string>> GetAllConstantValues<T>()
        {
            return (typeof(T))
                .GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
                .Where(fi => fi.IsLiteral && !fi.IsInitOnly && fi.FieldType == typeof(string))
                .Select(x =>
                new KeyValuePair<string, string>(x.Name, (string)x.GetRawConstantValue())
                )
                .ToList();
        }
    }
}

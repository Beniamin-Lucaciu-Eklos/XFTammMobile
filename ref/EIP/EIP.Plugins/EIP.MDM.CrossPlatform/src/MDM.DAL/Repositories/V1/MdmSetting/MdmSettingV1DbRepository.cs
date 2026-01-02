using System.Collections.Generic;
using System.Linq;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.MdmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MDMCFG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MDMVSM;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.MdmSetting
{
    public class MdmSettingV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IMdmSettingV1Repository
    {
        static List<MdmSettingV1> baseData = new List<MdmSettingV1>();

        public MdmSettingV1 Create(MdmSettingV1 item)
        {
            var orm = MdmSettingV1MappingHelper.Map(item);

            var result = M_MDMCFGDB.Create(orm, UnitOfWork);

            return MdmSettingV1MappingHelper.Map(result);
        }

        public MdmSettingV1 Load(string param, string hostId)
        {
            var res = M_MDMCFGDB.LoadValidConfiguration(param, hostId, UnitOfWork);

            if (res == null) { return null; }

            return MdmSettingV1MappingHelper.Map(res);
        }

        public List<MdmSettingV1> Search(string param)
        {
            var res = M_MDMCFGDB.Search(param, UnitOfWork);

            List<MdmSettingV1> dtos = res.Select(tt => MdmSettingV1MappingHelper.Map(tt)).ToList();
            return dtos;
        }

        public List<string> LoadCustomConfigurationServers(string param)
        {
            var result = M_MDMCFGDB.LoadCustomConfigurationServers(param, UnitOfWork);

            return result;
        }

        public void InvalidateConfiguration(string param, string hostId)
        {
            _= M_MDMCFGDB.InvalidateCustomConfigurationForServer(param, hostId, UnitOfWork);
        }

        public List<HealthItemVirtualService> SearchActiveVirtualServiceConfiguration(string virtualServiceName)
        {
            var res = M_MDMVSMDB.Search(virtualServiceName, UnitOfWork);
            var items = new List<HealthItemVirtualService>();
            foreach (var item in res)
            {
                items.Add(new HealthItemVirtualService()
                {
                    HostId = item.CORE,
                    Configuration = item.VALPARAM,
                    LastRefresh = item.DTL,
                    Status = item.FST,
                    TaskName = item.TASK,
                    VirtualServiceName = item.SERV,
                    ActivityId = item.ACTID,
                    Message = item.MSG,
                });
            }
            return items;
        }

        public void SaveActiveVirtualServiceConfiguration(HealthItemVirtualService param)
        {
            var orm = new M_MDMVSM()
            {
                CORE = param.HostId,
                DTL = param.LastRefresh,
                FST = param.Status,
                SERV = param.VirtualServiceName,
                TASK = param.TaskName,
                VALPARAM = param.Configuration,
                ACTID = param.ActivityId,
                MSG = param.Message
            };
            var res = M_MDMVSMDB.Create(orm, UnitOfWork);
        }

        public void RemoveTaskVirtualServiceConfiguration(string virtualServiceName, string taskName)
        {
            M_MDMVSMDB.Delete(virtualServiceName, taskName, UnitOfWork);
        }
    }
}
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanySettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG;

namespace Terranova.EIP.Plugin.MDM.BL.Logic
{
    public partial class MdmSettingsLogic : BaseLogic
    {
        public MdmSettingsLogic(ITrnContext context)
            : base(context)
        {
        }

        public TrnDataOutcome<List<CompanySettingV1>> Search(string companyID, string[] codes, ITrnUnitOfWork uow)
        {
            try
            {
                List<CompanySettingV1> items = new List<CompanySettingV1>();

                foreach (string setting in codes)
                {
                    var key = new M_SCFGKEY() { IDN = companyID, PARAM = setting };
                    CFGNEG cfgneg = CFGNEGDB.Load(key, uow);
                    items.Add(new CompanySettingV1 { Param = setting, Value = cfgneg != null ? cfgneg.VALPARAM : "" });
                }

                var outcome = items.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<List<CompanySettingV1>> InsertOrUpdate(string companyId, List<CompanySettingV1> mdmSettings, ITrnUnitOfWork uow)
        {
            TrnValidation.Against.MissingParameter(companyId, () => uow.Resources, p => p.Add(MdmProperty.CompanyId));

            try
            {
                List<CompanySettingV1> items = new List<CompanySettingV1>();

                uow.Transactional(inTransaction =>
                {
                    foreach (CompanySettingV1 mdmSetting in mdmSettings)
                    {
                        CFGNEG cfgneg = MapToCFGNEG(companyId, mdmSetting);

                        if (!CFGNEGDB.Exists(cfgneg, uow))
                            cfgneg = CFGNEGDB.Create(cfgneg, uow);
                        else
                            cfgneg = CFGNEGDB.Update(cfgneg, uow);

                        items.Add(MapFromCFGNEG(cfgneg));
                    }
                });

                var outcome = items.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteError(ex);
                throw;
            }
        }
    }
}
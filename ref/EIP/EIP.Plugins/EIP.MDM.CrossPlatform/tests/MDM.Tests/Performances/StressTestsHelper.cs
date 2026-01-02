using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Performances
{
    public static class StressTestsHelper
    {
        private const int MAX_ITEMS = 99999;
        private const int MAX_DAYS = 15;

        public static void FillDbWithMeterData(MdmServiceKind service, int itemsToCreate, IMdmUnitOfWork uow, int? installationDaysAgo = null)
        {
            if (itemsToCreate == 0)
                itemsToCreate = MAX_ITEMS;

            try
            {
                for (int i = 0; i < itemsToCreate; i++)
                {
                    MSE mse = SampleORM.BuildSampleMSE(service, uow.Context);
                    mse.KSE = null;
                    mse.TYP = null; //MSE.TYP := Meter
                    mse.PRT = "0C"; // for Electric => protocol ENEL_1G_GISM, for Gas => FIORENTINI_HM
                    mse.CODMSE = mse.IDTLT = TrnRandom.Next().ToString("00000000000000000000").Substring(0, 20);
                    mse = MSEDB.Create(mse, uow);

                    UTE ute = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context);
                    ute.KUT = null;
                    ute.CODUTE = TrnRandom.Next().ToString("0000000000000000").Substring(0, 16);
                    ute = UTEDB.Create(ute, uow);

                    MMU mmu = SampleORM.BuildSampleMMU(uow.Context);
                    mmu.IDN = ute.IDN;
                    mmu.KMU = null;
                    mmu.KUT = ute.KUT;
                    mmu.KSE = mse.KSE;
                    mmu.CODMSE = mse.CODMSE;
                    mmu.DMON = installationDaysAgo.HasValue ? DateTime.Now.AddDays(-installationDaysAgo.Value) : DateTime.Now.AddDays(-TrnRandom.Next(2, 1000));
                    mmu.DMOF = DateTime.MaxValue;
                    mmu.PRT = mse.PRT;
                    mmu = MMUDB.Create(mmu, uow);
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        public static void FillDbWithMeterReadings(MdmServiceKind service, int metersToFill, int itemsToCreate, IMdmUnitOfWork uow)
        {
            if (metersToFill == 0)
                metersToFill = MAX_ITEMS;

            if (itemsToCreate == 0)
                itemsToCreate = MAX_DAYS;

            try
            {
                SINFOKEY keySinfo = new SINFOKEY() { IDN = SampleORM.SampleIDN };

                List<MSEEx> mseItems = MSEDB.SearchforWarehouseDevice(service, null, new TrnModelKeyArrayFilter<SINFOKEY>(keySinfo, uow.Encryptor), null, null, null, null, null, null, metersToFill, uow);

                for (int j = 0; j < mseItems.Count; j++)
                {
                    int index = TrnRandom.Next(0, mseItems.Count - 1);

                    MSEEx mse = mseItems[index];

                    for (int i = 0; i < itemsToCreate; i++)
                    {
                        DateTime dtcl = mse.DMON.AddDays(TrnRandom.Next(1, 100));
                        M_IREA mirea = new M_IREA()
                        {
                            IDN = mse.IDN,
                            KSE = mse.KSE,
                            DTCL = dtcl,
                            DTE = dtcl.AddDays(TrnRandom.Next(1, 50)),
                            FVAL = TrnRandom.Next(1, 50) % 2 == 0 ? MdmReadingValidity.Ok : MdmReadingValidity.Null,
                            RSRC = MdmExternalDataSource.Hes,
                            TYPL = GetReadingMeasureType(service),
                            TLE = MdmReadingType.Instantaneous,
                            VR1 = TrnRandom.NextDouble() * 1000,
                            VR2 = TrnRandom.NextDouble() * 1000,
                            VR3 = TrnRandom.NextDouble() * 1000,
                        };

                        try
                        {
                            M_IREADB.Create(mirea, uow);
                        }
                        catch (Exception ex)
                        {
                            uow.Logger.WriteError(ex.Message);
                        }
                        finally
                        {
                            j = j++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        private static MdmReadingMeasureType GetReadingMeasureType(MdmServiceKind service)
        {
            switch (service)
            {
                case MdmServiceKind.Gas:
                    return MdmReadingMeasureType.Tot_Volume_Corrected;
                case MdmServiceKind.Electric:
                    return MdmReadingMeasureType.Tot_EnActive_Wit;
                default:
                    return MdmReadingMeasureType.InstantaneousTemperature;
            }
        }
    }
}
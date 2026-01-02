using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;

namespace SACObjects.Communications.Strategies
{
    public class CtrV8SocketDresserRxStrategy : CtrV8SocketBaseRxStrategy
    {
        public CtrV8SocketDresserRxStrategy(CtrV8SocketProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            TimeZoneHelper.Zone remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            TimeZoneHelper.Zone deviceZoneCode = remoteZoneCode;
            BaseDataMan = new CtrV8DresserDataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode);
            BaseDataMan.EventsInfoMapper = DeviceEventsMapper.GetEventsInfoMapper(anagrafica.COST.ToString());

            waitForEndSessionAnswer = true; //in realta' e' inutile perche' e' inizializzato a true anche nella classe CTRBaseStrategy
            SET_CLOCK_MODE = 0;
        }


        protected override List<CtrObj> GetMeterConfigurationObjectList(string pdr)
        {
            List<CtrObj> ctrObjectList = new List<CtrObj>();
            if (!identExtracted)
            {
                LoggerManager.Debug($"ID {pdr}: Non sono riuscito a recuperare i dati dalla authentication");
                ctrObjectList.Add(CtrObj.StatoDispositivo);
            }

            //Questa è la lista di tutti gli oggetti che abitualmente chiediamo e che sono anche supportati dalla classe AA2 secondo la specifica B.
            //Quelli commentati non sono supportati dal Dresser.
            ctrObjectList.Add(CtrObj.StatoSigilli);
            ctrObjectList.Add(CtrObj.WakeUp);
            ctrObjectList.Add(CtrObj.RifTelSAC1);
            ctrObjectList.Add(CtrObj.RifTelSAC2);
            //ctrObjectList.Add(CTRObj.CfgSpontanee0);

            ctrObjectList.Add(CtrObj.RELDENSITY);
            ctrObjectList.Add(CtrObj.AIRDENSITY);
            ctrObjectList.Add(CtrObj.GASDENSITY);
            //ctrObjectList.Add(CTRObj.H2C);
            ctrObjectList.Add(CtrObj.N2C);
            ctrObjectList.Add(CtrObj.CO2C);

            //ctrObjectList.Add(CTRObj.PCS_i_V8);

            ////Riferimenti del server
            //ctrObjectList.Add(CTRObj.RifTelServer1);

            ////Parametri.
            //ctrObjectList.Add(CTRObj.Imp_Vm);
            //ctrObjectList.Add(CTRObj.Pb);
            ctrObjectList.Add(CtrObj.Tb);
            ctrObjectList.Add(CtrObj.Tris);

            return ctrObjectList;
        }

        //Attenzione!! Io richiedo il Tot_Vb_pf, ma in TraceMeasure ci finisce il Tot_vb_g
        //quindi quando faccio la ricerca nelle TraceMeasure devo cercare il Tot_Vb_g.
        //Stessa cosa per il Tot_Vme_pf ed il Tot_Vme_g
        public override bool IsMeasurePresent(CtrObj ctrObject, DateTime when)
        {
            CtrObjProps objProps;
            bool present = false;

            switch (ctrObject)
            {
                case CtrObj.Tot_Vb_pf:
                    objProps = CtrObjsInfo.GetObjProps((ushort)CtrObj.Tot_Vb_g);
                    present = anagrafica.Parameters.IsMontlyMeasurePresent(objProps.destNameCode, when.Year, when.Month);
                    break;

                case CtrObj.Tot_Vme_pf:
                    objProps = CtrObjsInfo.GetObjProps((ushort)CtrObj.Tot_Vme_g);
                    present = anagrafica.Parameters.IsMontlyMeasurePresent(objProps.destNameCode, when.Year, when.Month);
                    break;

                default:
                    objProps = CtrObjsInfo.GetObjProps((ushort)ctrObject);
                    present = anagrafica.Parameters.IsMeasurePresent(objProps.destNameCode, when);
                    break;
            }

            return present;
        }

        public override bool EstraiDatiAndMeasureAcquireRegister(object dataPack, IStrategyResult sr, CtrObj ctrObject, bool tmCheck, DateTime date)
        {
            bool retVaL = BaseDataMan.EstraiDati(dataPack, sr);
            if ((retVaL) && (tmCheck))
            {
                CtrObjProps objProps = CtrObjsInfo.GetObjProps((ushort)ctrObject);
                OutType otGrandezza = objProps.destNameCode;
                anagrafica.Parameters.MeasureAcquired(otGrandezza, date);
                DateTime firstDayOfMonth;

                switch (ctrObject)
                {
                    case CtrObj.Tot_Vb_pf:
                        objProps = CtrObjsInfo.GetObjProps((ushort)CtrObj.Tot_Vb_g);
                        firstDayOfMonth = date.AddDays(-date.Day + 1);
                        anagrafica.Parameters.MeasureAcquired(objProps.destNameCode, firstDayOfMonth);
                        break;

                    case CtrObj.Tot_Vme_pf:
                        objProps = CtrObjsInfo.GetObjProps((ushort)CtrObj.Tot_Vme_g);
                        firstDayOfMonth = date.AddDays(-date.Day + 1);
                        anagrafica.Parameters.MeasureAcquired(objProps.destNameCode, firstDayOfMonth);
                        break;

                    default:
                        objProps = CtrObjsInfo.GetObjProps((ushort)ctrObject);
                        anagrafica.Parameters.MeasureAcquired(objProps.destNameCode, date);
                        break;
                }
            }

            return retVaL;
        }
    }
}

using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;

namespace SACObjects.Communications.DataManagers
{
    public class CtrV8DresserDataManager : CtrV8DataManager
    {
        public CtrV8DresserDataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode) : base(ofgc, remoteZoneCode, deviceZoneCode)
        {
        }

        protected override bool DatiConfigurazioneGetTotPf(CtrObj totPfObjId, byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            bool retVal = false;
            CtrObjProps totVbgCTRObjProps;
            CtrObjProps totVmegCTRObjProps;

            CtrObjProps objProps = CtrObjsInfo.GetObjProps((ushort)totPfObjId);
            MeterReading meterRd = new MeterReading();
            meterRd.Value = null;
            if (totPfObjId == CtrObj.Tot_Vb_pf)
            {
                totVbgCTRObjProps = CtrObjsInfo.GetObjProps((ushort)CtrObj.Tot_Vb_g);
                meterRd.PhysicalQuantity = totVbgCTRObjProps.destNameCode;
            }
            else if (totPfObjId == CtrObj.Tot_Vme_pf)
            {
                totVmegCTRObjProps = CtrObjsInfo.GetObjProps((ushort)CtrObj.Tot_Vme_g);
                meterRd.PhysicalQuantity = totVmegCTRObjProps.destNameCode;
            }
            else
            {
                meterRd.PhysicalQuantity = objProps.destNameCode;
            }

            meterRd.TariffId = CtrQlf.GetFascia(qlf);
            if ((byTypeAtt & 0x02) != 0)
            {
                uint nValLen = (uint)objProps.valLength;
                uint nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
                ix += (byte)nValLen;
                (double Value, ValidityCheck Check) ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, nVal, nValLen);
                meterRd.Value = ValueAndCheck.Value;
                meterRd.Check = ValueAndCheck.Check;
                //Devo mettere la data del primo giorno del mese.
                DateTime timeStamp = DateTime.Today.Add(BaseTime.OFG);
                timeStamp = timeStamp.AddDays(-timeStamp.Day + 1);
                meterRd.Timestamp = timeStamp;
                sr.Readings.Add(meterRd);
                retVal = true;
            }
            return retVal;
        }
    }
}

using SACObjects.Abstractions.SharedHelpers;
using System;

namespace SACObjects.Communications.DataManagers
{
    public class NmsDlmsTelereadingDatamanagerTnv : NmsDlmsUniTsDataManagerTnv
    {
        public NmsDlmsTelereadingDatamanagerTnv(TimeSpan OFG, TimeZoneHelper.Zone TimeZoneCode, bool AutomaticDST) : base(OFG, TimeZoneCode, AutomaticDST) { }

        /// <summary>
        /// Override reso necessario per la non conformità del dispositivo Telereading
        /// </summary>
        /// <param name="sTxt"></param>
        /// <returns></returns>
        protected override CurrentAssociation GetCurrentApplicationAssociationFrom(DlmsValueAndType sTxt)
        {
            object Tmp = sTxt.value;
            if (Tmp == null)
                return null;
            DlmsValueAndType[] TmpVector = (DlmsValueAndType[])Tmp;
            //Estrazione multiversione
            sbyte client = 0;
            UInt16 server = 0;
            //Valida per versioni FW minori di 2.2.10.0A
            if (TmpVector[0].value is UInt16 Value)
                client = (sbyte)Value;
            if (TmpVector[1].value is UInt32 Value2)
                server = (UInt16)Value2;

            //Per le versioni successive vale:
            if (TmpVector[0].value is sbyte Value3)
                client = Value3;
            if (TmpVector[1].value is UInt16 Value4)
                server = Value4;

            //Ma adesso è apparsa una novità (06/06/2017)
            if (TmpVector[0].value is byte Value5)
                client = (sbyte)Value5;

            return new AssociatedPartnersType() { client_SAP = client, server_SAP = server };
        }

        /// <summary>
        /// Override reso necessario per la non conformità del dispositivo Telereading
        /// </summary>
        protected override CellInfoType GetPP3NetworkStatusCellInfoFrom(DlmsValueAndType sTxt)
        {
            object Tmp = sTxt.value;
            if (Tmp == null)
                return null;
            DlmsValueAndType[] TmpVector = (DlmsValueAndType[])Tmp;
            return new CellInfoType() { cell_ID = (UInt16)TmpVector[0].value, location_ID = (UInt16)TmpVector[1].value, signal_quality = (byte)TmpVector[2].value, ber = (byte)TmpVector[3].value };
        }

        protected override string GetSpecificVF(byte[] buffer)
        {
            return GetVfAsAsciiString(buffer);
        }
    }
}

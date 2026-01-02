using SACObjects.Abstractions.SharedHelpers;
using System;
using System.Xml;

namespace SACObjects.Communications.DataManagers
{
    public class NMS_Dlms_Telereading_Datamanager : NMS_Dlms_UNITS_DataManager
    {
        public NMS_Dlms_Telereading_Datamanager(TimeSpan OFG, TimeZoneHelper.Zone TimeZoneCode, bool AutomaticDST) : base(OFG, TimeZoneCode, AutomaticDST) { }

        /// <summary>
        /// Override reso necessario per la non conformità del dispositivo Telereading
        /// </summary>
        /// <param name="sTxt"></param>
        /// <returns></returns>
        protected override current_association Get_CurrentApplicationAssociation_From(XmlNode sTxt)
        {
            object tmp = ObjectResultNode(sTxt);
            if (tmp == null)
                return null;
            object[] tmpV = (object[])tmp;
            //Estrazione multiversione
            sbyte client = 0;
            UInt16 server = 0;
            //Valida per versioni FW minori di 2.2.10.0A
            if (tmpV[0] is UInt16)
                client = (sbyte)((UInt16)tmpV[0]);
            if (tmpV[1] is UInt32)
                server = (UInt16)(UInt32)tmpV[1];

            //Per le versioni successive vale:
            if (tmpV[0] is sbyte)
                client = (sbyte)tmpV[0];
            if (tmpV[1] is UInt16)
                server = (UInt16)tmpV[1];

            //Ma adesso è apparsa una novità (06/06/2017)
            if (tmpV[0] is byte)
                client = (sbyte)((byte)tmpV[0]);

            return new associated_partners_type() {  client_SAP = client, server_SAP = server };
        }

        /// <summary>
        /// Override reso necessario per la non conformità del dispositivo Telereading
        /// </summary>
        protected override cell_info_type Get_PP3NetworkStatus_cell_info_From(XmlNode sTxt)
        {
            object tmp = ObjectResultNode(sTxt);
            if (tmp == null)
                return null;
            object[] tmpV = (object[])tmp;
            //Valida per versione FW mnore di 2.2.10.0A
            //return new cell_info_type() { cell_ID = (UInt16)((UInt32)tmpV[0]), location_ID = (UInt16)((UInt32)tmpV[1]), signal_quality = (byte)tmpV[2], ber = (byte)tmpV[3] };
            //Per le versioni successive vale:
            return new cell_info_type() { cell_ID = (UInt16)tmpV[0], location_ID = (UInt16)tmpV[1], signal_quality = (byte)tmpV[2], ber = (byte)tmpV[3] };
        }

        protected override string GetSpecificVF(byte[] buffer)
        {
            return GetVfAsAsciiString(buffer);
        }

    }
}

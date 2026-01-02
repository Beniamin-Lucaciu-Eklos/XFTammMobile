using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PersistentStore;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using SACObjects.Communications;
using System.Xml;
using SharedDataStore;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;
using SACObjects.Abstractions.SharedHelpers;

namespace SACObjects.Communications.Strategies
{
    public class Dlms_UNITSpm1_ITRON_Strategy : Dlms_UNITSpm1_Strategy
    {
        public Dlms_UNITSpm1_ITRON_Strategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica)
            : base(protocol, anagrafica)
        {
            //BaseDataMan = new Dlms_UNITSpm1_ITRON_DataManager(TimeZoneHelper.OFG_STANDARD_GAS, (TimeZoneHelper.Zone)anagrafica.TMZ);
            BaseDataMan = new Dlms_UNITSpm1_ITRON_DataManager(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);
        }

        protected override SecurityMaterial BuildSecurityMaterial(byte[] managementKey, uint FrameCounter, string IDTLT)
        {
            // Da email di Benvenuti del 20-12-2016:
            // I vecchi Itron Gallus 169 con IDTLT del tipo ITGH..... hanno il System Title nel formato BigEndian
            // I nuovi Itron Gallus 169 con IDTLT del tipo ITGK...  hanno il Sytem title come tutti gli altri nel formato LittleEndian
            return DlmsProtocol.BuildSecurityMaterial(managementKey, managementKey, FrameCounter, GetSacSysT, (anagrafica.COST == Costruttore.ITRON_GALLUS_169_OLD) ? DlmsProtocol.GetSysT_BigEndian(IDTLT) : DlmsProtocol.GetSysT(IDTLT));
        }

        #region Costruzione custom di pacchetti preprotetti

        protected override bool BuildPacketsFor_CF15(PreProtected_Get_CF15 mcr)
        {
            if (mcr.FromSelectiveAccess.HasValue && mcr.ToSelectiveAccess.HasValue)
            {
                System.Xml.XmlDocument unused;
                AskRangedSelectiveAccess(
                    DlmsObjectId.CompactFrame15,
                    DlmsObjectId.MetrologicalEventCounter,
                    DlmsAttributeId.Attr2,
                    mcr.FromSelectiveAccess,
                    mcr.ToSelectiveAccess,
                    out unused);
            }
            else
            {
                object unused;
                AskValue(DlmsObjectId.CompactFrame15, DlmsAttributeId.Attr2, out unused);
            }
            return true;
        }

        /// <summary>
        /// ITRON_169 vuole il PIN della valvola in formato BCD 
        /// </summary>
        /// <param name="password"></param>
        /// <returns></returns>
        protected override ushort SetPassword(string password)
        {
            // Se la password è "1234" per TUTTI i misuratori bisogna scrivere 0x04D5 invece ITRON vuole 0x1234
            return ushort.Parse(password, System.Globalization.NumberStyles.HexNumber);
        }

        protected override byte[] GetSendDestination()
        {
            //Sembra che l'ITRON non voglia la lunghezza dell'octetstring quindi invece di 020101
            // vuole solo 0101.  In questo caso mettendo solo 01 nel vettore la lunghezza viene 01 e quindi 
            //siamo fortunati perchè nella compact frame verrà 0101
            return new byte[] { 1 };
        }

        /// <summary>
        /// Sniffando la CF10 dell'ITRON_GALLUS_169_OLD sembra che il messageType debba essere AXDR (00)
        /// </summary>
        /// <param name="messageType"></param>
        /// <returns></returns>
        protected override CF10_11_MessageType ForceRightMessageType(CF10_11_MessageType messageType)
        {
            if (anagrafica.COST == Costruttore.ITRON_GALLUS_169_OLD)
                return CF10_11_MessageType.AXDR;

            return messageType;
        }

        /// <summary>
        /// Generazione dello scheduler con varie limitazioni trovate durante i test
        /// </summary>
        /// <param name="mcr"></param>
        /// <returns></returns>
        protected override DlmsDateTime[] GetDlmsDateTimeArrayScheduler1(PreProtected_CF10 mcr)
        {

            /// L'Itron non gradisce le date in cui è indicato anche l'anno (FarInTheFuture) quindi in questo
            /// caso limitiamo il numero di finestre a quelle effettivamente utilizzate
            /// Inoltre se viene usata la wild card 0xDD (fine periodo di fatturazione)
            /// occorre usare la sua duale (0xDB sempre tranne alla fine del periodo di fatturazione)

            if (mcr.Scheduler2ExecutionTime1.dayofweek == 0xDD)
                mcr.Scheduler1ExecutionTime1.dayofweek = 0xDB;

            if (mcr.Scheduler2ExecutionTime2.dayofweek == 0xDD)
                mcr.Scheduler1ExecutionTime2.dayofweek = 0xDB;

            if (mcr.Scheduler2ExecutionTime3.dayofweek == 0xDD)
                mcr.Scheduler1ExecutionTime3.dayofweek = 0xDB;

            if (mcr.Scheduler2ExecutionTime4.dayofweek == 0xDD)
                mcr.Scheduler1ExecutionTime4.dayofweek = 0xDB;


            List<DlmsDateTime> ValidDate = new List<DlmsDateTime>();
            if (!IsFarInTheFutureDefaultDate(mcr.Scheduler1ExecutionTime1))
                ValidDate.Add(mcr.Scheduler1ExecutionTime1);
            if (!IsFarInTheFutureDefaultDate(mcr.Scheduler1ExecutionTime2))
                ValidDate.Add(mcr.Scheduler1ExecutionTime2);
            if (!IsFarInTheFutureDefaultDate(mcr.Scheduler1ExecutionTime3))
                ValidDate.Add(mcr.Scheduler1ExecutionTime3);
            if (!IsFarInTheFutureDefaultDate(mcr.Scheduler1ExecutionTime4))
                ValidDate.Add(mcr.Scheduler1ExecutionTime4);

            foreach (DlmsDateTime dt in ValidDate)
            {
                if (dt.dayofweek == 0xDD || dt.dayofweek == 0xDB)
                    dt.day = 0xFF;
            }

            return ValidDate.ToArray();
        }

        /// <summary>
        /// Generazione dello scheduler con varie limitazioni trovate durante i test
        /// </summary>
        /// <param name="mcr"></param>
        /// <returns></returns>
        protected override DlmsDateTime[] GetDlmsDateTimeArrayScheduler2(PreProtected_CF10 mcr)
        {

            if (mcr.Scheduler1ExecutionTime1.dayofweek == 0xDD)
                mcr.Scheduler2ExecutionTime1.dayofweek = 0xDB;

            if (mcr.Scheduler1ExecutionTime2.dayofweek == 0xDD)
                mcr.Scheduler2ExecutionTime2.dayofweek = 0xDB;

            if (mcr.Scheduler1ExecutionTime3.dayofweek == 0xDD)
                mcr.Scheduler2ExecutionTime3.dayofweek = 0xDB;

            if (mcr.Scheduler1ExecutionTime4.dayofweek == 0xDD)
                mcr.Scheduler2ExecutionTime4.dayofweek = 0xDB;

            List<DlmsDateTime> ValidDate = new List<DlmsDateTime>();
            if (!IsFarInTheFutureDefaultDate(mcr.Scheduler2ExecutionTime1))
                ValidDate.Add(mcr.Scheduler2ExecutionTime1);
            if (!IsFarInTheFutureDefaultDate(mcr.Scheduler2ExecutionTime2))
                ValidDate.Add(mcr.Scheduler2ExecutionTime2);
            if (!IsFarInTheFutureDefaultDate(mcr.Scheduler2ExecutionTime3))
                ValidDate.Add(mcr.Scheduler2ExecutionTime3);
            if (!IsFarInTheFutureDefaultDate(mcr.Scheduler2ExecutionTime4))
                ValidDate.Add(mcr.Scheduler2ExecutionTime4);

            foreach (DlmsDateTime dt in ValidDate)
            {
                if (dt.dayofweek == 0xDD || dt.dayofweek == 0xDB)
                    dt.day = 0xFF;
            }

            return ValidDate.ToArray();
        }


        #endregion
    }
}

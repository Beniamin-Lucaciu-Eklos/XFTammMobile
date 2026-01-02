using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SACObjects.Communications.DataManagers
{
    public static class CtrV8IgsEventDictionaries
    {
        public static ReadOnlyDictionary<int, EgId.EInfoBase> CtrIgsCustomEventCodes;

        public readonly static ReadOnlyDictionary<byte, string> DictProfilo;
        public readonly static ReadOnlyDictionary<byte, string> DictBoot;

        static CtrV8IgsEventDictionaries()
        {
            if (CtrIgsCustomEventCodes == null)
            {
                Dictionary<int, EgId.EInfoBase> tmpCtrIgsCustomEventCodes = new Dictionary<int, EgId.EInfoBase>()
                {
                    [0x80] = new EgId.EInfoBase("(IGS) DL155 Restart", EventStartEnd.NonDefinito),
                    [0x81] = new EgId.EInfoBase("(IGS) Rilevato nuovo correttore", EventStartEnd.NonDefinito),
                    [0x82] = new EgId.EInfoBase("(IGS) Errore di comunicazione con correttore", EventStartEnd.NonDefinito)
                };
                CtrIgsCustomEventCodes = new ReadOnlyDictionary<int, EgId.EInfoBase>(tmpCtrIgsCustomEventCodes);
            }

            if (DictProfilo == null)
            {
                Dictionary<byte, string> tmp = new Dictionary<byte, string>()
                {
                    [0x00] = "Amministratore",
                    [0x01] = "Profilo 1",
                    [0x02] = "Profilo 2",
                    [0x03] = "Profilo 3",
                    [0x04] = "Profilo 4",
                    [0x05] = "Locale"
                };
                DictProfilo = new ReadOnlyDictionary<byte, string>(tmp);
            }

            if (DictBoot == null)
            {
                Dictionary<byte, string> tmp = new Dictionary<byte, string>()
                {
                    [0x00] = "Codice riservato",
                    [0x01] = "Anomalia hardware",
                    [0x02] = "Intervento W.D. interno",
                    [0x03] = "Reflash firmware da locale",
                    [0x05] = "Generico",
                    [0x06] = "Power ON",
                    [0x07] = "Intervento W.D. esterno"
                };
                DictBoot = new ReadOnlyDictionary<byte, string>(tmp);
            }
        }
    }

    public class CtrV8IgsEventManager : CtrV8EventManager
    {
        protected override EgId.EInfoBase GetCustomEventByCode(byte byCode)
        {
            EgId.EInfoBase result;
            if (CtrV8IgsEventDictionaries.CtrIgsCustomEventCodes.TryGetValue(byCode, out result))
                return result;
            return base.GetCustomEventByCode(byCode);
        }

        public override string GetProfilo(byte byProfilo)
        {
            string result;
            if (CtrV8IgsEventDictionaries.DictProfilo.TryGetValue(byProfilo, out result))
                return result;
            return base.GetProfilo(byProfilo);
        }

        public virtual string GetBoot(byte byBoot)
        {
            string result;
            if (CtrV8IgsEventDictionaries.DictBoot.TryGetValue(byBoot, out result))
                return result;
            return string.Empty;
        }
    }

    public class CtrV8IgsDataManager : CtrV8DataManager
    {
        public CtrV8IgsDataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode) : base(ofgc, remoteZoneCode, deviceZoneCode)
        {
        }

        protected override void CreateEventManager()
        {
            ctrEventManager = new CtrV8IgsEventManager();
        }

        public override void InfoAggiuntiveCustomGet(byte eventCode, byte totVbQlf, ulong addField1, uint addField3, out string InfoAggiuntive1, out string InfoAggiuntive2, out bool aggiornaInfo1DaEventoCustom)
        {
            aggiornaInfo1DaEventoCustom = false;

            InfoAggiuntive1 = string.Empty;
            InfoAggiuntive2 = string.Empty;

            switch (eventCode)
            {
                case 0x80:
                    byte subCode1 = (byte)((addField3 & 0x00000F00) >> 8);
                    if ((subCode1 >= 0x00) && (subCode1 <= 0x07))
                    {
                        if (subCode1 == 0x00)
                        {
                            //InfoAggiuntive1 = string.Empty;
                        }
                        else if (subCode1 == 0x03)
                        {
                            byte[] fwVersion = new byte[6];
                            char[] fwVersionCharArray = new char[6];

                            //Metto totVbQlf nel byte 5 dell'array.
                            fwVersion[0] = totVbQlf;

                            //Metto addField1 nell'array nelle posizioni 1-2-3-4
                            for (int i = 0; i <= 3; i++)
                            {
                                fwVersion[i + 1] = (byte)((addField1 & (0xFF000000 >> (8 * i))) >> (8 * (3 - i)));
                            }

                            //Metto nell'array in posizione 5  il byte + significatico di addField1
                            fwVersion[5] = (byte)((addField3 & 0xFF000000) >> 24);

                            //Converto l'array di bytes in un array di caratteri
                            for (int i = 0; i <= 5; i++)
                            {
                                fwVersionCharArray[i] = Convert.ToChar(fwVersion[i]);
                            }

                            InfoAggiuntive1 = new string(fwVersionCharArray);
                            InfoAggiuntive2 = "Reflash firmware da locale";
                        }
                        else if (subCode1 == 0x04)
                        {
                            byte subCode0_NH = (byte)((addField3 & 0x000000F0) >> 4);
                            byte subCode0_NL = (byte)(addField3 & 0x0000000F);
                            string profiloString;
                            string operatoreString;

                            if ((subCode0_NL >= 0) && (subCode0_NL <= 5))
                            {
                                profiloString = ctrEventManager.GetProfilo(subCode0_NL);
                            }
                            else
                            {
                                profiloString = "Codice riservato";
                            }

                            if ((subCode0_NH >= 0) && (subCode0_NH <= 9))
                            {
                                operatoreString = " operatore " + subCode0_NH;
                            }
                            else if (subCode0_NH == 0xF)
                            {
                                operatoreString = " operatore non definito";
                            }
                            else
                            {
                                operatoreString = " operatore non valido";
                            }

                            InfoAggiuntive2 = "Reset da operatore: " + operatoreString + ",   profilo: " + profiloString;
                        }
                        InfoAggiuntive2 = ctrEventManager.GetBoot(subCode1);
                    }
                    else if ((subCode1 >= 0x08) && (subCode1 <= 0x0F))
                    {
                        InfoAggiuntive2 = "Codice riservato";
                    }
                    else
                    {
                        //non credo che sia possibile entrare qui
                        InfoAggiuntive2 = "Valore non valido";
                    }
                    break;

                case 0x81:
                    InfoAggiuntive2 = "Matricola del correttore: " + addField3;
                    break;

                case 0x82:
                    InfoAggiuntive2 = " ";
                    break;
            }
        }

        //La specifica CTR dice che la data di riferimento della traceC giornaliera è quella relativa al più recente
        //dei 15 campioni trasmessi. 
        //Lo si capisce dal prospetto 11.3.4 dove si dice che l'intervallo trasmesso va da Giorno-14 a Giorno(g). Cio' significa
        //che se io faccio una query traceC con data riferimento OGGI dovrei ottenere una risposta con data di riferimento OGGI
        //ed i 15 campioni degli ultimi 15 giorni COMPRESO OGGI. Infatti in altri misuratori (Picoelcor) ho visto che se chiedo
        //una traceC con data di riferimento OGGI l'ultimo campione non è valorizzato perchè OGGI si chiude domani mattina alle 6.
        //Ad ogni modo nei misuratori IGS DL155 e nei FAST non si segue questa regola e la data di riferimento della RISPOSTA ad
        //una query traceC è la data relativa al campione più vecchio.
        //In IGS la data di riferimento della risposta alla query traceC è diversa dalla data di riferimento della richiesta, e
        //questo mi sembra un comportamento scorretto.
        //Più chiaramente: in IGS se io faccio una query traceC con data riferimento OGGI ottengo una risposta con data di
        //riferimento OGGI-14, ed i 15 campioni presi che vanno da OGGI-14 ad OGGI compreso. (Ho fatto le prove).
        //Pertanto devo assegnare le date ai campioni in ordine inverso rispetto a quanto faccio normalmente.
        protected override DateTime GetMeterReadingTimestamp(TraceInfo tInfo, uint sampleIndex)
        {
            return tInfo.ReferenceDate.Date.AddDays(sampleIndex + 1).AddHours(ofgc);
        }


        //In IGS il totalizzatore delle traceC P_h è sbagliato e non deve essere estratto.
        //I totalizzatori che non vengono estratti dalla traceC vengono chiesti a parte.
        protected override bool CheckEstraiTotalizzatoreTraceC(OutType destNameCode)
        {
            return DataHelper.GetPeriodFromOutType(destNameCode) == DataHelper.Period.Hour && destNameCode != OutType.P_h;
        }
    }
}

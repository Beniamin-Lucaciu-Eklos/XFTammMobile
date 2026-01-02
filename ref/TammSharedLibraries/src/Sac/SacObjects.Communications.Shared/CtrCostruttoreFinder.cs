using System;
using System.Collections.Generic;
using System.Linq;
using SharedDataStore;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications
{
    public static class CtrCostruttoreFinder
    {
        private static Dictionary<Costruttore, CcaCiaAssociations[]> CcaCiaDictionary;

        private static void CreaDizionario()
        {
            CcaCiaDictionary = new Dictionary<Costruttore, CcaCiaAssociations[]>();
            foreach (Costruttore cost in Enum.GetValues(typeof(Costruttore)))
            {
                CcaCiaAssociations[] ccaCiaAssociations = CreaCcaCiaAssociations(cost);
                if (ccaCiaAssociations != null)
                {
                    CcaCiaDictionary.Add(cost, ccaCiaAssociations);
                }
            }
        }

        private static CcaCiaAssociations[] CreaCcaCiaAssociations(Costruttore cost)
        {
            //Attualmente i costruttori
            //Costruttore.SENECA:
            //non sono identificabili dai dati che arrivano nella risposta alla identification

            //I seguenti gruppi di costruttori sono indistinguibili:
            //  DeD_IMPFC                FIMIGAS_UNIGAS300            FLONIDAN_UNIFLO
            //  FIORENTINI_EXPLORER      TECNOSYSTEM_ECOCUBO
            //  CPL_EG                   SICONIA_EG
            //  FAST                     FIORENTINI_MODUSSLIM_SG      FIORENTINI_MODUS

            //TODO(Gabriele): aggiungere case per Costruttore.WATERTECH_WTGS

            CcaCiaAssociations[] associations = null;
            switch (cost)
            {
                case Costruttore.AIMAG:
                    //Gli Aimag (ex Egicon) hanno un bug: nella Identification non inviano l'ALL_PA. 
                    //Negli AIMAG lo spazio dedicato all'ALL_PA è costituito da tutti bytes a zero 
                    //quindi il CCA ed il CIA che ne derivano sono stringhe vuote. 
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations(string.Empty, new string[] { string.Empty }), //Confermato dai log
                    };
                    break;

                case Costruttore.ZENNER:
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations("ALC", new string[] { "BTS24", "BTF16", "BTZ11" }),
                    };
                    break;

                case Costruttore.CPL_ECOR:
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations("CPL", new string[] { "ECOR4" }), //Confermato dai log
                        new CcaCiaAssociations("MIT", new string[] { "ECOR4" }), //Confermato dai log
                        new CcaCiaAssociations("0000", new string[] { string.Empty }) //ecor3, ecor3 top, ecor3 evo//Confermato dai log
                    };
                    break;

                case Costruttore.CPL_EG:
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations("CPL", new string[] { "EG10", "EG16", "EG25" }), //Confermato dai log
                        new CcaCiaAssociations("MIT", new string[] { "EG10", "EG16", "EG25" }), //Confermato dai log
                        new CcaCiaAssociations(string.Empty, new string[] { "10G25", "6G16", "6G10" })
                    };
                    break;

                case Costruttore.DeD_IMPFC:
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations("IMPL", new string[] { "IMPFC", "IMPLE", "IMPLR" }), //Confermato dai log
                        new CcaCiaAssociations("DDE", new string[] { "IMPFC" }) //Richiesto con email del 19/06/2017 ore 14:19
                    };
                    break;

                case Costruttore.ELGAS_PICOELCOR:
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations("PICO", new string[] { "PICO", "picMX" }), //Confermato dai log
                        new CcaCiaAssociations("NANO", new string[] { "ECOR3" }), //Confermato dai log
                        new CcaCiaAssociations("PIC2", new string[] { "PICO2" }), //Richiesto da Alberto Bruschi, Task KB #47656
                        //new CcaCiaAssociations("LITE", new string[] { "litMX" }) //Confermato dai log
                    };
                    break;

                case Costruttore.ELSTER_MTU155:
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations("ELS", new string[] { "2yA", "2zA E", "2zB R" }), //Confermato dai log
                    };
                    break;

                case Costruttore.FIORENTINI_MODUS:
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations("0000", new string[] { "GENDL", "GENSL" }), //Modus slim //Confermato dai log
                        new CcaCiaAssociations("0000", new string[] { "GEN 3" })  //Modus (Quello che su TSG è usato per il controllo della valvola esterna)
                    };
                    break;

                case Costruttore.FIMIGAS_UNIGAS300:
                    //Ho tolto questo dai D&D e lo ho considerato FIMIGAS
                    //associations = new CcaCiaAssociations[] {  
                    //    new CcaCiaAssociations("IMPL", new string[] { "IMPLR" }), //Confermato dai log
                    //};
                    break;

                case Costruttore.FIORENTINI_EXPLORER:
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations("ExP4", new string[] { "ExP-4" }), //Confermato dai log
                        new CcaCiaAssociations("ExM1", new string[] { "ExM-1" }), //Confermato dai log
                        new CcaCiaAssociations("ExZ1", new string[] { "ExZ-1" })  //Confermato dai log
                    };
                    break;

                case Costruttore.FIORENTINI_HM:
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations("FIO", new string[] { "H10", "HM10" }), //Confermato dai log
                        new CcaCiaAssociations(string.Empty, new string[] { "HM16", "HM25" }),
                        //new CcaCiaAssociations(string.Empty, new string[] { "HM25" }),
                    };
                    break;

                case Costruttore.FLONIDAN_UNIFLO:
                    //associations = new CcaCiaAssociations[] { 
                    //    new CcaCiaAssociations("IMPL", new string[] { "IMPLE" })
                    //};
                    break;

                case Costruttore.IGS:
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations("001A", new string[] { "DL155" }),  //Confermato dai log
                        new CcaCiaAssociations("001B", new string[] { "DL155" }),  //Confermato dai log
                        new CcaCiaAssociations("002A", new string[] { "DL155" }),  //Confermato dai log
                        new CcaCiaAssociations("002B", new string[] { "DL155" }),  //Confermato dai log
                        new CcaCiaAssociations("0021", new string[] { "DL155" })   //Confermato dai log
                    };
                    break;

                case Costruttore.METERITALIA_F4_CTR:
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations("MIT", new string[] { "EF4" }),
                        new CcaCiaAssociations(string.Empty, new string[] { "F4", "EF4", "SF4" })
                    };
                    break;

                case Costruttore.METRIX_MX3000:
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations("NANO", new string[] { "MX-3K" }),  //Confermato dai log
                        new CcaCiaAssociations("LITE", new string[] { "litMX" })   //Confermato dai log
                    };
                    break;

                case Costruttore.SENECA:
                    break;

                case Costruttore.SACOFGAS:
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations("SAC", new string[] { "10G25", "6G16", "6G10", "CRSA1", "EG10", "EG16", "EG25"})
                    };
                    break;

                case Costruttore.TECNOSYSTEM_ECOCUBO:
                    //Identico a Fiorentini Explorer. Che fare?
                    break;

                case Costruttore.TECNOSYSTEM_PITAGORA:
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations(string.Empty, new string[] { "PITAG" })
                    };
                    break;

                    //case Costruttore.FIORENTINI_MODUS_SG:
                    //    associations = new CcaCiaAssociations[] {
                    //        new CcaCiaAssociations("0000", new string[] { "GEN 3" })
                    //    };
                    //    break;

            }
            return associations;
        }

        public static Costruttore? GetCostruttore(string CIA, string CCA)
        {
            string ccaLogString = string.Format("CCA:{0}", string.IsNullOrEmpty(CCA) ? "empty" : CCA);
            if (CcaCiaDictionary == null)
            {
                CreaDizionario();
            }
            //La ricerca del costruttore è fatta sulla base del CIA e del CCA. E' fatta in due step successivi. Prima si cerca il costruttore che la la coppia CCA, CIA 
            //specificata nella ricerca. Se non lo trovo allora faccio la ricerca tra quei costruttori di cui non conosco il CCA.
            List<KeyValuePair<Costruttore, CcaCiaAssociations[]>> possibleEntriesList = (from kvp in CcaCiaDictionary where (kvp.Value != null && CiaAndCcaMatchCondition(CIA, CCA, kvp.Value)) select kvp).ToList();
            int numbOfPossibleEntries = possibleEntriesList.Count;
            if (numbOfPossibleEntries == 0)
            {
                //Non ho trovato nessun costruttore. Cerco tra quelli di cui non conosco il CCA.
                string ciaString = string.IsNullOrEmpty(CIA) ? "empty" : CIA;
                LoggerManager.Warn($"Can not determine the right Costruttore for {ccaLogString} and CIA:{ciaString}. Try with undeterminated CCA search");
                possibleEntriesList = (from kvp in CcaCiaDictionary where (kvp.Value != null && CiaOnlyMatchCondition(CIA, CCA, kvp.Value)) select kvp).ToList();
                numbOfPossibleEntries = possibleEntriesList.Count;
                ccaLogString = "undeterminate CCA";
            }

            if (numbOfPossibleEntries == 1)
            {
                //Ho trovato un solo costruttore, lo restituisco.
                return possibleEntriesList.ToArray()[0].Key;
            }
            else if (numbOfPossibleEntries == 0)
            {
                //Non ho trovato il costruttore.
                LoggerManager.Warn($"Can not determine the right Costruttore for {ccaLogString} and CIA:{CIA}.");
                return null;
            }
            else
            {
                //Ci sono più costruttori che combaciano con la coppia CCA, CIA. Questo non deve essere possibile.
                throw new InvalidOperationException($"Can not determine the right value for Costruttore. There are {numbOfPossibleEntries} duplicated entries for {ccaLogString} and CIA {CIA}");
            }
        }

        //Ricerco i costruttori per cui c'è una entry in cui il CCA non è una stringa vuota, il CCA combacia con quello ricercato 
        //e l'array con le possibili CIA per quel CCA contengono il CIA ricercato.
        private static bool CiaAndCcaMatchCondition(string cia, string cca, CcaCiaAssociations[] ccaCiaAssociations)
        {
            var possibleAssociations = from ccc in ccaCiaAssociations where ((!string.IsNullOrEmpty(ccc.cca)) && (ccc.cca == cca) && (ccc.ciaArray.Contains(cia))) select ccc;
            int numbOfArrays = possibleAssociations.Count();
            if (numbOfArrays == 0)
            {
                return false;
            }
            else if (numbOfArrays == 1)
            {
                return true;
            }
            else
            {
                throw new InvalidOperationException($"Need further disambiguation: found {numbOfArrays} arrays containing CCA {cca} and CIA {cia}");
            }
        }

        //Ricerco i costruttori per cui c'è una entry in cui il CCA è una stringa vuota, e l'array con le possibili CIA contengono il CIA ricercato.
        private static bool CiaOnlyMatchCondition(string cia, string cca, CcaCiaAssociations[] ccaCiaAssociations)
        {
            var possibleAssociations = from ccc in ccaCiaAssociations where ((string.IsNullOrEmpty(ccc.cca)) && (ccc.ciaArray.Contains(cia))) select ccc;
            int numbOfArrays = possibleAssociations.Count();
            if (numbOfArrays == 0)
            {
                return false;
            }
            else if (numbOfArrays == 1)
            {
                return true;
            }
            else
            {
                throw new InvalidOperationException($"Need further disambiguation: found {numbOfArrays} arrays containing CCA {cca} and CIA {cia}");
            }
        }
    }

    public class CcaCiaAssociations
    {
        public string cca;
        public string[] ciaArray;

        public CcaCiaAssociations(string cca, string[] ciaArray)
        {
            this.cca = cca;
            this.ciaArray = ciaArray;
        }
    }
}

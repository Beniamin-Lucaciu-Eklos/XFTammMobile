using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Comm.Ctr.HAL.Common;
using TammMobile.Comm.Ctr.Types;

namespace TammMobile.Comm.Ctr.HAL.Protocols
{
    public class CTRCostruttoreFinder
    {
        private static Dictionary<Costruttore, CcaCiaAssociations[]> ccaCiaDictionary;

        private static void CreaDizionario()
        {
            ccaCiaDictionary = new Dictionary<Costruttore, CcaCiaAssociations[]>();
            foreach (Costruttore cost in Enum.GetValues(typeof(Costruttore)))
            {
                CcaCiaAssociations[] ccaCiaAssociations = creaCcaCiaAssociations(cost);
                if (ccaCiaAssociations != null)
                {
                    ccaCiaDictionary.Add(cost, ccaCiaAssociations);
                }
            }
        }

        private static CcaCiaAssociations[] creaCcaCiaAssociations(Costruttore cost)
        {
            //Attualmente i costruttori
            //Costruttore.FLONIDAN_UNIFLO:
            //Costruttore.SENECA:
            //TECNOSYSTEM_ECOCUBO
            //non sono identificabili dai dati che arrivano nella risposta alla identification
            //Inoltre Costruttore.DeD_IMPFC, Costruttore.FIMIGAS_UNIGAS300 e Costruttore.FLONIDAN_UNIFLO hanno praticamente le stesse coppie CCA - CIA. 
            //Io ho provato a distinguerli, ma di fatto non lo sono.

            CcaCiaAssociations[] associations = null;
            switch (cost)
            {
                case Costruttore.AIMAG:
                    //Gli Aimag (ex Egicon) hanno un bug: nella Identification non inviano l'AllPa. 
                    //Negli AIMAG lo spazio dedicato all'AllPa è costituito da tutti bytes a zero 
                    //quindi il CCA ed il CIA che ne derivano sono stringhe vuote. 
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations(string.Empty, new string[] { string.Empty }), //Confermato dai log
                    };
                    break;

                case Costruttore.ALFACENTAURI:
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations("ALC", new string[] { "BTS24" }),
                    };
                    break;

                case Costruttore.CplEcor:
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations("CPL", new string[] { "ECOR4" }), //Confermato dai log
                        new CcaCiaAssociations("0000", new string[] { string.Empty }) //ecor3, ecor3 top, ecor3 evo//Confermato dai log
                    };
                    break;

                case Costruttore.CplEg:
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations("CPL", new string[] { "EG10", "EG16", "EG25" }), //Confermato dai log
                        new CcaCiaAssociations("MIT", new string[] { "EG10", "EG16", "EG25" }), //Confermato dai log
                        new CcaCiaAssociations(string.Empty, new string[] { "10G25", "6G16", "6G10" })
                    };
                    break;

                case Costruttore.DeDIMPFC:
                    associations = new CcaCiaAssociations[] { 
                        //new CcaCiaAssociations("IMPL", new string[] { "IMPFC"/*, "IMPLE",*/ /*"IMPLR"*/ }) //Confermato dai log
                        new CcaCiaAssociations("IMPL", new string[] { "IMPFC", "IMPLE", "IMPLR" }) //Confermato dai log
                    };
                    break;

                case Costruttore.ElgasPicoelcor:
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations("PICO", new string[] { "PICO" }), //Confermato dai log
                        new CcaCiaAssociations("NANO", new string[] { "ECOR3" }) //Confermato dai log
                    };
                    break;

                case Costruttore.ElsterMTU155:
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations("ELS", new string[] { "2yA", "2zA E", "2zB R" }), //Confermato dai log
                    };
                    break;

                case Costruttore.FAST:
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations("0000", new string[] { "GENDL", "GENSL" }), //Confermato dai log
                    };
                    break;

                case Costruttore.FimiGasUnigas300:
                    //Ho tolto questo dai D&D e lo ho considerato FIMIGAS
                    //associations = new CcaCiaAssociations[] {  
                    //    new CcaCiaAssociations("IMPL", new string[] { "IMPLR" }), //Confermato dai log
                    //};
                    break;

                case Costruttore.FiorentiniExplorer:
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations("ExP4", new string[] { "ExP-4" }), //Confermato dai log
                        new CcaCiaAssociations("ExM1", new string[] { "ExM-1" }), //Confermato dai log
                        new CcaCiaAssociations("ExZ1", new string[] { "ExZ-1" })  //Confermato dai log
                    };
                    break;

                case Costruttore.FiorentiniHM:
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations("FIO", new string[] { "H10", "HM10" }), //Confermato dai log
                        new CcaCiaAssociations(string.Empty, new string[] { "HM16", "HM25" }),
                        //new CcaCiaAssociations(string.Empty, new string[] { "HM25" }),
                    };
                    break;

                case Costruttore.FlonidanUniflo:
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
                        new CcaCiaAssociations("0021", new string[] { "DL155" })  //Confermato dai log
                    };
                    break;

                case Costruttore.MeterItaliaF4:
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations(string.Empty, new string[] { "F4", "EF4", "SF4" })
                    };
                    break;

                case Costruttore.MetrixMX3000:
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations("NANO", new string[] { "MX-3K" })  //Confermato dai log
                    };
                    break;

                case Costruttore.SENECA:
                    break;

                case Costruttore.SACOFGAS:
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations("SAC", new string[] { "10G25", "6G16", "6G10", "CRSA1" })
                    };
                    break;

                case Costruttore.TecnosystemEcocubo:
                    //Identico a Fiorentini Explorer. Che fare?
                    break;

                case Costruttore.TecnosystemPitagora:
                    associations = new CcaCiaAssociations[] {
                        new CcaCiaAssociations(string.Empty, new string[] { "PITAG" })
                    };
                    break;

            }
            return associations;
        }

        //public static Costruttore? getCostruttore(string CIA, string CCA)
        //{
        //    if (ccaCiaDictionary == null)
        //    {
        //        CreaDizionario();
        //    }
        //    //La ricerca del costruttore è fatta sulla base del CIA e del CCA. E' fatta in due step successivi. prima si cercano tutti i costruttori che possono avere 
        //    //quel determinato CIA, se ne risulta più di uno allora, tra quelli trovati, faccio la disambiguazione tramite il CCA.
        //    //Ho scelto di fare la ricerca in due step successivi perchè al momento non conosco tutti i possibili CCA, nel dizionario ci sono molte CcaCiaAssociations
        //    //che valgono stringa vuota. Se dovessi fare subito la ricerca delle associazioni in cui combaciano sia CIA che CCA non trovere mai un CIA che sta in una
        //    //associazione con CCA che vale stringa vuota.
        //    List<KeyValuePair<Costruttore, CcaCiaAssociations[]>> possibleEntriesList = (from kvp in ccaCiaDictionary where (kvp.Value != null && ciaOnlyMatchCondition(CIA, CCA, kvp.Value)) select kvp).ToList();
        //    int numbOfPossibleEntries = possibleEntriesList.Count();
        //    if (numbOfPossibleEntries == 0)
        //    {
        //        LoggerManager.Warn("CIA {0} not found", CIA);
        //        return null;
        //    }
        //    else
        //    {
        //        if (numbOfPossibleEntries == 1)
        //        {
        //            return possibleEntriesList.ToArray()[0].Key;
        //        }
        //        else
        //        {
        //            LoggerManager.Warn("Need disambiguation {0} possible Constructors found", numbOfPossibleEntries);
        //            //IEnumerable<KeyValuePair<Costruttore, CcaCiaAssociations[]>> disambiguatedEntries = (from kvp in possibleEntries where (kvp.Value != null && ciaAndCcaMatchCondition(CIA, CCA, kvp.Value)) select kvp);//.ToArray();
        //            //List<KeyValuePair<Costruttore, CcaCiaAssociations[]>> possibleEntriesList = possibleEntries.ToList();
        //            List<KeyValuePair<Costruttore, CcaCiaAssociations[]>> disambiguatedEntries = (from kvp in possibleEntriesList where (kvp.Value != null && ciaAndCcaMatchCondition(CIA, CCA, kvp.Value)) select kvp).ToList();//.ToArray();
        //            numbOfPossibleEntries = disambiguatedEntries.Count();
        //            if (numbOfPossibleEntries == 1)
        //            {
        //                return possibleEntriesList.ToArray()[0].Key;
        //            }
        //            else
        //            {
        //                throw new Exception(string.Format("Need further disambiguation {0} possible duplicated entries.", numbOfPossibleEntries));
        //                //LoggerManager.Warn("Need further disambiguation {0} possible duplicated entries.", numbOfPossibleEntries);
        //            }
        //        }
        //    }
        //    return null;
        //}

        //private static bool ciaOnlyMatchCondition(string cia, string cca, CcaCiaAssociations[] ccaCiaAssociations)
        //{
        //    var possibleAssociations = from ccc in ccaCiaAssociations where (/*((string.IsNullOrEmpty(ccc.cca)) || (ccc.cca == cca)) &&*/ (ccc.ciaArray.Contains(cia))) select ccc;
        //    int numbOfArrays = possibleAssociations.Count();
        //    if (numbOfArrays == 0)
        //    {
        //        return false;
        //    }
        //    else if (numbOfArrays == 1)
        //    {
        //        return true;
        //    }
        //    else
        //    {
        //        throw new Exception(string.Format("Need further disambiguation: found {0} arrays containing CCA {1} and CIA {2}", numbOfArrays, cca, cia));
        //    }
        //}

        //private static bool ciaAndCcaMatchCondition(string cia, string cca, CcaCiaAssociations[] ccaCiaAssociations)
        //{
        //    var possibleAssociations = from ccc in ccaCiaAssociations where ((ccc.cca == cca) && (ccc.ciaArray.Contains(cia))) select ccc;
        //    int numbOfArrays = possibleAssociations.Count();
        //    if (numbOfArrays == 0)
        //    {
        //        return false;
        //    }
        //    else if (numbOfArrays == 1)
        //    {
        //        return true;
        //    }
        //    else
        //    {
        //        throw new Exception(string.Format("Need further disambiguation: found {0} arrays containing CCA {1} and CIA {2}", numbOfArrays, cca, cia));
        //    }
        //}

        public static Costruttore? getCostruttore(string CIA, string CCA)
        {
            string ccaLogString = string.Format("CCA:{0}", string.IsNullOrEmpty(CCA) ? "empty" : CCA);
            if (ccaCiaDictionary == null)
            {
                CreaDizionario();
            }
            //La ricerca del costruttore è fatta sulla base del CIA e del CCA. E' fatta in due step successivi. Prima si cerca il costruttore che la la coppia CCA, CIA 
            //specificata nella ricerca. Se non lo trovo allora faccio la ricerca tra quei costruttori di cui non conosco il CCA.
            List<KeyValuePair<Costruttore, CcaCiaAssociations[]>> possibleEntriesList = (from kvp in ccaCiaDictionary where (kvp.Value != null && ciaAndCcaMatchCondition(CIA, CCA, kvp.Value)) select kvp).ToList();
            int numbOfPossibleEntries = possibleEntriesList.Count();
            if (numbOfPossibleEntries == 0)
            {
                //Non ho trovato nessun costruttore. Cerco tra quelli di cui non conosco il CCA.
                LoggerManager.Warn("Can not determine the right Costruttore for {0} and CIA:{1}. Try with undeterminated CCA search", ccaLogString, string.IsNullOrEmpty(CIA) ? "empty" : CIA);
                possibleEntriesList = (from kvp in ccaCiaDictionary where (kvp.Value != null && ciaOnlyMatchCondition(CIA, CCA, kvp.Value)) select kvp).ToList();
                numbOfPossibleEntries = possibleEntriesList.Count();
                ccaLogString = "undeterninate CCA";
            }

            if (numbOfPossibleEntries == 1)
            {
                //Ho trovato un solo costruttore, lo restituisco.
                return possibleEntriesList.ToArray()[0].Key;
            }
            else if (numbOfPossibleEntries == 0)
            {
                //Non ho trovato il costruttore.
                LoggerManager.Warn("Can not determine the right Costruttore for {0} and CIA:{1}. ", ccaLogString, CIA);
                return null;
            }
            else
            {
                //Ci sono più costruttori che combaciano con la coppia CCA, CIA. Questo non deve essere possibile.
                throw new Exception(string.Format("Can not determine the right value for Costruttore. There are {0} duplicated entries for {1} and CIA {2}", numbOfPossibleEntries, ccaLogString, CIA));
            }
        }

        //Ricerco i costruttori per cui c'è una entry in cui il CCA non è una stringa vuota, il CCA combacia con quello ricercato 
        //e l'array con le possibili CIA per quel CCA contengono il CIA ricercato.
        private static bool ciaAndCcaMatchCondition(string cia, string cca, CcaCiaAssociations[] ccaCiaAssociations)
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
                throw new Exception(string.Format("Need further disambiguation: found {0} arrays containing CCA {1} and CIA {2}", numbOfArrays, cca, cia));
            }
        }

        //Ricerco i costruttori per cui c'è una entry in cui il CCA è una stringa vuota, e l'array con le possibili CIA contengono il CIA ricercato.
        private static bool ciaOnlyMatchCondition(string cia, string cca, CcaCiaAssociations[] ccaCiaAssociations)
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
                throw new Exception(string.Format("Need further disambiguation: found {0} arrays containing CCA {1} and CIA {2}", numbOfArrays, cca, cia));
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

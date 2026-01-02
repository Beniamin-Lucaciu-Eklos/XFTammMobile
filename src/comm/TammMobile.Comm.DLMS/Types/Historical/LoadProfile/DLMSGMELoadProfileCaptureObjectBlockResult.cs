using System;
using System.Collections.Generic;
using System.Text;
using TammMobile.Comm.Dlms.Types.General;
using Tsm.Dlms;

namespace TammMobile.Comm.Dlms.Types.Historical.LoadProfile
{
    public enum DLMSSortListStrategy
    {
        ASC,
        DESC
    }

    public class DLMSGMELoadProfileCaptureObjectBlockResult
    {
        //Options
        protected Dictionary<string, DlmsAttributeDescriptor> configuration;
        protected int? period;

        //Search parameters
        protected DateTime fromValue;
        protected DateTime toValue;
        protected DLMSSortListStrategy sortStrategy;

        //Search result
        protected List<DLMSGMEAverageLoadProfileCaptureObject> loadProfileList;

        public DLMSGMELoadProfileCaptureObjectBlockResult(DateTime from, DateTime to, DLMSSortListStrategy sortStrategy, Dictionary<string, DlmsAttributeDescriptor> configuration, int? period)
        {
            this.fromValue = from;
            this.toValue = to;
            this.sortStrategy = sortStrategy;
            this.configuration = configuration;
            this.period = period is not null ? period : null;
        }

        public void setContent(object[] content)
        {
            this.loadProfileList = new ArrayList<DLMSGMEAverageLoadProfileCaptureObject>();
            if (content is not null && content.Length > 0)
                foreach (object obj in content)
                {
                    try
                    {
                        DLMSGMEAverageLoadProfileCaptureObject captureObject = new DLMSGMEAverageLoadProfileCaptureObject((object[])obj, configuration, period);
                        this.loadProfileList.Add(captureObject);

                    }
                    catch (Exception ex)
                    {
                        //TODO: mettere log di TAMM
                        //Log.e("RETI", "Errore nel parsing del campione di load profile. Eccezione: " + ex.Message);
                        Console.WriteLine("RETI", "Errore nel parsing del campione di load profile. Eccezione: " + ex.Message);
                    }
                }
        }

        public DateTime getFromValue()
        {
            return this.fromValue;
        }

        public DateTime getToValue()
        {
            return this.toValue;
        }

        public List<DLMSGMEAverageLoadProfileCaptureObject> getResults()
        {
            return this.loadProfileList;
        }

        public void addResultsToDestList(List<DLMSGMEAverageLoadProfileCaptureObject> destList)
        {
            //Per definizione i record vanno ordinati dal piÃ¹ recente al piÃ¹ vecchio
            if (this.loadProfileList is not null && this.loadProfileList.Count > 0)
            {
                if (sortStrategy == DLMSSortListStrategy.ASC)
                {
                    for (int i = 0; i < loadProfileList.Count; i++)
                        destList.Insert(0, loadProfileList[i]);
                }
                else
                {
                    for (int i = loadProfileList.Count - 1; i >= 0; i--)
                        destList.Add(loadProfileList[i]);
                }
            }
        }

        public string toString()
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(String.Format("DLMSLoadProfileCaptureObjectBlockResult : fromValue=%s, toValue=%s, sortStrategy=%s, ", fromValue, toValue, sortStrategy));

                if (loadProfileList is not null)
                {
                    foreach (DLMSGMEAverageLoadProfileCaptureObject result in getResults())
                    {
                        sb.Append(String.Format("%s; ", result));
                    }
                }

                return sb.Length > 0 ? sb.ToString(0, sb.Length-1) : "";

            }
            catch (Exception)
            {
                //intentionally not rethrown
                return this.GetType().Name + " ToString FAILED";
            }
        }

    }
}

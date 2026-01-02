using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml.Serialization;

namespace TammMobile.Comm.Ctr.HAL.Common
{
    public static class LogHelper
    {
        public static string DumpObject(object o)
        {
            using (StringWriter sw = new StringWriter())
            {
                XmlSerializer xs = new XmlSerializer(o.GetType());
                xs.Serialize(sw, o);
                return sw.ToString();
            }
        }

        public static string HexFormat(byte[] data)
        {
            return HexFormat(data, 0, data.Length);
        }

        public static string HexFormat(byte[] data, int iStart, int iCount)
        {
            if (iCount <= 0 || iStart < 0)
                return string.Empty;
            StringBuilder sb = new StringBuilder(iCount * 3);
            int n, i;
            for (i = iStart, n = 0; n < iCount; ++i, ++n)
            {
                sb.Append(data[i].ToString("X2") + " ");
            }
            sb.Length = sb.Length - 1;
            return sb.ToString();
        }

        public static string StripXmlText(string xmlDirty)
        {
            StringBuilder result = new StringBuilder();
            int sta = 0, sto;
            while (true)
            {
                sta = xmlDirty.IndexOf('<', sta);
                if (sta == -1)
                    break;
                sto = xmlDirty.IndexOf('>', sta);
                result.Append(xmlDirty.Substring(sta, sto - sta + 1));
                sta = sto;
            }
            return result.ToString();
        }

        public static string GetStringAfterLastChar(string sFullText, char cSeparator)
        {
            return sFullText.Substring(sFullText.LastIndexOf(cSeparator) + 1);
            //int p = sFullText.LastIndexOf(cSeparator);
            //if (p == -1)
            //    return sFullText;
            //if (p == sFullText.Length - 1)
            //    return string.Empty;
            //return sFullText.Substring(p + 1);
        }

        public static string PrintBits(ushort b)
        {
            return PrintBits((byte)(b >> 8)) + " " + PrintBits((byte)(b));
        }

        public static string PrintBits(byte b)
        {
            return Convert.ToString(b, 2).PadLeft(8, '0');
            //string ret = "";
            //for (int t = 128; t > 0; t = t / 2)
            //{
            //    if ((b & t) != 0)
            //        ret += "1 ";
            //    else
            //        ret += "0 ";
            //}
            //return ret;
        }


        /// <summary>
        /// Inserimento del numero di thread (gestito) attivo nella stringa di log (di solito usata nel log)
        /// </summary>
        /// <param name="sTemplate">Template di stringa con i placeholder standard</param>
        /// <param name="valori">Parametri da inserire nel template</param>
        /// <returns>§Stringa pronta per il log</returns>
        //public static string Format(string sTemplate, params object[] valori)
        //{
        //    string sTestoUtente = string.Format(sTemplate, valori);
        //    return string.Format("[{0}] {1}", System.Threading.Thread.CurrentThread.ManagedThreadId, sTestoUtente);
        //}

        public static string CurrentMethodName()
        {
            StackTrace stackTrace = new StackTrace();
            StackFrame stackFrame = stackTrace.GetFrame(1);
            MethodBase methodBase = stackFrame.GetMethod();
            return methodBase.DeclaringType.Name + "." + methodBase.Name;
        }
    }
}

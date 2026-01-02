using System.Collections.Generic;

namespace Terranova.CrossPlatform.Core.Tests.Model
{
    public class CAL
    {
        public string IDN { get; set; }

        public string DTG { get; set; }

        public string DG { get; set; }

        public char? FTG { get; set; }

        public int? WKD { get; set; }

        public int? WKN { get; set; }

        public int? NHH { get; set; }

        public char? XPF { get; set; }
    }

    public class CFGNEG
    {
        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Param Name
        /// </summary>
        public string PARAM { get; set; }

        /// <summary>
        /// Param Value
        /// </summary>
        public string VALPARAM { get; set; }
    }

    public class OPE
    {
        public string IDN { get; set; }

        public string KOP { get; set; }

        public string CODOP { get; set; }

        public string DOP { get; set; }

        public string TEL { get; set; }

        public string FAX { get; set; }

        public string IND { get; set; }

        public string CAP { get; set; }

        public string CIT { get; set; }

        public string PRO { get; set; }

        public string NAZ { get; set; }

        public string USN { get; set; }

        public string PSW { get; set; }

        public string EML { get; set; }

        public char? FST { get; set; }

        public string DTSPW { get; set; }

        public string KACC { get; set; }

        public char? FGS { get; set; }

        public string KGE { get; set; }

        public char? XGE { get; set; }

        public string KUN { get; set; }

        public char? XUN { get; set; }

        public string LKS { get; set; }

        public string KOW { get; set; }

        public string KOC { get; set; }

        public char? XOS { get; set; }

        public string KCOC { get; set; }

        public char? FCH { get; set; }

        public string KSOG { get; set; }

        public string KFO { get; set; }

        public char? XATE { get; set; }

        public string KFOP { get; set; }

        public string LKSSG { get; set; }

        public string LKSST { get; set; }

        public string LKSSL { get; set; }

        public string LKSSN { get; set; }

        public string KOCW { get; set; }
    }

    public class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Born { get; set; }
        public ICollection<Book> Books { get; set; }
        public Country Residence { get; set; }
    }

    public class Country
    {
        public int CountryId { get; set; }
        public string CountryName { get; set; }

        public string Residence { get; set; }
    }

    public class Book
    {
        public int BookId { get; set; }
        public string BookName { get; set; }
    }
}

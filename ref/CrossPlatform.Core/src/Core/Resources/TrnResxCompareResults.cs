using System.Collections.Generic;

namespace Terranova.CrossPlatform.Core.Resources
{
    public class TrnResxCompareResults
    {
        public string FirstPathFileName { get; set; }

        public string SecondPathFileName { get; set; }

        public List<string> MissingDataNamesInFirstResx { get; } = new List<string>();

        public List<string> MissingDataNamesInSecondResx { get; } = new List<string>();
    }
}

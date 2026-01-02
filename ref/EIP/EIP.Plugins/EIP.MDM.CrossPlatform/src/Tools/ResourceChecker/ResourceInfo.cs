using System.Collections.Generic;
using System.Globalization;

namespace ResourceChecker
{
    class ResourceInfo
    {
        public CultureInfo Culture { get; set; }
        public string ResxPath { get; set; }
        public Dictionary<string, string> CurrentItems { get; set; }
        public Dictionary<string, string> MissingItems { get; set; }
    }
}

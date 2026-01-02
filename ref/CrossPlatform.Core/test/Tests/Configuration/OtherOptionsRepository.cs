using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Terranova.CrossPlatform.Core.Tests.Configuration;

public class OtherOptionsRepository
{
    public const string OldName = "Other Pippo";

    private Dictionary<string, string> _configuration = new Dictionary<string, string>
        {
            { $"{nameof(OtherOptions)}:OtherName", OldName },
            { $"{nameof(OtherOptions)}:OtherEnabled", "True" }
        };

}

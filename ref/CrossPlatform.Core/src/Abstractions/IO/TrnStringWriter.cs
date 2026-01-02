using System.IO;
using System.Text;

namespace Terranova.CrossPlatform.Core.Abstractions.IO
{
    public class TrnStringWriter : StringWriter
    {
        public TrnStringWriter(Encoding encoding)
        {
            Encoding = encoding;
        }

        public override Encoding Encoding { get; }
    }
}

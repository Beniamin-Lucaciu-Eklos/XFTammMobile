using System.IO;

namespace Terranova.CrossPlatform.Core.Diagnostics.Test
{
    public class TrnTestTextTraceListener : TrnTestTraceListener
    {
        private StringWriter _writer;
        private StringWriter _output;

        public TrnTestTextTraceListener(string name)
            : base(name, null)
        {
            _writer = new StringWriter();
            _output = new StringWriter();
        }

        public string Output
        {
            get { return _output.ToString(); }
        }

        protected override void TraceCore(TrnTraceParameters parameters)
        {
            base.TraceCore(parameters);

            if (NeedIndent)
            {
                WriteIndent();
            }

            _writer.Write(parameters.FormatOrMessage, parameters.Args);
        }

        protected override void FlushCore()
        {
            base.FlushCore();

            _output.Write(_writer.ToString());
            _writer.GetStringBuilder().Clear();
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            try
            {
                _writer?.Dispose();
            }
            catch
            {
                //intentionally empty
            }

            try
            {
                _output?.Dispose();
            }
            catch
            {
                //intentionally empty
            }

            _writer = null;
            _output = null;
        }
    }
}

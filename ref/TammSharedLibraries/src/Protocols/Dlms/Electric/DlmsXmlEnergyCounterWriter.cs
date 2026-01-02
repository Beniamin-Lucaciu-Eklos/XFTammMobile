using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using Terranova.Tamm.Protocols.Abstractions.Dlms.Electric;

namespace Terranova.Tamm.Protocols.Dlms.Electric
{
    public abstract class DlmsXmlEnergyCounterWriter<T> : DlmsXmlWriter
        where T : IDlmsEnergyCountersItemData, new()
    {
        private readonly DlmsEnergyCountersBuilder<T> _builder;

        public DlmsXmlEnergyCounterWriter(StringBuilder output, XmlWriterSettings settings, int elementsCount)
            : base(output, settings, elementsCount)
        {
            _builder = new DlmsEnergyCountersBuilder<T>();
        }

        public DlmsXmlEnergyCounterWriter<T> Write(Action<T> item)
        {
            _builder.Add(item);
            return this;
        }

        protected abstract void WriteBuiltData(IReadOnlyList<T> items);

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                try
                {
                    if (Writer is not null)
                    {
                        WriteBuiltData(_builder.Build());
                        Writer.WriteEndElement();
                        Writer.WriteEndElement();
                    }

                    base.Dispose(disposing);
                }
                catch
                {
                    //nothing to do here
                }
            }
        }
    }
}

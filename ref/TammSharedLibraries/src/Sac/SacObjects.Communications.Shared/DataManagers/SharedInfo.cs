using SACObjects.Abstractions;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class SharedInfo
    {
        //Contiene solo array non nulli (potrebbero essere vuoti)
        public class PacketsContainer
        {
            protected readonly List<byte[]> InternalBuffer;

            public PacketsContainer()
            {
                InternalBuffer = new List<byte[]>();
            }

            public PacketsContainer(byte[] buffer) : this()
            {
                AddBuffer(buffer);
            }

            public virtual void AddBuffer(byte[] buffer)
            {
                if (buffer != null)
                    InternalBuffer.Add(buffer);
            }

            public byte[] GetBuffer(int index)
            {
                return InternalBuffer[index];
            }

            public virtual string Dump()
            {
                StringBuilder builder = new StringBuilder();
                builder.Append("<dict>");
                for (int i = 0; i < InternalBuffer.Count; i++)
                {
                    builder.Append($"<index_{i}>{StringByteHelper.ByteArrayToString(InternalBuffer[i])}</index_{i}");
                }
                builder.Append("</dict>");
                return builder.ToString();
            }

            public int Count { get { return InternalBuffer.Count; } }

            public int Size { get { return InternalBuffer.Sum(t => t.Length); } }

            public void Dump(string id)
            {
                LoggerManager.Debug($"ID {id} - {Dump()}");
            }

            public IEnumerator<byte[]> GetEnumerator()
            {
                return InternalBuffer.GetEnumerator();
            }
        }


        public class DelaiedPacketsContainer : PacketsContainer
        {
            private readonly List<int> Delays;

            public DelaiedPacketsContainer() : base()
            {
                Delays = new List<int>();
            }

            public DelaiedPacketsContainer(byte[] buffer) : this()
            {
                AddBuffer(buffer);
            }

            public DelaiedPacketsContainer(byte[] buffer, int delay) : this()
            {
                AddBuffer(buffer, delay);
            }

            public override void AddBuffer(byte[] buffer)
            {
                AddBuffer(buffer, 0);
            }


            public void AddBuffer(byte[] buffer, int delay)
            {
                if (buffer != null)
                {
                    InternalBuffer.Add(buffer);
                    Delays.Add(delay);
                }
            }

            public int GetDelay(int index)
            {
                return Delays[index];
            }


            public override string Dump()
            {
                StringBuilder builder = new StringBuilder();
                builder.Append("<dict>");
                for (int i = 0; i < InternalBuffer.Count; i++)
                {
                    builder.Append($"<index_{i}><buffer>{StringByteHelper.ByteArrayToString(InternalBuffer[i])}</buffer><delay>{Delays[i]}</delay></index_{i}");
                }
                builder.Append("</dict>");
                return builder.ToString();
            }

        }


    }
}

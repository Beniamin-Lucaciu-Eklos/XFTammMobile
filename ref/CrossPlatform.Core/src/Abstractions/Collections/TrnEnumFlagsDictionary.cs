using System;
using System.Runtime.Serialization;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [DataContract]
    public class TrnEnumFlagsDictionary<T> : TrnFlagsDictionary<T>
        where T : struct, IConvertible
    {
        public TrnEnumFlagsDictionary()
            : base(EnumHelper.GetConstants<T>())
        {
        }
    }
}
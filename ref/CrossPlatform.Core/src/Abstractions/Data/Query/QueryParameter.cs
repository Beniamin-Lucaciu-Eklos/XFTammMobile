using System.Data;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public class TrnQueryParameter
    {
        public TrnQueryParameter()
        {
        }

        public TrnQueryParameter(string name, object value, DbType? kind)
        {
            Name = name;
            Value = value;
            Kind = kind;
        }

        public string Name { get; set; }
        public object Value { get; set; }
        public DbType? Kind { get; set; }
    }
}
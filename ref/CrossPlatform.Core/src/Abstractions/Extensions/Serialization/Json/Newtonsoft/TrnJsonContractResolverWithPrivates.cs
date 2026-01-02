using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Reflection;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    //public JsonSerializer GetSerializer()
    //{
    //    var settings = new JsonSerializerSettings();
    //    settings.ConstructorHandling = ConstructorHandling.AllowNonPublicDefaultConstructor;
    //    settings.ContractResolver = new TrnContractResolverWithPrivates();

    //    serializer = JsonSerializer.Create(settings);
    //}

    public class TrnJsonContractResolverWithPrivates : DefaultContractResolver
    {
        protected override Newtonsoft.Json.Serialization.JsonProperty CreateProperty(System.Reflection.MemberInfo member, MemberSerialization memberSerialization)
        {
            var prop = base.CreateProperty(member, memberSerialization);

            if (!prop.Writable)
            {
                var property = member as System.Reflection.PropertyInfo;
                if (property is not null)
                {
                    var hasPrivateSetter = property.GetSetMethod(true) is not null;
                    prop.Writable = hasPrivateSetter;
                }
            }

            return prop;
        }
    }
}
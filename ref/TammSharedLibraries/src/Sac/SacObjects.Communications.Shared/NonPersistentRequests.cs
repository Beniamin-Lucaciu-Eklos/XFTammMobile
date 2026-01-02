using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SACObjects.Communications
{
    public class NonPersistentRequests
    {
        static Dictionary<string, object[]> non_persistent_requests; //I dati inseriti potrebbero rimanere a lungo, usare un CacheDiz invece?

        static NonPersistentRequests()
        {
            non_persistent_requests = new Dictionary<string, object[]>();
        }
        public static void Insert(string id, object[] parameters)
        {
            non_persistent_requests[id] = parameters;
        }
        public static void Add(string id, object parameter)
        {
            object[] tmp;
            if (non_persistent_requests.TryGetValue(id, out tmp))
            {
                Array.Resize(ref tmp, tmp.Length + 1);
                tmp[tmp.Length - 1] = parameter;               
                non_persistent_requests[id] = tmp  ;
            }
            else
                non_persistent_requests[id] = new object[] { parameter };
        }
        public static void Add(string id, IEnumerable<object> parameters)
        {
            object[] tmp;
            if (non_persistent_requests.TryGetValue(id, out tmp))
                non_persistent_requests[id] = tmp.Concat(parameters).ToArray();
            else
                non_persistent_requests[id] = parameters.ToArray();
        }
        public static object[] Remove(string id)
        {
            object[] result;
            if (!non_persistent_requests.TryGetValue(id, out result))
                return new object[0];
            non_persistent_requests.Remove(id);
            return result;
        }
        public static bool Check(string id)
        {
            return non_persistent_requests.ContainsKey(id);
        }
    }
}

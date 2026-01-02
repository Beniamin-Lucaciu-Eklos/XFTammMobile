using System;
using System.Collections.Generic;
using System.Text;

namespace TammMobile.Core.Devices.Types
{
	//TODO: è cambiata un po' rispetto a RETIAMM, occhio...
    public class LogPhase
    {
		public const string All = "A";
        public const string L1 = "L1";
        public const string L2 = "L2";
        public const string L3 = "L3";

		private string[] Values = new string[]{All,L1,L2,L3};

		private string key;

		public LogPhase()
		{
			this.key = null;
		}

		public LogPhase(string key)
		{
			this.key = key;
		}

		public string getKey()
		{
			return key;
		}

		//TODO: mmh...
		public string get(String key)
		{
			if (key is not null)
				foreach (string dKey in Values)
					if (getKey() == key)
						return dKey;

			return null;
		}
	}
}

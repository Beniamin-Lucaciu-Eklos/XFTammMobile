using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using SharedDataStore;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;


namespace SACObjects.Communications.Protocols
{
    public class GNMessageHelper
    {

        private static readonly GNMessageHelper gnMessageHelper = new GNMessageHelper();

        public static GNMessageHelper gnMsgHelper
        {
            get
            {
                return gnMessageHelper;
            }
        }

        private GNMessageHelper() { }

    }
}

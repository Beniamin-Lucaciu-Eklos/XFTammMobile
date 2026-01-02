using System;
using System.Collections.Generic;
using System.Text;

namespace TammMobile.Tests.Core
{
    public class TMTest
    {
        public TMTest()
        {
            DefaultOpenTimeout = TimeSpan.FromMilliseconds(5000);
            DefaultCloseTimeout = TimeSpan.FromMilliseconds(5000);
        }

        protected TimeSpan DefaultOpenTimeout { get; set; }

        protected TimeSpan DefaultCloseTimeout { get; set; }

    }
}

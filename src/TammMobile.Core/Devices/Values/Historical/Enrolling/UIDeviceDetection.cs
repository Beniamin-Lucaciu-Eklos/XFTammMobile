using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using TUFramework.TerranovaORM;

namespace TammMobile.Core.Devices.Values.Historical.Enrolling
{
    public class UIDeviceDetection
    {
        public UIDeviceDetection()
        {
        }

        public UIDeviceDetection(string peerLdn, DateTime unixTime)
        {
            Bind(peerLdn, unixTime);
        }

        private void Bind(string peerLdn, DateTime unixTime)
        {
            PeerLdn = peerLdn;
            LocalTime = unixTime;
        }

        public string PeerLdn { get; set; }
        public DateTime LocalTime { get; set; }

        public string LocalTimeDescription
        { 
            get { return LocalTime.AsFormattedDateTimeString(CultureInfo.CurrentCulture.GetDateTimeFormat()); }
        }

        public DateTime GetDisplayDateTime()
        {
            return LocalTime;
        }
    }
}

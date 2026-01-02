using SACObjects.Abstractions.SharedHelpers;
using static SACObjects.Communications.DataManagers.Gm3ObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class MacR6IoTDpTableStorer : DpTableStorer
    {
        public MacR6IoTDpTableStorer(PlumDeviceType plumDeviceType, int ofgc, TimeZoneHelper timeZoneHelper) :
            base(plumDeviceType, ofgc, timeZoneHelper)
        {
            dpTableIndex = new MacR6IoTDpTableIndex();
        }
    }
}

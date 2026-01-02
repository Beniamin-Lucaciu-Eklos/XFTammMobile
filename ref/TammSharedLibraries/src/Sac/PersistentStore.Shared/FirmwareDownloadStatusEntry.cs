using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersistentStore
{
    [Serializable]
    public class FirmwareDownloadStatusEntry
    {
        public string DownloadStatus { get; set; }
    }
}

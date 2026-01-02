using System;

namespace TammMobile.Comm.Ctr.HAL.PersistentStore
{
    [Serializable]
    public class ProfileEntry
    {

        public string KEY_INSTALLER { get; set; }

        public string KeyMD { get; set; }

        public string KEY_NETWORK { get; set; }

        public string KeyND { get; set; }

        public string KEY_MANAGEMENT { get; set; }

        public string KeyCD { get; set; }

        public string KEY_GARANTE { get; set; }

        public string KeyGD { get; set; }

        public string KEY_BROADCAST { get; set; }

        public string KeySD { get; set; }

        public int USN0 { get; set; }

        public string PSW0 { get; set; }

        public string PSW0D { get; set; }

        public int USN1 { get; set; }

        public string PSW1 { get; set; }

        public string PSW1D { get; set; }

        public int? FCON { get; set; }

        public int? FCOFF { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using TUFramework.TerranovaORM;

namespace TammMobile.Core.Data
{
    public class DbFirmwareVersion
    {
        [Load(true)]
        [IdentityColumn()]
        public long Id { get; set; }

        [Load(true)]
        public virtual string COST { get; set; }

        [Load(true)]
        public string FID { get; set; }

        [Load(true)]
        public string DFR { get; set; }

        [Load(true)]
        public string CIA { get; set; }

        [Load(true)]
        public string VF { get; set; }

        [Column("FLN")]
        public string ImageFileName { get; set; }

        public string ImagePathFileName { get; set; }

        [Load(true)]
        [StringDate(12)]
        public DateTime? UPD { get; set; }

        public bool IsFirmwareImageDownloaded { get; set; }

        //public void AssignImageFileInfos(string idn, DeviceModelNames modelName)
        //{
        //    if (modelName != DeviceModelNames.UNDEFINED && !ImageFileName.IsNullOrEmpty())
        //    {
        //        FirmwareVersionsFolderManager mgr = new FirmwareVersionsFolderManager();
        //        ImagePathFileName = mgr.BuildStorePathFileName(idn, modelName, ImageFileName);
        //        IsFirmwareImageDownloaded = mgr.ExistsFile(idn, modelName, ImageFileName);
        //    }
        //    else
        //    {
        //        ImagePathFileName = ImageFileName;
        //        IsFirmwareImageDownloaded = false;
        //    }
        //}

        //public static implicit operator FirmwareVersion(MDMFirmware mdmFirmware)
        //{
        //    FirmwareVersion fv = new FirmwareVersion();
        //    fv.COST = mdmFirmware.COST;
        //    fv.CIA = mdmFirmware.CIA;
        //    fv.DFR = mdmFirmware.DFR;
        //    fv.FID = mdmFirmware.FID;
        //    fv.ImageFileName = mdmFirmware.FileName;
        //    fv.VF = mdmFirmware.VF;
        //    return fv;
        //}

        //public static implicit operator MDMFirmware(FirmwareVersion firmwareVersion)
        //{
        //    MDMFirmware mdmFirmware = new MDMFirmware();
        //    mdmFirmware.COST = firmwareVersion.COST;
        //    mdmFirmware.CIA = firmwareVersion.CIA;
        //    mdmFirmware.DFR = firmwareVersion.DFR;
        //    mdmFirmware.FID = firmwareVersion.FID;
        //    mdmFirmware.FileName = firmwareVersion.ImageFileName;
        //    mdmFirmware.VF = firmwareVersion.VF;
        //    return mdmFirmware;
        //}
    }
}

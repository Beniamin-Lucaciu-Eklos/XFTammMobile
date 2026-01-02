using DBEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersistentStore
{
    public class SendDataToMDMAction
    {
        public SACTable TableName { get; set; }
        public TimeSpan ScheduleInterval { get; set; }
        public int DataBlockSize { get; set; }
        public TimeSpan? TimeOfSchedule { get; set; }
        public int DataBlockSizeTopDB { get; set; }
        /// <summary>
        /// Version = 2 -> Use PTAG
        /// </summary>
        public int Version { get; set; }

        public SendDataToMDMAction(SACTable tableName, TimeSpan scheduleInterval, TimeSpan? TimeOfSchedule, int dataBlockSize, int datablocksizetopdb, int PushVersion)
        {
            this.TableName = tableName;
            this.ScheduleInterval = scheduleInterval;
            this.DataBlockSize = dataBlockSize;
            this.TimeOfSchedule = TimeOfSchedule;
            this.DataBlockSizeTopDB = datablocksizetopdb;
            this.Version = UsePTAG(PushVersion, TableName);
        }

        private int UsePTAG(int PushVersion, SACTable TableName)
        {
            if (PushVersion == 1)
                return 1;
            else
            {
                switch (TableName)
                {
                    case SACTable.Letture:
                    case SACTable.Eventi:
                    case SACTable.RegistroDiBordo:
                    case SACTable.CurveOrarie:
                    case SACTable.CurveVariabili:
                    case SACTable.CurveQuartorarie:
                    case SACTable.CurveCampagne:
                        return 2;
                    default:
                        return 1;
                }
            }
        }


        public DateTime NextRun
        {
            get
            {
                {
                    DateTime adesso = DateTime.Now;
                    DateTime result;
                    if (TimeOfSchedule.HasValue)
                    {
                        //Attenzione a possibili comportamenti inattesi in caso che ScheduleInterval non sia un sottomultiplo di 24H
                        //I nuovi orari sono calcolati su base giornaliera quindi più volte ScheduleInterval prima o dopo il TimeOfSchedule
                        int delta = (int)Math.Floor((adesso.TimeOfDay - TimeOfSchedule.Value).Ticks / (double)ScheduleInterval.Ticks) + 1;
                        result = adesso.Date + TimeOfSchedule.Value + TimeSpan.FromTicks(delta * ScheduleInterval.Ticks);
                    }
                    else
                        result = adesso + ScheduleInterval;
                    return result;
                }
            }
        }

        public override string ToString()
        {
            string basetime = TimeOfSchedule.HasValue ? TimeOfSchedule.Value.ToString() : "previous";
            return $"Tablename: {DBEnum<SACTable>.GetDBValue(TableName)} - Schedule interval: {ScheduleInterval} since {basetime} - Data block size {DataBlockSize}";
        }
    }
}

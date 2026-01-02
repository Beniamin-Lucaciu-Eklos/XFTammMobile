using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Core.Comm;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Comm;

namespace TammMobile.Core.Devices.Models
{
    public class DeviceModelCommunicationParameters : ITrnAcquireService<DeviceModelCommunicationParameters>, ITrnClearService<DeviceModelCommunicationParameters>, ITrnCloneService<DeviceModelCommunicationParameters>
    {
        public const int DefaultCommunicationTestAfterWritingDelaySecs = 60;
        public readonly TimeSpan DefaultCommDeviceAliveKeeperMaxExecutionTime = TimeSpan.FromMinutes(15);
        public readonly TimeSpan DefaultCommDeviceAliveKeeperJobInterval = TimeSpan.FromSeconds(8);

        public DeviceModelCommunicationParameters Clear()
        {
            BaudRates = new uint[] { PhysicalConnectionSettings.DefaultBaudRate };
            BeforeBaudRateSwitchDelay = PhysicalConnectionSettings.DefaultBeforeBaudRateSwitchDelay;
            StopBits = PhysicalConnectionSettings.DefaultStopBits;
            HardFlowControlMode = PhysicalConnectionSettings.DefaultHardFlowControlMode;
            AfterConnectionDelay = TimeSpan.Zero;
            AfterPublicAssociationDelay = TimeSpan.Zero;
            FirstHdlcConnectionTimeout = TimeSpan.Zero;
            AfterWritingDelay = TimeSpan.Zero;
            AfterReadingDelay = TimeSpan.Zero;
            CommunicationTestAfterWritingDelaySecs = DefaultCommunicationTestAfterWritingDelaySecs;
            InterCommandDelay = TimeSpan.Zero;
            LongOperationResponseTimeout = CommLayerSettings.DefaultLongOperationResponseTimeout;
            AvoidPacketSegmentation = false;
            KeepConnectionOpened = false;
            KeepCommDeviceAlive = false;
            WakeUpOpticalPort = false;
            CommDeviceAliveKeeperJobInterval = DefaultCommDeviceAliveKeeperJobInterval;
            CommDeviceAliveKeeperExclusiveAccessDelay = TimeSpan.Zero;
            CommDeviceAliveKeeperMaxExecutionTime = DefaultCommDeviceAliveKeeperMaxExecutionTime;
            SkipReleaseAssociation = false;
            NfcConnectionOpenTimeout = TimeSpan.Zero;
            NfcConnectionResponseTimeout = TimeSpan.Zero;
            NfcConnectionRetries = 0;

            return this;
        }

        public DeviceModelCommunicationParameters Acquire(DeviceModelCommunicationParameters entity)
        {
            if (entity is not null && entity != this)
            {
                BaudRates = entity.BaudRates.ToList();
                BeforeBaudRateSwitchDelay = entity.BeforeBaudRateSwitchDelay;
                StopBits = entity.StopBits;
                HardFlowControlMode = entity.HardFlowControlMode;
                AfterConnectionDelay = entity.AfterConnectionDelay;
                AfterPublicAssociationDelay = entity.AfterPublicAssociationDelay;
                FirstHdlcConnectionTimeout = entity.FirstHdlcConnectionTimeout;
                AfterWritingDelay = entity.AfterWritingDelay;
                AfterReadingDelay = entity.AfterReadingDelay;
                CommunicationTestAfterWritingDelaySecs = entity.CommunicationTestAfterWritingDelaySecs;
                InterCommandDelay = entity.InterCommandDelay;
                LongOperationResponseTimeout = entity.LongOperationResponseTimeout;
                SkipReleaseAssociation = entity.SkipReleaseAssociation;
                AvoidPacketSegmentation = entity.AvoidPacketSegmentation;
                KeepConnectionOpened = entity.KeepConnectionOpened;
                KeepCommDeviceAlive = entity.KeepCommDeviceAlive;
                WakeUpOpticalPort = entity.WakeUpOpticalPort;
                CommDeviceAliveKeeperJobInterval = entity.CommDeviceAliveKeeperJobInterval;
                CommDeviceAliveKeeperExclusiveAccessDelay = entity.CommDeviceAliveKeeperExclusiveAccessDelay;
                CommDeviceAliveKeeperMaxExecutionTime = entity.CommDeviceAliveKeeperMaxExecutionTime;
                CommDeviceAliveKeeperMaxJobExecutionCount = entity.CommDeviceAliveKeeperMaxJobExecutionCount;
                CommDeviceAliveKeeperMaxFailedJobRetries = entity.CommDeviceAliveKeeperMaxFailedJobRetries;
                NfcConnectionOpenTimeout = entity.NfcConnectionOpenTimeout;
                NfcConnectionResponseTimeout = entity.NfcConnectionResponseTimeout;
                NfcConnectionRetries = entity.NfcConnectionRetries;
            }

            return this;
        }

        public DeviceModelCommunicationParameters Clone()
        {
            var clone = new DeviceModelCommunicationParameters
            {
                BaudRates = BaudRates.ToList(),
                BeforeBaudRateSwitchDelay = BeforeBaudRateSwitchDelay,
                StopBits = StopBits,
                HardFlowControlMode = HardFlowControlMode,
                AfterConnectionDelay = AfterConnectionDelay,
                AfterPublicAssociationDelay = AfterPublicAssociationDelay,
                FirstHdlcConnectionTimeout = FirstHdlcConnectionTimeout,
                AfterWritingDelay = AfterWritingDelay,
                AfterReadingDelay = AfterReadingDelay,
                CommunicationTestAfterWritingDelaySecs = CommunicationTestAfterWritingDelaySecs,
                InterCommandDelay = InterCommandDelay,
                LongOperationResponseTimeout = LongOperationResponseTimeout,
                SkipReleaseAssociation = SkipReleaseAssociation,
                AvoidPacketSegmentation = AvoidPacketSegmentation,
                KeepConnectionOpened = KeepConnectionOpened,
                KeepCommDeviceAlive = KeepCommDeviceAlive,
                WakeUpOpticalPort = WakeUpOpticalPort,
                CommDeviceAliveKeeperJobInterval = CommDeviceAliveKeeperJobInterval,
                CommDeviceAliveKeeperExclusiveAccessDelay = CommDeviceAliveKeeperExclusiveAccessDelay,
                CommDeviceAliveKeeperMaxExecutionTime = CommDeviceAliveKeeperMaxExecutionTime,
                CommDeviceAliveKeeperMaxJobExecutionCount = CommDeviceAliveKeeperMaxJobExecutionCount,
                CommDeviceAliveKeeperMaxFailedJobRetries = CommDeviceAliveKeeperMaxFailedJobRetries,
                NfcConnectionOpenTimeout = NfcConnectionOpenTimeout,
                NfcConnectionResponseTimeout = NfcConnectionResponseTimeout,
                NfcConnectionRetries = NfcConnectionRetries,
            };

            return clone;
        }

        /// <summary>
        /// Device's specific baud rate
        /// </summary>
        public IEnumerable<uint> BaudRates { get; set; }

        /// <summary>
        /// How long to wait before switching baud rate
        /// </summary>
        public TimeSpan BeforeBaudRateSwitchDelay { get; set; }

        /// <summary>
        /// Stop bits
        /// </summary>
        public StopBits StopBits { get; set; }

        /// <summary>
        /// Flag for hard flow control mode
        /// </summary>
        public bool HardFlowControlMode { get; set; }

        /// <summary>
        /// Delay after a successful connection
        /// </summary>
        public TimeSpan AfterConnectionDelay { get; set; }

        /// <summary>
        /// Delay after a public association
        /// </summary>
        public TimeSpan AfterPublicAssociationDelay { get; set; }

        /// <summary>
        /// Delay after a write operation
        /// </summary>
        public TimeSpan AfterWritingDelay { get; set; }

        /// <summary>
        /// Delay after a read operation
        /// </summary>
        public TimeSpan AfterReadingDelay { get; set; }

        /// <summary>
        /// Timeout for the first Hdlc connection
        /// </summary>
        public TimeSpan FirstHdlcConnectionTimeout { get; set; }

        private int _communicationTestAfterWritingDelaySecs;
        /// <summary>
        /// Delay for the communication test after a write operation
        /// </summary>
        public int CommunicationTestAfterWritingDelaySecs
        {
            get => _communicationTestAfterWritingDelaySecs;
            set
            {
#if !DEBUG_TEST_FEATURES
                _communicationTestAfterWritingDelaySecs = value;
#else
                _communicationTestAfterWritingDelaySecs = 1;
#endif
            }
        }

        /// <summary>
        /// Used in the IEC21 protocol to set a delay between two subsequent commands
        /// </summary>
        public TimeSpan InterCommandDelay { get; set; }


        /// <summary>
        /// Timeout for long running operation
        /// </summary>
        public TimeSpan LongOperationResponseTimeout { get; set; }

        /// <summary>
        /// Flag for skipping the association release
        /// </summary>
        public bool SkipReleaseAssociation { get; set; }

        /// <summary>
        /// Flag to avoid packet segmentation
        /// </summary>
        public bool AvoidPacketSegmentation { get; set; }

        /// <summary>
        /// Flag to keep the connection open despite the disconnect command
        /// </summary>
        public bool KeepConnectionOpened { get; set; }

        /// <summary>
        /// Flag to keep the connection alive
        /// </summary>
        public bool KeepCommDeviceAlive { get; set; }

        /// <summary>
        /// Flag to alert that Optical Port must be enabled
        /// </summary>
        public bool WakeUpOpticalPort { get; set; }

        /// <summary>
        /// Interval between two scheduled job executions
        /// </summary>
        public TimeSpan CommDeviceAliveKeeperJobInterval { get; set; }

        /// <summary>
        /// Delay before re-aquiring the device exclusive access
        /// </summary>
        public TimeSpan CommDeviceAliveKeeperExclusiveAccessDelay { get; set; }

        /// <summary>
        /// How long the scheduler must be kept alive and running
        /// </summary>
        public TimeSpan CommDeviceAliveKeeperMaxExecutionTime { get; set; }

        /// <summary>
        /// How many times the scheduled job should be executed
        /// </summary>
        public int? CommDeviceAliveKeeperMaxJobExecutionCount { get; set; }

        /// <summary>
        /// The max number of retries when a job fails before the job is unscheduled
        /// </summary>
        public int? CommDeviceAliveKeeperMaxFailedJobRetries { get; set; }

        /// <summary>
        /// Timeout for NFC connection
        /// </summary>
        public TimeSpan NfcConnectionOpenTimeout { get; set; }

        /// <summary>
        /// Timeout for the NFC response
        /// </summary>
        public TimeSpan NfcConnectionResponseTimeout { get; set; }

        /// <summary>
        /// Number of retries for establishing an NFC connection
        /// </summary>
        public int NfcConnectionRetries { get; set; }
    }
}

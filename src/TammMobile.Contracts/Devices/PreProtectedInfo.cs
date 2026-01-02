using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices
{
    public class PreProtectedInfo
    {
        public PreProtectedInfo(byte[] command, uint frameCounter)
        {
            this.Command = command;
            this.FrameCounter = frameCounter;
        }

        public byte[] Command { get; protected set; }

        public uint FrameCounter { get; protected set; }

        public byte[] CommandWithoutAddress()
        {
            byte[] coreContent = new byte[this.Command.Length - 2];
            Array.Copy(this.Command, 2, coreContent, 0, this.Command.Length - 2);
            return coreContent;
        }
    }
}

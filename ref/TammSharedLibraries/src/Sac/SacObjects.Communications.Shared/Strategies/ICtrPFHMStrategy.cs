using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SACObjects.Communications.Strategies;

public interface ICtrPFHMStrategy: ICtrBaseStrategy
{
    void SendFsostSens(byte[] passw, byte minutes);
}

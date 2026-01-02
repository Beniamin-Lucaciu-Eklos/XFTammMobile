using TammMobile.Comm.Enigma;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Comm.Tasks.Enigma
{
    public class StructuresExecution : IClearable
    {
        private Dictionary<byte, ITaskResult<EnigmaFieldBase[]>> _executedStructures;

        public StructuresExecution()
        {
            _executedStructures = new Dictionary<byte, ITaskResult<EnigmaFieldBase[]>>();
            IsEnabled = true;
        }

        public void AddWorkedStructure(byte structureID, ITaskResult<EnigmaFieldBase[]> result)
        {
            if (IsEnabled)
            {
                if (_executedStructures.ContainsKey(structureID))
                    _executedStructures.Remove(structureID);

                _executedStructures.Add(structureID, result);
            }
        }

        public bool IsStructureWorked(byte structureID)
        {
            return _executedStructures.ContainsKey(structureID);
        }

        public ITaskResult<EnigmaFieldBase[]> GetWorkedResult(byte structureID)
        {
            return _executedStructures[structureID];
        }

        public void Clear()
        {
            _executedStructures.Clear();
        }

        public bool IsEnabled { get; set; }
    }
}
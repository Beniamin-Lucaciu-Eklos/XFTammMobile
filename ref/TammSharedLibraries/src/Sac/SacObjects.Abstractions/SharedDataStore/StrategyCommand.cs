using System;

namespace SharedDataStore
{
    public class StrategyCommand
    {
        public Guid Ticket {get; set;}
        public DateTime DataRichiesta {get; set;}
        public CommandName Command {get; set;}
        public string Key { get; set; }
        public string Value { get; set; }
    }


    //public class StrategyCommandKo : StrategyCommand
    //{
    //    //Motivo fallimento
    //    public string Fre { get; set; }
    //}
}

using ProtoBuf;

namespace SharedDataStore
{
    [ProtoContract]
    public class TMR
    {
        public TMR()
        {
            x = new string[7];
        }
        [ProtoIgnore]
        public string[] x;
        [ProtoMember(1)]
        string a { get { return x[0]; } set { x[0] = value; } }
        [ProtoMember(2)]
        string b { get { return x[1]; } set { x[1] = value; } }
        [ProtoMember(3)]
        string c { get { return x[2]; } set { x[2] = value; } }
        [ProtoMember(4)]
        string d { get { return x[3]; } set { x[3] = value; } }
        [ProtoMember(5)]
        string e { get { return x[4]; } set { x[4] = value; } }
        [ProtoMember(6)]
        string f { get { return x[5]; } set { x[5] = value; } }
        [ProtoMember(7)]
        string g { get { return x[6]; } set { x[6] = value; } }
    }
}
using DBEnum;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public enum TrnDatabaseKind
    {
        Undefined,
        SqlServer,
        Oracle,
        PostgreSQL,
        SQLite
    }

    public enum TrnMapperBehaviourKind
    {
        StandardMapperBehaviour,
        StandardAnsiDefaultMapperBehaviour,
        TerranovaMapperBehaviour,
        TerranovaAnsiDefaultMapperBehaviour,
    }

    public enum TrnDataOperation
    {
        Undefined,
        Insert,
        Delete,
        Update,
        Select
    }

    public enum TrnEditMode
    {
        [DBValue("C")]
        Create,
        [DBValue("U")]
        Update,
        [DBValue("D")]
        Delete
    }
}
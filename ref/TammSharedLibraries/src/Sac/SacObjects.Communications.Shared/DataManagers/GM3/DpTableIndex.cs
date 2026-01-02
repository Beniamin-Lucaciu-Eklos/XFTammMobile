using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.Gm3ObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class DpTableIndex
    {
        private (int indexInTable, Gm3ObjectId gm3ObjectId)[] CommonObjectsIndexTable = new (int indexInTable, Gm3ObjectId gm3ObjectId)[]
        {
            (0, Gm3ObjectId.Tot1),
            (1, Gm3ObjectId.dV1),
            (2, Gm3ObjectId.Tot2),
            (3, Gm3ObjectId.dV2),
        };

        /// <summary>
        /// Ritorna l'indice della DP Table contenente l'oggetto desiderato. -1 se l'oggetto non è presente
        /// </summary>
        /// <param name="gmeObjectId"></param>
        /// <param name="gm3ObjectsTable"></param>
        /// <param name="tableName"></param>
        /// <returns></returns>
        protected int GetTableIndexFor(Gm3ObjectId gmeObjectId, (int indexInTable, Gm3ObjectId gm3ObjectId)[] gm3ObjectsTable, string tableName)
        {
            int[] indexes = gm3ObjectsTable.Where(r => r.gm3ObjectId == gmeObjectId).Select(r => r.indexInTable).ToArray();
            if (indexes == null || indexes.Length == 0)
                return -1;

            if (indexes.Length > 1)
                LoggerManager.Warn($"Found {indexes.Length} entries for object {gmeObjectId} in {tableName} Objects table");

            return indexes[0];
        }

        public virtual int GetTableIndexFor(Gm3ObjectId gmeObjectId)
        {
            return GetTableIndexFor(gmeObjectId, CommonObjectsIndexTable, "Common");
        }


        protected Gm3ObjectId GetObjectIdFor(int indexInTable, (int indexInTable, Gm3ObjectId gm3ObjectId)[] gm3ObjectsTable, string tableName)
        {
            Gm3ObjectId[] gm3Objects = gm3ObjectsTable.Where(r => r.indexInTable == indexInTable).Select(r => r.gm3ObjectId).ToArray();
            if (gm3Objects == null || gm3Objects.Length == 0)
                return Gm3ObjectId.Undefined;

            if (gm3Objects.Length > 1)
                LoggerManager.Warn($"Found {gm3Objects.Length} entries for index {indexInTable} in {tableName} Objects table");

            return gm3Objects[0];
        }


        public virtual Gm3ObjectId GetObjectIdFor(int indexInTable)
        {
            return GetObjectIdFor(indexInTable, CommonObjectsIndexTable, "Common");
        }
    }
}

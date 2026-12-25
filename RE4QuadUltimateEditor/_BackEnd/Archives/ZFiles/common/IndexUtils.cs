using Archives.ZNodes;
using SimpleEndianTypes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Archives.ZFiles.common
{
    public static class IndexUtils
    {
        public static INDEX GetNewValidIndexID<T>(Dictionary<ushort, (T Line, INDEX IndexID)> Lines)
        {
            IEnumerable<INDEX> usedIndexs = Lines.Values.Select(x => x.IndexID);

            ushort res = 0;
            while (true)
            {
                if (!usedIndexs.Contains(res))
                {
                    return res;
                }
                else
                {
                    res++;
                }
            }
        }

        public static void OnNodeChange<T>(Dictionary<ushort, (T Line, INDEX IndexID)> Lines, ZTreeNodeGroup nodeGroup)
        {
            foreach (var item in nodeGroup.Items)
            {
                if (Lines.ContainsKey(item.ObjLineRef))
                {
                    var entry = Lines[item.ObjLineRef];
                    entry.IndexID = (ushort)item.Index;
                    Lines[item.ObjLineRef] = entry;
                }
            }
        }

    }
}

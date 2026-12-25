using System.Collections.Generic;
using Re4QuadJSON;

namespace NsTheRender
{
    public class RoomInfo(RoomListObj RoomListObj, Dictionary<string, RoomModel> RoomModelDict)
    {
        public RoomListObj RoomListObj { get; private set; } = RoomListObj;
        public Dictionary<string, RoomModel> RoomModelDict { get; private set; } = RoomModelDict;

        public override string ToString()
        {
            return RoomListObj?.ToString() ?? "Null";
        }

        public override bool Equals(object obj)
        {
            return obj is RoomInfo r && r.RoomListObj.Equals(RoomListObj);
        }

        public override int GetHashCode()
        {
            return RoomListObj.GetHashCode();
        }

    }
}

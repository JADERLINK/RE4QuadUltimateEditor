using AProperty.ZDatasets;
using Archives.Interfaces;
using Re4QuadSRC.Enums;
using Archives.ZMethods;

namespace Archives.ZNodes
{
    public abstract class ZTreeNodeGroup(GroupType group) : MasterNode(group), INodeDisplayMethods, INodeMoveMethods, IGetPropDataSource
    {
        public abstract NodeDisplayMethods DisplayMethods();

        public abstract NodeMoveMethods MoveMethods();

        public abstract IsDataContent GetPropDataSource(ushort nodeObjLineRef);
    }
}

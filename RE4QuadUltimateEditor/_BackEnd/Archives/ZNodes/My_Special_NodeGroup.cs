using Archives.Interfaces;
using Re4QuadSRC.Enums;
using Archives.ZMethods;
using Archives.ZMethodsForGL;

namespace Archives.ZNodes
{
    public abstract class My_Special_NodeGroup(GroupType Group) 
        : ZTreeNodeGroup(Group), INodeDisplayMethods, INodeMoveMethods, INodeChangeAmount, IGetPropDataSource
    {
        public abstract NodeChangeAmountMethods ChangeAmountMethods();
        public abstract override NodeDisplayMethods DisplayMethods();
        public abstract override NodeMoveMethods MoveMethods();
        public abstract SpecialMethodsForGL MethodsForGL();
        public abstract ExtrasMethodsForGL ExtrasMethodsForGL();
    }
}

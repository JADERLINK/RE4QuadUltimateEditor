using System;

namespace Archives.ZMethods
{
    public class NodeChangeAmountCallbackMethods
    {
        public Action OnMoveNode { get; init; }
        public Action OnDeleteNode { get; init; }
    }
}

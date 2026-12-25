using Archives.Others;
using Re4QuadSRC.Enums;
using System.Numerics;

namespace Archives.ZNodes.TreeNode;

public interface ItemNode
{
    public void DefineNodeTextInFrame(Utf8ToWrite TextUtf8);
    public void DefineNodeFakeTextInFrame(Utf8ToWrite TextUtf8);
    public Vector4 AltForeColor();
    public GroupType Group { get; }
    public ushort ObjLineRef { get; }
    public MasterNode Parent { get; }
    public void Remove();
    public int Index { get; }
}
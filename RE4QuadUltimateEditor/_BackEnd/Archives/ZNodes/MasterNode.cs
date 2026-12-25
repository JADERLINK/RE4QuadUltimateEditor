using Archives.Others;
using Archives.ZNodes.TreeNode;
using Re4QuadSRC.Enums;
using System;
using System.Collections.Generic;
using System.Numerics;

namespace Archives.ZNodes;
public abstract class MasterNode(GroupType group) : IEquatable<MasterNode>
{
    public abstract void DefineNodeTextInFrame(Utf8ToWrite TextUtf8);

    public abstract Vector4 ForeColor();

    public GroupType Group { get; } = group;

    public List<ItemNode> Items { get; } = [];



    private static int InstanceCounter = 0;

    private readonly int InstanceID = InstanceCounter++;

    public override int GetHashCode()
    {
        return InstanceID;
    }

    public override bool Equals(object obj)
    {
        return obj is MasterNode master && master.InstanceID == InstanceID;
    }

    public bool Equals(MasterNode other)
    {
       return other.InstanceID == InstanceID;
    }

    public override string ToString()
    {
        return $"MasterNode | GroupType: {Enum.GetName(Group)} | InstanceID: {InstanceID}";
    }

}
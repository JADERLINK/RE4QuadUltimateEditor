using Archives.Interfaces;
using Archives.ZNodes;
using Archives.ZNodes.TreeNode;
using Re4QuadSRC;
using Re4QuadSRC.Enums;
using Re4QuadUtils;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Archives.AProject
{
    public class TreeView
    {
        // Nodes que aparecem no HierarchyPanel
        public List<MasterNode> Root { get; } = [];

        // lista de objetos selecionados na Treeview (Hashcode, (ItemNode, SelectedObject, SubObjTypeArrBuffer))
        public Dictionary<int, (ItemNode Node, SelectedObject Obj, SubObjTypeArrBuffer Sub)> SelectedNodes { get; } = [];
        
        // o ultimo node/objeto selecionado
        public ItemNode LastSelectedNode { get; set; } = null;

        public SelectedObject? LastSelectedObj { get; set; } = null;

        public SubObjType? LastSelectedSubObjType { get; set; } = null;

        public void FullSelectedClear() 
        {
            SelectedNodes.Clear();
            LastSelectedNode = null;
            LastSelectedObj = null;
            LastSelectedSubObjType = null;
        }

        public void ChangeSelectedNode(ItemNode node, SelectedObject obj, SubObjType sub, bool control, bool fromNodeList)
        {
            if (control)
            {
                // NODE
                if (SelectedNodes.ContainsKey(node.GetHashCode()))
                {
                    var cont = SelectedNodes[node.GetHashCode()];
                    if (cont.Obj.SubObjectType.HasFlagFast(obj.SubObjectType)) //verifica se tem essa flag
                    {
                        cont.Obj.SubObjectType -= obj.SubObjectType; //remove a flag
                        cont.Sub.Remove(sub);
                    }
                    else
                    {
                        cont.Obj.SubObjectType |= obj.SubObjectType; // adiciona a flag
                        cont.Sub.Add(sub);
                    }

                    SelectedNodes[node.GetHashCode()] = cont;

                    if (cont.Obj.SubObjectType == SelectedSubObjType.NONE || fromNodeList) // se não tiver mais nenhuma flag ou for fromNodeList
                    {
                        SelectedNodes.Remove(node.GetHashCode());
                        if (SelectedNodes.Count > 0)
                        {
                            var last = SelectedNodes.Last().Value;
                            LastSelectedNode = last.Node;
                            LastSelectedObj = last.Obj;
                            LastSelectedSubObjType = last.Sub.GetLast();
                        }
                        else
                        {
                            LastSelectedNode = null;
                            LastSelectedObj = null;
                            LastSelectedSubObjType = null;
                        }
                    }
                    else  // se não for fromNodeList e não estiver vazio, seleciona ele
                    {
                        LastSelectedNode = cont.Node;
                        LastSelectedObj = cont.Obj;
                        LastSelectedSubObjType = cont.Sub.GetLast();
                    }
                   
                }
                else // e for control e não contiver
                {
                    LastSelectedNode = node;
                    LastSelectedObj = obj;
                    LastSelectedSubObjType = sub;
                    SelectedNodes.Add(node.GetHashCode(), (node, obj, new SubObjTypeArrBuffer(sub)));
                }

            }
            else // single mode
            {
                // NODE
                LastSelectedNode = node;
                LastSelectedObj = obj;
                LastSelectedSubObjType = sub;
                SelectedNodes.Clear();
                SelectedNodes.Add(node.GetHashCode(), (node, obj, new SubObjTypeArrBuffer(sub)));
            }

        }

        public ItemNode GetPreviusNodeToSelect()
        {
            if (LastSelectedNode == null) { return null; }

            MasterNode master = LastSelectedNode.Parent;
            int previusIndex = master.Items.IndexOf(LastSelectedNode) -1;
            if (previusIndex > -1)
            {
                return master.Items[previusIndex];
            }

            int previusMaster = Root.IndexOf(master) -1;

            while (previusMaster > -1) 
            {
                MasterNode master2 = Root[previusMaster];
                if (master2.Items.Count != 0)
                {
                    return master2.Items[master2.Items.Count - 1];
                }
                previusMaster--;
            }
           
            return null;
        }

        public ItemNode GetNextNodeToSelect()
        {
            if (LastSelectedNode == null) { return null; }

            MasterNode master = LastSelectedNode.Parent;
            int nextIndex = master.Items.IndexOf(LastSelectedNode) + 1;
            if (nextIndex < master.Items.Count)
            {
                return master.Items[nextIndex];
            }

            int nextMaster = Root.IndexOf(master) + 1;
            while (nextMaster < Root.Count)
            {
                MasterNode master2 = Root[nextMaster];
                if (master2.Items.Count != 0)
                {
                    return master2.Items[0];
                }
                nextMaster++;
            }

            return null;
        }

        public void UpdateSubObjTypeFromSelectedNodes() 
        {
            foreach (var key in SelectedNodes.Keys)
            {
                var cont = SceneManager.SelectedTreeView.SelectedNodes[key];
                if (cont.Node.Parent is INodeMoveMethods nmm)
                {
                    var allowed = nmm.MoveMethods().ReturnAllowedSubObjType(cont.Node.ObjLineRef);
                    SelectedSubObjType selecteds = SelectedSubObjType.NONE;

                    SubObjTypeArrBuffer newArrBuffer = new SubObjTypeArrBuffer();

                    int count = cont.Sub.Count();
                    for (int i = 0; i < count; i++)
                    {
                        var sub = Utils.SubObjType_To_SelectedObjectType(cont.Sub[i]);
                        if (allowed.HasFlagFast(sub))
                        {
                            selecteds |= sub;
                            newArrBuffer.Add(cont.Sub[i]);
                        }
                    }

                    if (selecteds == SelectedSubObjType.NONE)
                    {
                        if ((allowed & SelectedSubObjType.MAIN_OBJ) == SelectedSubObjType.MAIN_OBJ)
                        {
                            selecteds = SelectedSubObjType.MAIN_OBJ;
                            newArrBuffer = new SubObjTypeArrBuffer(SubObjType.MAIN_OBJ);
                        }
                        else if ((allowed & SelectedSubObjType.__SECOND_OBJ) == SelectedSubObjType.__SECOND_OBJ)
                        {
                            selecteds = SelectedSubObjType.__SECOND_OBJ;
                            newArrBuffer = new SubObjTypeArrBuffer(SubObjType.__SECOND_OBJ);
                        }
                        else if ((allowed & SelectedSubObjType.__SPECIAL_ITEM) == SelectedSubObjType.__SPECIAL_ITEM)
                        {
                            selecteds = SelectedSubObjType.__SPECIAL_ITEM;
                            newArrBuffer = new SubObjTypeArrBuffer(SubObjType.__SPECIAL_ITEM);
                        }
                        else 
                        {
                            selecteds = SelectedSubObjType.NONE;
                            newArrBuffer = new SubObjTypeArrBuffer();
                        }
                    }


                    cont.Obj.SubObjectType = selecteds;
                    cont.Sub = newArrBuffer;

                }
                SceneManager.SelectedTreeView.SelectedNodes[key] = cont;
            }

            if (LastSelectedNode?.Parent is INodeMoveMethods _nmm && LastSelectedObj.HasValue && LastSelectedSubObjType.HasValue)
            {
                var allowed = _nmm.MoveMethods().ReturnAllowedSubObjType(LastSelectedNode.ObjLineRef);

                SelectedSubObjType selecteds = allowed & LastSelectedObj.Value.SubObjectType;

                if (selecteds == SelectedSubObjType.NONE)
                {
                    if ((allowed & SelectedSubObjType.MAIN_OBJ) == SelectedSubObjType.MAIN_OBJ)
                    {
                        selecteds = SelectedSubObjType.MAIN_OBJ;
                    }
                    else if ((allowed & SelectedSubObjType.__SECOND_OBJ) == SelectedSubObjType.__SECOND_OBJ)
                    {
                        selecteds = SelectedSubObjType.__SECOND_OBJ;
                    }
                    else if ((allowed & SelectedSubObjType.__SPECIAL_ITEM) == SelectedSubObjType.__SPECIAL_ITEM)
                    {
                        selecteds = SelectedSubObjType.__SPECIAL_ITEM;
                    }
                    else
                    {
                        selecteds = SelectedSubObjType.NONE;
                    }
                }

                var sub = Utils.SubObjType_To_SelectedObjectType(LastSelectedSubObjType.Value);
                if (selecteds.HasFlagFast(sub) == false || LastSelectedSubObjType.Value == SubObjType.___NULL)
                {
                    if ((allowed & SelectedSubObjType.MAIN_OBJ) == SelectedSubObjType.MAIN_OBJ)
                    {
                        LastSelectedSubObjType = SubObjType.MAIN_OBJ;
                    }
                    else if ((allowed & SelectedSubObjType.__SECOND_OBJ) == SelectedSubObjType.__SECOND_OBJ)
                    {
                        LastSelectedSubObjType = SubObjType.__SECOND_OBJ;
                    }
                    else if ((allowed & SelectedSubObjType.__SPECIAL_ITEM) == SelectedSubObjType.__SPECIAL_ITEM)
                    {
                        LastSelectedSubObjType = SubObjType.__SPECIAL_ITEM;
                    }
                    else
                    {
                        LastSelectedSubObjType = SubObjType.___NULL;
                    }
                }

                var lastSelectedObj = LastSelectedObj.Value;
                lastSelectedObj.SubObjectType = selecteds;
                LastSelectedObj = lastSelectedObj;
            }

        }
    }

    public struct SelectedObject(SelectedSubObjType subObjectType, GroupType groupType, ushort internalID) : IEquatable<SelectedObject>
    {
        public SelectedSubObjType SubObjectType = subObjectType;
        public GroupType GroupType = groupType;
        public ushort InternalID = internalID;

        public override readonly bool Equals(object obj)
        {
            return obj is SelectedObject @object && Equals(@object);
        }

        public readonly bool Equals(SelectedObject other)
        {
            return SubObjectType == other.SubObjectType &&
                   GroupType == other.GroupType &&
                   InternalID == other.InternalID;
        }

        public override readonly int GetHashCode()
        {
            return HashCode.Combine(SubObjectType, GroupType, InternalID);
        }
        public static bool operator ==(SelectedObject left, SelectedObject right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(SelectedObject left, SelectedObject right)
        {
            return !(left == right);
        }
    }
}

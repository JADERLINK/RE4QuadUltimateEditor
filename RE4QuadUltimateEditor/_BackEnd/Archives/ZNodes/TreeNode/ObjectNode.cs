using Archives.Interfaces;
using Archives.Others;
using Archives.ZNodes.TreeNode;
using Re4QuadSRC.Enums;
using System;

namespace Archives.ZNodes
{
    /// <summary>
    /// <para>classe que representa os objetos, é usado no treeView;</para>
    /// </summary>
    public class ObjectNode : ItemNode, IEquatable<ObjectNode>, NsCamera.IObjectNode
    {
        public static ObjectNode CreateNewInstance(GroupType group, ushort objLineRef, MasterNode master) 
        {
            ObjectNode o = new ObjectNode()
            {
                Group = group,
                ObjLineRef = objLineRef,
                Parent = master
            };
            return o;
        }

        protected ObjectNode() : base() {}

        public GroupType Group { get; protected init; }

        public ushort ObjLineRef { get; protected init; }

        public MasterNode Parent { get; protected init; }

        /// <summary>
        /// Define o texto do node no frame atual;
        /// </summary>
        public void DefineNodeTextInFrame(Utf8ToWrite text)
        {
            text.Clear();
            if (Parent is INodeDisplayMethods parent && parent?.DisplayMethods()?.DefineNodeText != null)
            {
                parent.DisplayMethods()?.DefineNodeText?.Invoke(ObjLineRef, text);
            }
            else
            {
                text.WriteText("ErrorText "u8).WriteDec(ObjLineRef).WriteText(" GroupType "u8).WriteHex(((byte)Group));
            }
        }

        /// <summary>
        /// atualiza a cor para o node;
        /// </summary>
        public SysVector4 AltForeColor()
        {
            if (Parent is INodeDisplayMethods parent && parent?.DisplayMethods()?.GetNodeColor != null)
            {
                return parent.DisplayMethods()?.GetNodeColor?.Invoke(ObjLineRef) ?? new SysVector4(0, 0, 0, 1);
            }

            return new SysVector4(0, 0, 0, 1);
        }

        /// <summary>
        /// Define o texto não visivel do node no frame atual;
        /// </summary>
        public void DefineNodeFakeTextInFrame(Utf8ToWrite text)
        {
            text.Clear();
            if (Parent is INodeDisplayMethods parent && parent?.DisplayMethods()?.DefineFakeNodeText != null)
            {
                parent.DisplayMethods()?.DefineFakeNodeText?.Invoke(ObjLineRef, text);
            }
        }


        #region camera methods

        /// <summary>
        /// retorna o posição do objeto para ser usada na camera orbit
        /// </summary>
        public OtkVector3 GetObjPosition_ToCamera(byte SubObjType) 
        {
            if (Parent is INodeMoveMethods parent)
            {
                return parent.MoveMethods()?.GetObjPostion_ToCamera?.Invoke(ObjLineRef, (SubObjType)SubObjType) ?? OtkVector3.Zero;
            }
            return OtkVector3.Zero;
        }

        /// <summary>
        /// retorna o angulo do objeto para ser usada na camera orbit
        /// </summary>
        public float GetObjAngleY_ToCamera(byte SubObjType)
        {
            if (Parent is INodeMoveMethods parent)
            {
                return parent.MoveMethods()?.GetObjAngleY_ToCamera?.Invoke(ObjLineRef, (SubObjType)SubObjType) ?? 0f;
            }
            return 0f;
        }
        #endregion

        public int HashCodeID { get { return (int)(((uint)Group * 0x10000) + ObjLineRef); } }

        public override int GetHashCode()
        {
            return HashCodeID;
        }

        public override bool Equals(object obj)
        {
            return (obj is ObjectNode fast && fast.HashCodeID == HashCodeID);
        }

        public bool Equals(ObjectNode other)
        {
            return other.HashCodeID == HashCodeID;
        }

        public void Remove()
        {
            Parent.Items.Remove(this);
        }

        public int Index => Parent?.Items.IndexOf(this) ?? -1;
    }
}

using AProperty.ZDatasets;
using Archives.Others;
using Archives.ZFiles.common;
using Archives.ZMethods;
using Archives.ZMethodsForGL;
using Archives.ZStructs;
using GuiControl;
using Re4QuadSRC;
using Re4QuadSRC.Enums;
using Re4QuadUtils;
using SimpleEndianBinaryIO;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Archives.ZFiles
{
    /// <summary>
    /// arquivo customizado do quad
    /// </summary>
    public sealed class File_QuadCustom
    {
        /// <summary>
        /// <para>para simplificar cada entry do meu arquivo é um byte array</para>
        /// <para>Segue a baixo a difinição de cada campo</para>
        /// <para>offset[0x00] a offset[0x2F] byte[48] triggerZone</para>
        /// <para>offset[0x30] a offset[0x3B] byte[12] position X Y Z</para>
        /// <para>offset[0x3C] a offset[0x47] byte[12] angle X Y Z</para>
        /// <para>offset[0x48] a offset[0x53] byte[12] scale X Y Z</para>
        /// <para>offset[0x54] a offset[0x57] uint valor Id do modelo a ser renderizado</para>
        /// <para>offset[0x58] a offset[0x5A] byte[3] color RGB</para>
        /// <para>offset[0x5B] byte[1] status, sendo:</para>
        /// <para>00: point desabilitado não renderiza</para>
        /// <para>01: habilitado renderiza modelo padrão (Arrow)</para>
        /// <para>02: habilitado renderiza modelo personalizado</para>
        /// </summary>
        public Dictionary<ushort, QuadCustom_LineEntry> Lines { get; }
        /// <summary>
        /// Para cada linha é posivel escrever um texto
        /// </summary>
        public Dictionary<ushort, Utf8ToWrite> Texts { get; }
        /// <summary>
        /// Id para ser usado para adicionar novas linhas;
        /// </summary>
        public ushort IdForNewLine = 0;

        public File_QuadCustom()
        {
            Lines = [];
            Texts = [];
            IdForNewLine = 0;

            DisplayMethods = new NodeDisplayMethods
            {
                DefineNodeText = DefineNodeText,
                DefineFakeNodeText = DefineFakeNodeText,
                GetNodeColor = GetNodeColor
            };

            ChangeAmountMethods = new NodeChangeAmountMethods
            {
                AddNewLineID = AddNewLineID,
                RemoveLineID = RemoveLineID
            };

            MoveMethods = new NodeMoveMethods
            {
                GetObjPostion_ToCamera = GetObjPostion_ToCamera,
                GetObjAngleY_ToCamera = GetObjAngleY_ToCamera,
                ReturnVector3ToMove = ReturnVector3ToMove,
                SetVector3ToMove = SetVector3ToMove,
                ReturnMatrix4ToGizmo = ReturnMatrix4ToGizmo,
                ReturnMoveCapacity = ReturnMoveCapacity,
                ReturnMoveTriggerZone = ReturnMoveTriggerZone,
                SetMoveTriggerZone = SetMoveTriggerZone,
                ReturnAllowedSubObjType = ReturnAllowedSubObjType,
            };

            MethodsForGL = new QuadCustomMethodsForGL
            {
                GetQuadCustomPointStatus = GetQuadCustomPointStatus,
                GetPointModelID = ReturnPointModelID,
                GetScale = GetScale,
                GetAngle = GetAngle,
                GetPosition = GetPosition,
                GetCustomColor = GetCustomColor,
                GetTriggerZoneMatrix4 = GetTriggerZoneMatrix4,
                GetZoneCategory = GetSpecialZoneCategory
            };

            AdvancedProps = new AdvancedProps_QuadCustom();
            _ = new Set_Base_AdvancedProps<QuadCustom_LineEntry>((ushort ID) => Lines[ID], AdvancedProps);
            AdvancedProps.ReturnObjectName = ReturnObjectName;
        }

        /// <summary>
        /// classe com os metodos responsaveis pelo oque sera exibido no node;
        /// </summary>
        public NodeDisplayMethods DisplayMethods { get; }

        /// <summary>
        ///  classe com os metodos responsaveis pela movimentação dos objetos e da camera
        /// </summary>
        public NodeMoveMethods MoveMethods { get; }

        /// <summary>
        /// Classe com os metodos para o GL
        /// </summary>
        public QuadCustomMethodsForGL MethodsForGL { get; }

        /// <summary>
        /// Classe com os metodos responsaveis para adicinar e remover linhas/lines
        /// </summary>
        public NodeChangeAmountMethods ChangeAmountMethods { get; }

        /// <summary>
        /// metodo para as propriedades avançadas
        /// </summary>
        public AdvancedProps_QuadCustom AdvancedProps { get; }


        //metodos:
        #region metodos para os Nodes

        // texto do treeNode
        private void DefineNodeText(ushort ID, Utf8ToWrite text)
        {
            if (Globals.TreeNodeInHierarchy && Globals.TreeNodeRenderHexValues && Lines.TryGetValue(ID, out QuadCustom_LineEntry value1))
            {
                text.WriteBytesHexWithUnderline(value1.AsSpan());
            }
            else if (Texts.TryGetValue(ID, out var value2))
            {
                text.WriteText("Quad Custom: "u8).WriteText(value2.GetUsedSpace());
            }
            else
            {
                text.WriteText("Error Getting Name From InternalID "u8).WriteDec(ID);
            }
        }

        private void DefineFakeNodeText(ushort ID, Utf8ToWrite text)
        {
            if (Globals.TreeNodeInHierarchy && Globals.TreeNodeRenderHexValues && Lines.ContainsKey(ID))
            {
                text.WriteBytesHexWithUnderlineFake(Lines[ID].AsSpan().Length);
            }
        }

        private SysVector4 GetNodeColor(ushort ID)
        {
            if (!Globals.RenderFileQuadCustom)
            {
                return MyStyle.NodeColorHided;
            }
            return MyStyle.NodeColorEntry;
        }

        private ushort AddNewLineID(byte initType)
        {
            ushort newID = Utils.GetNewIdForNewLine(ref IdForNewLine, () => Lines);

            byte[] content = new byte[ZFileConsts.QuadCustomLineArrayLength];

            content[0x00] = 0x01; // fixed 0x01
            content[0x01] = 0x01; // triggerZone Category

            // trigger Zone height2, float 1000
            content[0x0A] = 0x7A;
            content[0x0B] = 0x44;

            // trigger Zone more scale, float 750
            content[0x0D] = 0x80;
            content[0x0E] = 0x3B;
            content[0x0F] = 0x44;

            //C47A0000 = -1000
            //447A0000 = +1000

            //TZC0.X  +
            content[0x11] = 0x80;
            content[0x12] = 0x3B;
            content[0x13] = 0x44;
            //TZC0.Z  +
            content[0x15] = 0x80;
            content[0x16] = 0x3B;
            content[0x17] = 0x44;

            //TZC1.X  +
            content[0x19] = 0x80;
            content[0x1A] = 0x3B;
            content[0x1B] = 0xC4;
            //TZC1.Z  -
            content[0x1D] = 0x80;
            content[0x1E] = 0x3B;
            content[0x1F] = 0x44;

            //TZC2.X  -
            content[0x21] = 0x80;
            content[0x22] = 0x3B;
            content[0x23] = 0xC4;
            //TZC2.Z  -
            content[0x25] = 0x80;
            content[0x26] = 0x3B;
            content[0x27] = 0xC4;

            //TZC3.X  -
            content[0x29] = 0x80;
            content[0x2A] = 0x3B;
            content[0x2B] = 0x44;
            //TZC3.Z  +
            content[0x2D] = 0x80;
            content[0x2E] = 0x3B;
            content[0x2F] = 0xC4;

            //3F800000 = 1.0

            //scaleX
            content[0x4A] = 0x80;
            content[0x4B] = 0x3F;

            //scaleY
            content[0x4E] = 0x80;
            content[0x4F] = 0x3F;

            //scaleZ
            content[0x52] = 0x80;
            content[0x53] = 0x3F;

            // custom color
            content[0x58] = (byte)(Globals.GL_ColorQuadCustom.X * 255);
            content[0x59] = (byte)(Globals.GL_ColorQuadCustom.Y * 255);
            content[0x5A] = (byte)(Globals.GL_ColorQuadCustom.Z * 255);

            //enable (pointer)
            content[0x5B] = 0x01;

            Utf8ToWrite utf8 = new Utf8ToWrite(ZFileConsts.QuadCustomTextLength + 1);
            utf8.WriteText("Unnamed Object ").WriteDec(newID);

            Lines.Add(newID, new QuadCustom_LineEntry(newID, content));
            Texts.Add(newID, utf8);
            return newID;
        }

        private void RemoveLineID(ushort ID)
        {
            Lines.Remove(ID);
            Texts.Remove(ID);
        }

        #endregion

        #region metodos para o GL

        private OtkVector3 GetScale(ushort ID)
        {
            return new OtkVector3(ReturnScaleX(ID), ReturnScaleY(ID), ReturnScaleZ(ID));
        }


        private OtkVector3 GetPosition(ushort ID)
        {
            return new OtkVector3(ReturnPositionX(ID) / 100f, ReturnPositionY(ID) / 100f, ReturnPositionZ(ID) / 100f);
        }

        private OtkMatrix4 GetAngle(ushort ID)
        {
            //ordem correta: XYZ
            return OtkMatrix4.CreateRotationX(ReturnAngleX(ID)) * OtkMatrix4.CreateRotationY(ReturnAngleY(ID)) * OtkMatrix4.CreateRotationZ(ReturnAngleZ(ID)); // OK
        }

        private OtkVector4 GetCustomColor(ushort ID)
        {
            var c = Lines[ID].Value.Color_RGB__QuadCustom.GetValue();
            return new OtkVector4(c[0] / 255f, c[1] / 255f, c[2] / 255f, 1f);
        }

        #endregion


        #region property position angle scale

        // floats

        private float ReturnScaleX(ushort ID)
        {
            return Lines[ID].Value.Scale.QuadCustom_Scale_X.GetFloat(Endianness.LittleEndian);
        }

        private float ReturnScaleY(ushort ID)
        {
            return Lines[ID].Value.Scale.QuadCustom_Scale_Y.GetFloat(Endianness.LittleEndian);
        }

        private float ReturnScaleZ(ushort ID)
        {
            return Lines[ID].Value.Scale.QuadCustom_Scale_Z.GetFloat(Endianness.LittleEndian);
        }

        private float ReturnAngleX(ushort ID)
        {
            return Lines[ID].Value.Angle.QuadCustom_Angle_X.GetFloat(Endianness.LittleEndian);
        }

        private float ReturnAngleY(ushort ID)
        {
            return Lines[ID].Value.Angle.QuadCustom_Angle_Y.GetFloat(Endianness.LittleEndian);
        }

        private float ReturnAngleZ(ushort ID)
        {
            return Lines[ID].Value.Angle.QuadCustom_Angle_Z.GetFloat(Endianness.LittleEndian);
        }

        private float ReturnPositionX(ushort ID)
        {
            return Lines[ID].Value.Position.Object_Position_X.GetFloat(Endianness.LittleEndian);
        }

        private float ReturnPositionY(ushort ID)
        {
            return Lines[ID].Value.Position.Object_Position_Y.GetFloat(Endianness.LittleEndian);
        }

        private float ReturnPositionZ(ushort ID)
        {
            return Lines[ID].Value.Position.Object_Position_Z.GetFloat(Endianness.LittleEndian);
        }

        // sets

        private void SetScaleX(ushort ID, float value)
        {
            Lines[ID].Value.Scale.QuadCustom_Scale_X.SetFloat(value, Endianness.LittleEndian);
        }

        private void SetScaleY(ushort ID, float value)
        {
            Lines[ID].Value.Scale.QuadCustom_Scale_Y.SetFloat(value, Endianness.LittleEndian);
        }

        private void SetScaleZ(ushort ID, float value)
        {
            Lines[ID].Value.Scale.QuadCustom_Scale_Z.SetFloat(value, Endianness.LittleEndian);
        }

        private void SetAngleX(ushort ID, float value)
        {
            Lines[ID].Value.Angle.QuadCustom_Angle_X.SetFloat(value, Endianness.LittleEndian);
        }

        private void SetAngleY(ushort ID, float value)
        {
            Lines[ID].Value.Angle.QuadCustom_Angle_Y.SetFloat(value, Endianness.LittleEndian);
        }

        private void SetAngleZ(ushort ID, float value)
        {
            Lines[ID].Value.Angle.QuadCustom_Angle_Z.SetFloat(value, Endianness.LittleEndian);
        }

        private void SetPositionX(ushort ID, float value)
        {
            Lines[ID].Value.Position.Object_Position_X.SetFloat(value, Endianness.LittleEndian);
        }

        private void SetPositionY(ushort ID, float value)
        {
            Lines[ID].Value.Position.Object_Position_Y.SetFloat(value, Endianness.LittleEndian);
        }

        private void SetPositionZ(ushort ID, float value)
        {
            Lines[ID].Value.Position.Object_Position_Z.SetFloat(value, Endianness.LittleEndian);
        }


        #endregion

        #region property outros

        private Utf8ToWrite ReturnObjectName(ushort ID)
        {
            if (Texts.TryGetValue(ID, out var value))
            {
                return value;
            }

            Utf8ToWrite utf8 = new Utf8ToWrite(ZFileConsts.QuadCustomTextLength + 1);
            utf8.WriteText("Unnamed Object ").WriteDec(ID);
            return  utf8;
        }

        private uint ReturnPointModelID(ushort ID)
        {
            return Lines[ID].Value.PointModelID__QuadCustom.GetValue(Endianness.LittleEndian);
        }

        private QuadCustomPointStatus GetQuadCustomPointStatus(ushort ID)
        {
            byte status = Lines[ID].Value.PointStatus__QuadCustom;
            if (status < 3)
            {
                return (QuadCustomPointStatus)status;
            }
            return QuadCustomPointStatus.AnotherValue;
        }

        #endregion

        #region move metodos

        private OtkVector3 GetObjPostion_ToCamera(ushort ID, SubObjType SubObj)
        {
            OtkVector3 position = OtkVector3.Zero;
            if (SubObj == SubObjType.__SPECIAL_ITEM)
            {
                position = GetPosition(ID);
                Utils.ToCameraCheckValue(ref position);
            }
            else
            {
                position = Lines[ID].GetTriggerZonePos_ToCamera(SubObj);
            }

            return position;
        }

        private float GetObjAngleY_ToCamera(ushort ID, SubObjType SubObj)
        {
            float AngleY = 0f;
            if (SubObj == SubObjType.__SPECIAL_ITEM)
            {
                AngleY = ReturnAngleY(ID);
                Utils.ToCameraCheckValue(ref AngleY);
            }
            return AngleY;
        }

        private SelectedSubObjType ReturnAllowedSubObjType(ushort ID)
        {
            var cat = Lines[ID].GetSpecialZoneCategory();
            SelectedSubObjType val = TriggerZoneManipulate.GetTriggerZoneAllowedSubObjType(cat);

            QuadCustomPointStatus status = GetQuadCustomPointStatus(ID);
            if (status == QuadCustomPointStatus.ArrowPoint01 || status == QuadCustomPointStatus.CustomModel02)
            {
                val |= SelectedSubObjType.__SPECIAL_ITEM;
            }
            return val;
        }

        private (MoveCombo combo, MoveCapacity capacity) ReturnMoveCapacity(ushort ID, SelectedSubObjType selecteds)
        {
            MoveCombo combo = MoveCombo.None;
            MoveCapacity capacity = MoveCapacity.None;

            var tzType = Lines[ID].GetSpecialZoneCategory();

            if (tzType == TriggerZoneCategory.Category01)
            {
                combo |= MoveCombo.Node_TriggerZone | MoveCombo.TriggerZone_01;
            }
            else if (tzType == TriggerZoneCategory.Category02)
            {
                combo |= MoveCombo.Node_TriggerZone | MoveCombo.TriggerZone_02;
            }

            QuadCustomPointStatus status = GetQuadCustomPointStatus(ID);

            if (status == QuadCustomPointStatus.ArrowPoint01 || status == QuadCustomPointStatus.CustomModel02)
            {
                combo |= MoveCombo.Node_QuadCustom_OBJ;
                capacity |= MoveCapacity.__HasPosition | MoveCapacity.__HasAngleAll | MoveCapacity.__HasScaleAll | MoveCapacity.__It_is_a_OBJ_Type | MoveCapacity.__HasSelected__SPECIAL_ITEM;
            }

            if (combo == MoveCombo.None)
            {
                combo |= MoveCombo.DisableMoveObject;
            }

            if (selecteds.HasAtLeastOneFlagFast(SelectedSubObjType.__SPECIAL_ITEM)
             && selecteds.HasAtLeastOneFlagFast(SelectedSubObjType.MAIN_OBJ
             | SelectedSubObjType.__TRIGGERZONE_CORNER_0
             | SelectedSubObjType.__TRIGGERZONE_CORNER_1
             | SelectedSubObjType.__TRIGGERZONE_CORNER_2
             | SelectedSubObjType.__TRIGGERZONE_CORNER_3
             | SelectedSubObjType.__TRIGGERZONE_FLOOR
             | SelectedSubObjType.__TRIGGERZONE_TOP
             | SelectedSubObjType.__TRIGGERZONE_WALL_01
             | SelectedSubObjType.__TRIGGERZONE_WALL_12
             | SelectedSubObjType.__TRIGGERZONE_WALL_23
             | SelectedSubObjType.__TRIGGERZONE_WALL_30
             ))
            {
                capacity |= MoveCapacity.__HasTzWithObj;
            }

            capacity |= TriggerZoneManipulate.GetTriggerZoneCapacity(selecteds);

            return (combo, capacity);
        }

        private MoveTriggerZone ReturnMoveTriggerZone(ushort ID)
        {
            return Lines[ID].ReturnMoveTriggerZone();
        }

        private void SetMoveTriggerZone(ushort ID, MoveTriggerZone mtz)
        {
            Lines[ID].SetMoveMoveTriggerZone(mtz);
        }

        private OtkVector3 ReturnVector3ToMove(ushort ID, WhatToMove move, SubObjToEdit subObj)
        {
            if (move == WhatToMove.POSITION && subObj == SubObjToEdit.__SPECIAL_ITEM)
            {
                OtkVector3 pos = new OtkVector3(ReturnPositionX(ID) / 100f, ReturnPositionY(ID) / 100f, ReturnPositionZ(ID) / 100f);
                Utils.ToMoveCheckLimits(ref pos);
                return pos;
            }
            else if (move == WhatToMove.ANGLE && subObj == SubObjToEdit.__SPECIAL_ITEM)
            {
                OtkVector3 rot = new OtkVector3(ReturnAngleX(ID), ReturnAngleY(ID), ReturnAngleZ(ID));
                Utils.ToMoveCheckLimits(ref rot);
                return rot;
            }
            else if (move == WhatToMove.SCALE && subObj == SubObjToEdit.__SPECIAL_ITEM)
            {
                OtkVector3 scale = new OtkVector3(ReturnScaleX(ID), ReturnScaleY(ID), ReturnScaleZ(ID));
                Utils.ToMoveCheckLimits(ref scale);
                return scale;
            }
            else if (TriggerZoneManipulate.ReturnVector3ToMove(move, subObj, Lines[ID].ReturnMoveTriggerZone(), out var vec3) && vec3.HasValue)
            {
                return vec3.Value;
            }

            return OtkVector3.Zero;
        }

        private void SetVector3ToMove(ushort ID, WhatToMove move, SelectedSubObjType subObj, bool IsRelative, OtkVector3 value)
        {
            if (move == WhatToMove.POSITION && subObj.HasFlagFast(SelectedSubObjType.__SPECIAL_ITEM))
            {
                float pX;
                float pY;
                float pZ;

                if (IsRelative)
                {
                    pX = ReturnPositionX(ID) + (value.X * 100f);
                    pY = ReturnPositionY(ID) + (value.Y * 100f);
                    pZ = ReturnPositionZ(ID) + (value.Z * 100f);
                }
                else
                {
                    pX = value.X * 100f;
                    pY = value.Y * 100f;
                    pZ = value.Z * 100f;
                }

                SetPositionX(ID, pX);
                SetPositionY(ID, pY);
                SetPositionZ(ID, pZ);
            }
            else if (move == WhatToMove.ANGLE && subObj.HasFlagFast(SelectedSubObjType.__SPECIAL_ITEM))
            {
                float aX;
                float aY;
                float aZ;

                if (IsRelative)
                {
                    aX = ReturnAngleX(ID) + value.X;
                    aY = ReturnAngleY(ID) + value.Y;
                    aZ = ReturnAngleZ(ID) + value.Z;
                }
                else
                {
                    aX = value.X;
                    aY = value.Y;
                    aZ = value.Z;
                }

                SetAngleX(ID, aX);
                SetAngleY(ID, aY);
                SetAngleZ(ID, aZ);
            }
            else if (move == WhatToMove.SCALE && subObj.HasFlagFast(SelectedSubObjType.__SPECIAL_ITEM))
            {
                float sX;
                float sY;
                float sZ;

                if (IsRelative)
                {
                    sX = ReturnScaleX(ID) + value.X;
                    sY = ReturnScaleY(ID) + value.Y;
                    sZ = ReturnScaleZ(ID) + value.Z;
                }
                else
                {
                    sX = value.X;
                    sY = value.Y;
                    sZ = value.Z;
                }

                SetScaleX(ID, sX);
                SetScaleY(ID, sY);
                SetScaleZ(ID, sZ);
            }

            // TriggerZone
            if (subObj.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_TRIGGERZONE_PARTS))
            {
                var tzType = Lines[ID].GetSpecialZoneCategory();
                var mtz = Lines[ID].ReturnMoveTriggerZone();
                if (TriggerZoneManipulate.SetVector3ToMove(move, subObj, IsRelative, tzType, value, ref mtz))
                {
                    Lines[ID].SetMoveMoveTriggerZone(mtz);
                }
            }

        }

        private OtkMatrix4 ReturnMatrix4ToGizmo(ushort ID, SubObjToEdit subObj)
        {
            if (subObj == SubObjToEdit.__SPECIAL_ITEM)
            {
                OtkVector3 pos = new OtkVector3(ReturnPositionX(ID) / 100f, ReturnPositionY(ID) / 100f, ReturnPositionZ(ID) / 100f);
                Utils.ToMoveCheckLimits(ref pos);
                OtkVector3 rot = new OtkVector3(ReturnAngleX(ID), ReturnAngleY(ID), ReturnAngleZ(ID));
                Utils.ToMoveCheckLimits(ref rot);
                OtkVector3 scale = new OtkVector3(ReturnScaleX(ID), ReturnScaleY(ID), ReturnScaleZ(ID));
                Utils.ToMoveCheckLimits(ref scale);

                return OtkMatrix4.CreateScale(scale) *
                       OtkMatrix4.CreateRotationX(rot.X) * OtkMatrix4.CreateRotationY(rot.Y) * OtkMatrix4.CreateRotationZ(rot.Z) *
                       OtkMatrix4.CreateTranslation(pos);
            }
            else if (TriggerZoneManipulate.ReturnMatrix4ToGizmo(subObj, Lines[ID].ReturnMoveTriggerZone(), out var mat4) && mat4.HasValue)
            {
                return mat4.Value;
            }

            return OtkMatrix4.Identity;
        }


        #endregion

        #region TriggerZone MethodsForGL

        private TriggerZoneCategory GetSpecialZoneCategory(ushort ID)
        {
            return Lines[ID].GetSpecialZoneCategory();
        }

        private OtkMatrix4 GetTriggerZoneMatrix4(ushort ID)
        {
            return Lines[ID].GetTriggerZoneMatrix4();
        }
        #endregion

        public IsDataContent GetPropDataSource(ushort LineID)
        {
            return new QuadCustom_DataContent((Utf8ToWrite text) => DefineNodeText(LineID, text), Lines[LineID], AdvancedProps);
        }

    }

    public sealed unsafe class QuadCustom_LineEntry : Box<QuadCustom_LineStruct>, IZ__Line
    {
        private const int MAX_LINE_LENGTH = ZFileConsts.QuadCustomLineArrayLength;

        public ushort InternalLineID { get; }

        public unsafe QuadCustom_LineEntry(ushort InternalLineID, ReadOnlySpan<byte> init)
        {
            this.InternalLineID = InternalLineID;
            Z__SetLine_AnyOffset(0, init);
        }

        #region full line
        public ReadOnlySpan<byte> AsSpan()
        {
            return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in Value.FullArray[0]), MAX_LINE_LENGTH);
        }

        public int Z__ReturnLineHasFillMe(Span<byte> fillMe)
        {
            for (int i = 0; i < MAX_LINE_LENGTH && i < fillMe.Length; i++)
            {
                fillMe[i] = Value.FullArray[i];
            }
            return MAX_LINE_LENGTH;
        }

        public byte[] Z__ReturnLineClone()
        {
            byte[] arr = new byte[MAX_LINE_LENGTH];
            for (int i = 0; i < MAX_LINE_LENGTH; i++)
            {
                arr[i] = Value.FullArray[i];
            }
            return arr;
        }

        public int Z__ReturnLine_AnyOffset(int offsetStart, Span<byte> fillMeToGet)
        {
            int counter = 0;
            for (int i = offsetStart, j = 0; i < MAX_LINE_LENGTH && i < offsetStart + fillMeToGet.Length; i++, j++)
            {
                fillMeToGet[j] = Value.FullArray[i];
                counter++;
            }
            return counter;
        }

        public int Z__SetLine_AnyOffset(int offsetStart, ReadOnlySpan<byte> contentToSet)
        {
            int counter = 0;
            for (int i = offsetStart, j = 0; i < offsetStart + contentToSet.Length && i < MAX_LINE_LENGTH; i++, j++)
            {
                Value.FullArray[i] = contentToSet[j];
                counter++;
            }
            return counter;
        }
        #endregion

        //----------------------

        #region MethodsForGL / MoveMethods
        public unsafe OtkMatrix4 GetTriggerZoneMatrix4()
        {
            fixed (TriggerZoneStruct* ptr = &Value.TriggerZone)
            {
                return TriggerZoneManipulate.GetTriggerZoneMatrix4(ptr, Endianness.LittleEndian);
            }

        }

        public unsafe TriggerZoneCategory GetSpecialZoneCategory()
        {
            fixed (TriggerZoneStruct* ptr = &Value.TriggerZone)
            {
                return TriggerZoneManipulate.GetSpecialZoneCategory(ptr);
            }
        }

        public unsafe OtkVector3 GetTriggerZonePos_ToCamera(SubObjType SubObj)
        {
            fixed (TriggerZoneStruct* ptr = &Value.TriggerZone)
            {
                return TriggerZoneManipulate.GetTriggerZonePos_ToCamera(ptr, Endianness.LittleEndian, SubObj);
            }
        }

        public unsafe MoveTriggerZone ReturnMoveTriggerZone()
        {
            fixed (TriggerZoneStruct* ptr = &Value.TriggerZone)
            {
                return TriggerZoneManipulate.ReturnMoveTriggerZone(ptr, Endianness.LittleEndian);
            }
        }

        public unsafe void SetMoveMoveTriggerZone(MoveTriggerZone mtz)
        {
            fixed (TriggerZoneStruct* ptr = &Value.TriggerZone)
            {
                TriggerZoneManipulate.SetMoveMoveTriggerZone(mtz, ptr, Endianness.LittleEndian);
            }
        }

        #endregion

    }

    public class AdvancedProps_QuadCustom : Abstract_AdvancedProps
    {
        public Func<ushort, Utf8ToWrite> ReturnObjectName;
    }

}
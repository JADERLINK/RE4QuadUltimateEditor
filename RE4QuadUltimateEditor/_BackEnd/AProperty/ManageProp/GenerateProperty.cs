using AProperty.GeneratePreProp;
using Archives.Others;
using Archives.ZAttributes;
using Archives.ZAttributes.NumberAttribute;
using GuiControl.Controls;
using PropertyGrid.Drawers.Explicit;
using PropertyGrid.Drawers.MultiSelect;
using PropertyGrid.Drawers.Widget;
using Re4QuadLangSRC;
using Re4QuadSRC;
using RE4QuadUltimateEditor;
using SimpleEndianTypes;
using SimpleEndianTypes.BigTypes;
using SimpleEndianTypes.FantasyType.SubType;
using SimpleEndianTypes.FantasyType.SubType.SubBig;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace AProperty.ManageProp
{
    public abstract unsafe class GenerateProperty<
        T,
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] ST,
        TData, 
        TCategory
        >(IGetBoxAndEndian<T, ST, TData> getBE) : BaseGenProp
    where T : Box<ST>
    where ST : unmanaged
    where TData : class
    where TCategory : unmanaged
    {
        public Dictionary<string, CPreprop<TCategory>> CPrepropsList { get; } = [];

        public IGetBoxAndEndian<T, ST, TData> getBE { get; } = getBE;

        protected void InitNewPropertys()
        {
            Type type = typeof(ST);
            RecursiveGetFields(type, [], getBE, 0, []);
        }

        private readonly List<string> PropNames = [];

        [UnconditionalSuppressMessage("Trimming", "IL2072:Target parameter argument does not satisfy 'DynamicallyAccessedMemberTypes'",
        Justification = "The recursive call dynamically inspects fields of internal types to generate properties.")]
        private void RecursiveGetFields(
            [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] Type type, 
            string[] fieldNames, 
            IGetBoxAndEndian<T, ST, TData> getBE, 
            int lastIndexPos, 
            Attribute[] parentsAttributes)
        {
            FieldInfo[] allFields = type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            foreach (var field in allFields)
            {
                bool asSubAtt = field.GetCustomAttribute<IgnoreThisAndUseSubFieldsAttribute>() != null;
                bool isProp = field.GetCustomAttribute<IsNotPropertyAttribute>() == null;
                bool UseThisField = EnableToLoadFieldUsingCustomCondition(field, parentsAttributes);

                List<string> fieldPathList = new List<string>();
                fieldPathList.AddRange(fieldNames);
                fieldPathList.Add(field.Name);

                int newlastIndexPos = lastIndexPos;
                if (field.GetCustomAttribute<FieldOffsetAttribute>() is FieldOffsetAttribute f)
                {
                    newlastIndexPos += f.Value;
                }

                if (isProp && asSubAtt == false && UseThisField)
                {
                    MakeProp(field, fieldPathList.ToArray(), getBE, newlastIndexPos, parentsAttributes);
                }

                if (isProp && asSubAtt && UseThisField)
                {
                    List<Attribute> newParentsAttributes = new List<Attribute>();
                    newParentsAttributes.AddRange(parentsAttributes);
                    newParentsAttributes.AddRange(field.GetCustomAttributes());
                    RecursiveGetFields(field.FieldType, fieldPathList.ToArray(), getBE, newlastIndexPos, newParentsAttributes.ToArray());
                }

            }

        }

        private void MakeProp(
            FieldInfo field, 
            string[] fieldPathArr, 
            IGetBoxAndEndian<T, ST, TData> getBE, 
            int fieldIndex, 
            Attribute[] parentsAttributes)
        {
            if (PropNames.Contains(field.Name)) { return; } // variavel com nome repetido
            PropNames.Add(field.Name);

            bool isAdvProp = field.GetCustomAttribute<IsAdvancedPropertyAttribute>() != null;

            Action PosSetActions = GetPosSetActions(field);

            TypeNumberAttribute typeNumber = GetTypeNumber(field);

            Func<ReadOnlySpan<char>> label = GetDisplayNameForField(field, typeNumber);

            Func<ReadOnlySpan<char>> description = GetDescriptionFunc(field);

            Func<ReadOnlySpan<char>> offsetDesc = GetOffsetDescFunc(field, fieldIndex, getBE.GetEndianness);
            int[] offsetsList = GetOffsetsList(field, fieldIndex);

            Func<ReadOnlySpan<char>> pathTag = GetPathTagFunc(fieldPathArr);

            Func<bool> isVisible = GetIsVisibleFunc(field, parentsAttributes);

            Func<bool> isReadOnly = GetIsReadOnlyFunc(field, parentsAttributes);

            DescriptionTooltip descriptionTooltip = new DescriptionTooltip(label, offsetDesc, pathTag, description);

            int indentText = GetIndentText(field, parentsAttributes);


            AdvWidget advWidget = new AdvWidget("##__PROP__" + field.Name);
            //-------
            ImGuiDrawFunc<byte> U8 = advWidget.DrawU8Hex;
            ImGuiDrawFunc<sbyte> S8 = advWidget.DrawS8Hex;
            ImGuiDrawFunc<ushort> U16 = advWidget.DrawU16Hex;
            ImGuiDrawFunc<short> S16 = advWidget.DrawS16Hex;
            ImGuiDrawFunc<uint> U32 = advWidget.DrawU32Hex;
            ImGuiDrawFunc<int> S32 = advWidget.DrawS32Hex;
            ImGuiDrawFunc<ulong> U64 = advWidget.DrawU64Hex;
            ImGuiDrawFunc<long> S64 = advWidget.DrawS64Hex;
            if (typeNumber is DecNumberAttribute)
            {
                U8 = advWidget.DrawU8Dec;
                S8 = advWidget.DrawS8Dec;
                U16 = advWidget.DrawU16Dec;
                S16 = advWidget.DrawS16Dec;
                U32 = advWidget.DrawU32Dec;
                S32 = advWidget.DrawS32Dec;
                U64 = advWidget.DrawU64Dec;
                S64 = advWidget.DrawS64Dec;
            }
            //-------

            int byteLength = 0;
            Type propType = null;
            IGetSetMethods getSetMethods = null;

            IProperty property = null;
            APreprop preprop = null;

            //FLOAT
            if (DefineField<FloatEnd>(field, fieldIndex, getBE, PosSetActions, out var fe))
            {
                SubFloatEnd sub = new SubFloatEnd(fe.set, fe.get, getBE.GetEndianness);
                property = new ValueProperty<ufloat>(label, sub.GetValue, sub.SetValue, advWidget.DrawUFloat, descriptionTooltip.SetTooltip, isReadOnly, isVisible, indentText);
                preprop = new Preprop<ufloat>(label, offsetDesc, pathTag, description, sub.GetValue, sub.SetValue, advWidget.DrawUFloat, isReadOnly, isVisible, indentText);

                propType = typeof(ufloat);
                getSetMethods = new GetSetMethods<ufloat>(sub.GetValue, sub.SetValue);
            }

            // END TYPE

            else if (DefineField<UInt64End>(field, fieldIndex, getBE, PosSetActions, out var u64e))
            {
                SubUInt64End sub = new SubUInt64End(u64e.set, u64e.get, getBE.GetEndianness);
                property = new ValueProperty<ulong>(label, sub.GetValue, sub.SetValue, U64, descriptionTooltip.SetTooltip, isReadOnly, isVisible, indentText);
                preprop = new Preprop<ulong>(label, offsetDesc, pathTag, description, sub.GetValue, sub.SetValue, U64, isReadOnly, isVisible, indentText);

                propType = typeof(ulong);
                getSetMethods = new GetSetMethods<ulong>(sub.GetValue, sub.SetValue);
            }

            else if (DefineField<Int64End>(field, fieldIndex, getBE, PosSetActions, out var s64e))
            {
                SubInt64End sub = new SubInt64End(s64e.set, s64e.get, getBE.GetEndianness);
                property = new ValueProperty<long>(label, sub.GetValue, sub.SetValue, S64, descriptionTooltip.SetTooltip, isReadOnly, isVisible, indentText);
                preprop = new Preprop<long>(label, offsetDesc, pathTag, description, sub.GetValue, sub.SetValue, S64, isReadOnly, isVisible, indentText);

                propType = typeof(long);
                getSetMethods = new GetSetMethods<long>(sub.GetValue, sub.SetValue);
            }

            else if (DefineField<UInt32End>(field, fieldIndex, getBE, PosSetActions, out var u32e))
            {
                SubUInt32End sub = new SubUInt32End(u32e.set, u32e.get, getBE.GetEndianness);
                property = new ValueProperty<uint>(label, sub.GetValue, sub.SetValue, U32, descriptionTooltip.SetTooltip, isReadOnly, isVisible, indentText);
                preprop = new Preprop<uint>(label, offsetDesc, pathTag, description, sub.GetValue, sub.SetValue, U32, isReadOnly, isVisible, indentText);

                propType = typeof(uint);
                getSetMethods = new GetSetMethods<uint>(sub.GetValue, sub.SetValue);
            }

            else if (DefineField<Int32End>(field, fieldIndex, getBE, PosSetActions, out var s32e))
            {
                SubInt32End sub = new SubInt32End(s32e.set, s32e.get, getBE.GetEndianness);
                property = new ValueProperty<int>(label, sub.GetValue, sub.SetValue, S32, descriptionTooltip.SetTooltip, isReadOnly, isVisible, indentText);
                preprop = new Preprop<int>(label, offsetDesc, pathTag, description, sub.GetValue, sub.SetValue, S32, isReadOnly, isVisible, indentText);

                propType = typeof(int);
                getSetMethods = new GetSetMethods<int>(sub.GetValue, sub.SetValue);
            }

            else if (DefineField<UInt16End>(field, fieldIndex, getBE, PosSetActions, out var u16e))
            {
                SubUInt16End sub = new SubUInt16End(u16e.set, u16e.get, getBE.GetEndianness);
                property = new ValueProperty<ushort>(label, sub.GetValue, sub.SetValue, U16, descriptionTooltip.SetTooltip, isReadOnly, isVisible, indentText);
                preprop = new Preprop<ushort>(label, offsetDesc, pathTag, description, sub.GetValue, sub.SetValue, U16, isReadOnly, isVisible, indentText);

                propType = typeof(ushort);
                getSetMethods = new GetSetMethods<ushort>(sub.GetValue, sub.SetValue);
            }

            else if (DefineField<Int16End>(field, fieldIndex, getBE, PosSetActions, out var s16e))
            {
                SubInt16End sub = new SubInt16End(s16e.set, s16e.get, getBE.GetEndianness);
                property = new ValueProperty<short>(label, sub.GetValue, sub.SetValue, S16, descriptionTooltip.SetTooltip, isReadOnly, isVisible, indentText);
                preprop = new Preprop<short>(label, offsetDesc, pathTag, description, sub.GetValue, sub.SetValue, S16, isReadOnly, isVisible, indentText);

                propType = typeof(short);
                getSetMethods = new GetSetMethods<short>(sub.GetValue, sub.SetValue);
            }

            else if (DefineField<byte>(field, fieldIndex, getBE, PosSetActions, out var u8e))
            {
                property = new ValueProperty<byte>(label, u8e.get, u8e.set, U8, descriptionTooltip.SetTooltip, isReadOnly, isVisible, indentText);
                preprop = new Preprop<byte>(label, offsetDesc, pathTag, description, u8e.get, u8e.set, U8, isReadOnly, isVisible, indentText);

                propType = typeof(byte);
                getSetMethods = new GetSetMethods<byte>(u8e.get, u8e.set);
            }

            else if (DefineField<sbyte>(field, fieldIndex, getBE, PosSetActions, out var s8e))
            {
                property = new ValueProperty<sbyte>(label, s8e.get, s8e.set, S8, descriptionTooltip.SetTooltip, isReadOnly, isVisible, indentText);
                preprop = new Preprop<sbyte>(label, offsetDesc, pathTag, description, s8e.get, s8e.set, S8, isReadOnly, isVisible, indentText);

                propType = typeof(sbyte);
                getSetMethods = new GetSetMethods<sbyte>(s8e.get, s8e.set);
            }

            // ARRAY

            else if (DefineField<ByteArray2>(field, fieldIndex, getBE, PosSetActions, out var arr2))
            {
                property = new ValueProperty<ByteArray2>(label, arr2.get, arr2.set, advWidget.DrawArrayHex, descriptionTooltip.SetTooltip, isReadOnly, isVisible, indentText);
                preprop = new Preprop<ByteArray2>(label, offsetDesc, pathTag, description, arr2.get, arr2.set, advWidget.DrawArrayHex, isReadOnly, isVisible, indentText);

                byteLength = 2;
                propType = typeof(ByteArray2);
                getSetMethods = new GetSetMethods<ByteArray2>(arr2.get, arr2.set);
            }

            else if (DefineField<ByteArray3>(field, fieldIndex, getBE, PosSetActions, out var arr3))
            {
                property = new ValueProperty<ByteArray3>(label, arr3.get, arr3.set, advWidget.DrawArrayHex, descriptionTooltip.SetTooltip, isReadOnly, isVisible, indentText);
                preprop = new Preprop<ByteArray3>(label, offsetDesc, pathTag, description, arr3.get, arr3.set, advWidget.DrawArrayHex, isReadOnly, isVisible, indentText);

                byteLength = 3;
                propType = typeof(ByteArray3);
                getSetMethods = new GetSetMethods<ByteArray3>(arr3.get, arr3.set);
            }

            else if (DefineField<ByteArray4>(field, fieldIndex, getBE, PosSetActions, out var arr4))
            {
                property = new ValueProperty<ByteArray4>(label, arr4.get, arr4.set, advWidget.DrawArrayHex, descriptionTooltip.SetTooltip, isReadOnly, isVisible, indentText);
                preprop = new Preprop<ByteArray4>(label, offsetDesc, pathTag, description, arr4.get, arr4.set, advWidget.DrawArrayHex, isReadOnly, isVisible, indentText);

                byteLength = 4;
                propType = typeof(ByteArray4);
                getSetMethods = new GetSetMethods<ByteArray4>(arr4.get, arr4.set);
            }

            else if (DefineField<ByteArray8>(field, fieldIndex, getBE, PosSetActions, out var arr8))
            {
                property = new ValueProperty<ByteArray8>(label, arr8.get, arr8.set, advWidget.DrawArrayHex, descriptionTooltip.SetTooltip, isReadOnly, isVisible, indentText);
                preprop = new Preprop<ByteArray8>(label, offsetDesc, pathTag, description, arr8.get, arr8.set, advWidget.DrawArrayHex, isReadOnly, isVisible, indentText);

                byteLength = 8;
                propType = typeof(ByteArray8);
                getSetMethods = new GetSetMethods<ByteArray8>(arr8.get, arr8.set);
            }

            //BIG ONLY

            else if (DefineField<UInt16Big>(field, fieldIndex, getBE, PosSetActions, out var u16b))
            {
                SubUInt16Big sub = new SubUInt16Big(u16b.set, u16b.get);
                property = new ValueProperty<ushort>(label, sub.GetValue, sub.SetValue, U16, descriptionTooltip.SetTooltip, isReadOnly, isVisible, indentText);
                preprop = new Preprop<ushort>(label, offsetDesc, pathTag, description, sub.GetValue, sub.SetValue, U16, isReadOnly, isVisible, indentText);

                propType = typeof(ushort);
                getSetMethods = new GetSetMethods<ushort>(sub.GetValue, sub.SetValue);
            }

            else if (DefineField<Int16Big>(field, fieldIndex, getBE, PosSetActions, out var s16b))
            {
                SubInt16Big sub = new SubInt16Big(s16b.set, s16b.get);
                property = new ValueProperty<short>(label, sub.GetValue, sub.SetValue, S16, descriptionTooltip.SetTooltip, isReadOnly, isVisible, indentText);
                preprop = new Preprop<short>(label, offsetDesc, pathTag, description, sub.GetValue, sub.SetValue, S16, isReadOnly, isVisible, indentText);

                propType = typeof(short);
                getSetMethods = new GetSetMethods<short>(sub.GetValue, sub.SetValue);
            }

            else if (DefineField<UInt32Big>(field, fieldIndex, getBE, PosSetActions, out var u32b))
            {
                SubUInt32Big sub = new SubUInt32Big(u32b.set, u32b.get);
                property = new ValueProperty<uint>(label, sub.GetValue, sub.SetValue, U32, descriptionTooltip.SetTooltip, isReadOnly, isVisible, indentText);
                preprop = new Preprop<uint>(label, offsetDesc, pathTag, description, sub.GetValue, sub.SetValue, U32, isReadOnly, isVisible, indentText);

                propType = typeof(uint);
                getSetMethods = new GetSetMethods<uint>(sub.GetValue, sub.SetValue);
            }

            else if (DefineField<Int32Big>(field, fieldIndex, getBE, PosSetActions, out var s32b))
            {
                SubInt32Big sub = new SubInt32Big(s32b.set, s32b.get);
                property = new ValueProperty<int>(label, sub.GetValue, sub.SetValue, S32, descriptionTooltip.SetTooltip, isReadOnly, isVisible, indentText);
                preprop = new Preprop<int>(label, offsetDesc, pathTag, description, sub.GetValue, sub.SetValue, S32, isReadOnly, isVisible, indentText);

                propType = typeof(int);
                getSetMethods = new GetSetMethods<int>(sub.GetValue, sub.SetValue);
            }

            else if (DefineField<UInt64Big>(field, fieldIndex, getBE, PosSetActions, out var u64b))
            {
                SubUInt64Big sub = new SubUInt64Big(u64b.set, u64b.get);
                property = new ValueProperty<ulong>(label, sub.GetValue, sub.SetValue, U64, descriptionTooltip.SetTooltip, isReadOnly, isVisible, indentText);
                preprop = new Preprop<ulong>(label, offsetDesc, pathTag, description, sub.GetValue, sub.SetValue, U64, isReadOnly, isVisible, indentText);

                propType = typeof(ulong);
                getSetMethods = new GetSetMethods<ulong>(sub.GetValue, sub.SetValue);
            }

            else if (DefineField<Int64Big>(field, fieldIndex, getBE, PosSetActions, out var s64b))
            {
                SubInt64Big sub = new SubInt64Big(s64b.set, s64b.get);
                property = new ValueProperty<long>(label, sub.GetValue, sub.SetValue, S64, descriptionTooltip.SetTooltip, isReadOnly, isVisible, indentText);
                preprop = new Preprop<long>(label, offsetDesc, pathTag, description, sub.GetValue, sub.SetValue, S64, isReadOnly, isVisible, indentText);

                propType = typeof(long);
                getSetMethods = new GetSetMethods<long>(sub.GetValue, sub.SetValue);
            }

            // LITTLE ONLY
            else if (DefineField<ushort>(field, fieldIndex, getBE, PosSetActions, out var u16l))
            {
                property = new ValueProperty<ushort>(label, u16l.get, u16l.set, U16, descriptionTooltip.SetTooltip, isReadOnly, isVisible, indentText);
                preprop = new Preprop<ushort>(label, offsetDesc, pathTag, description, u16l.get, u16l.set, U16, isReadOnly, isVisible, indentText);

                propType = typeof(ushort);
                getSetMethods = new GetSetMethods<ushort>(u16l.get, u16l.set);
            }

            else if (DefineField<short>(field, fieldIndex, getBE, PosSetActions, out var s16l))
            {
                property = new ValueProperty<short>(label, s16l.get, s16l.set, S16, descriptionTooltip.SetTooltip, isReadOnly, isVisible, indentText);
                preprop = new Preprop<short>(label, offsetDesc, pathTag, description, s16l.get, s16l.set, S16, isReadOnly, isVisible, indentText);

                propType = typeof(short);
                getSetMethods = new GetSetMethods<short>(s16l.get, s16l.set);
            }

            else if (DefineField<uint>(field, fieldIndex, getBE, PosSetActions, out var u32l))
            {
                property = new ValueProperty<uint>(label, u32l.get, u32l.set, U32, descriptionTooltip.SetTooltip, isReadOnly, isVisible, indentText);
                preprop = new Preprop<uint>(label, offsetDesc, pathTag, description, u32l.get, u32l.set, U32, isReadOnly, isVisible, indentText);

                propType = typeof(uint);
                getSetMethods = new GetSetMethods<uint>(u32l.get, u32l.set);
            }

            else if (DefineField<int>(field, fieldIndex, getBE, PosSetActions, out var s32l))
            {
                property = new ValueProperty<int>(label, s32l.get, s32l.set, S32, descriptionTooltip.SetTooltip, isReadOnly, isVisible, indentText);
                preprop = new Preprop<int>(label, offsetDesc, pathTag, description, s32l.get, s32l.set, S32, isReadOnly, isVisible, indentText);

                propType = typeof(int);
                getSetMethods = new GetSetMethods<int>(s32l.get, s32l.set);
            }

            else if (DefineField<ulong>(field, fieldIndex, getBE, PosSetActions, out var u64l))
            {
                property = new ValueProperty<ulong>(label, u64l.get, u64l.set, U64, descriptionTooltip.SetTooltip, isReadOnly, isVisible, indentText);
                preprop = new Preprop<ulong>(label, offsetDesc, pathTag, description, u64l.get, u64l.set, U64, isReadOnly, isVisible, indentText);

                propType = typeof(ulong);
                getSetMethods = new GetSetMethods<ulong>(u64l.get, u64l.set);
            }

            else if (DefineField<long>(field, fieldIndex, getBE, PosSetActions, out var s64l))
            {
                property = new ValueProperty<long>(label, s64l.get, s64l.set, S64, descriptionTooltip.SetTooltip, isReadOnly, isVisible, indentText);
                preprop = new Preprop<long>(label, offsetDesc, pathTag, description, s64l.get, s64l.set, S64, isReadOnly, isVisible, indentText);

                propType = typeof(long);
                getSetMethods = new GetSetMethods<long>(s64l.get, s64l.set);
            }

            MultiSelectionInfo multiSelectionInfo = new MultiSelectionInfo(label, offsetDesc, pathTag, description, propType, byteLength);

            if (isAdvProp)
            {
                property = null;
                getSetMethods = null;
            }

            if (preprop != null)
            {
                CPrepropsList.Add(field.Name, new CPreprop<TCategory>(
                    field.Name, 
                    fieldIndex, 
                    field, 
                    parentsAttributes, 
                    GetCategory(field, parentsAttributes), 
                    preprop, 
                    property, 
                    offsetsList, 
                    multiSelectionInfo, 
                    getSetMethods));
            }

        }


        private bool DefineField<FieldType>(
            FieldInfo field, 
            int FieldIndex, 
            IGetBoxAndEndian<T, ST, TData> getBE, 
            Action PosSetActions, 
            out (Func<FieldType> get, Action<FieldType> set) v
            ) where FieldType : unmanaged
        {
            if (field.FieldType != typeof(FieldType))
            {
                v = (null, null);
                return false;
            }

            var GetBox = getBE.GetBox;

            Func<FieldType> get = () =>
            {
                FieldType val;
                fixed (ST* ptr = &GetBox().Value)
                {
                    FieldType* ptrField = (FieldType*)((byte*)ptr + FieldIndex);
                    val = *ptrField;
                }
                return val;
            };

            Action<FieldType> set = (val) =>
            {
                fixed (ST* ptr = &GetBox().Value)
                {
                    FieldType* ptrField = (FieldType*)((byte*)ptr + FieldIndex);
                    *ptrField = val;
                }
                PosSetActions?.Invoke();
            };

            v = (get, set);
            return true;
        }

     
        protected abstract TCategory GetCategory(FieldInfo field, Attribute[] parentsAttributes);

        protected virtual Func<bool> GetIsVisibleFunc(FieldInfo field, Attribute[] parentsAttributes) { return FuncUtils.ReturnTrue; }

        protected virtual Func<bool> GetIsReadOnlyFunc(FieldInfo field, Attribute[] parentsAttributes) { return FuncUtils.ReturnFalse; }

        protected virtual bool EnableToLoadFieldUsingCustomCondition(FieldInfo field, Attribute[] parentsAttributes) { return true; }

        protected virtual int GetIndentText(FieldInfo field, Attribute[] parentsAttributes) 
        {
            IndentTextAttribute indentTextAtt = (IndentTextAttribute)parentsAttributes?.Where(a => a is IndentTextAttribute)?.LastOrDefault();
            indentTextAtt = field.GetCustomAttribute<IndentTextAttribute>() ?? indentTextAtt;
            if (indentTextAtt != null)
            {
                return indentTextAtt.IndentText;
            }
            return 0; 
        }
    }

    public abstract unsafe class BaseGenProp
    {
        protected static Action GetPosSetActions(FieldInfo field)
        {
            Action PosSetActions = () => { Viewport3D.UpdateSceneGL(); };

            if (field.GetCustomAttribute<UseUpdateMethodsAttribute>() is UseUpdateMethodsAttribute u)
            {
                if (u != null & u.Flags == (UpdateMethodsFlags.Update_MoveObjSelection | UpdateMethodsFlags.Update_OrbitCamera))
                {
                    PosSetActions = () =>
                    {
                        Viewport3D.UpdateSceneGL();
                        ViewportPanel.To_Want_Update_MoveObjSelection();
                        ViewportPanel.To_Want_Update_OrbitCamera();
                    };
                }
                else if (u != null & u.Flags == UpdateMethodsFlags.Update_OrbitCamera)
                {
                    PosSetActions = () =>
                    {
                        Viewport3D.UpdateSceneGL();
                        ViewportPanel.To_Want_Update_OrbitCamera();
                    };
                }
                else if (u != null & u.Flags == UpdateMethodsFlags.Update_MoveObjSelection)
                {
                    PosSetActions = () =>
                    {
                        Viewport3D.UpdateSceneGL();
                        ViewportPanel.To_Want_Update_MoveObjSelection();
                    };
                }

            }

            return PosSetActions;
        }

        protected static TypeNumberAttribute GetTypeNumber(FieldInfo field)
        {
            TypeNumberAttribute typeNumber = new NoKeyAttribute();

            if (field.GetCustomAttribute<DecNumberAttribute>() != null)
            {
                var keyType = new DecNumberAttribute();
                typeNumber = keyType;
            }
            else if (field.GetCustomAttribute<HexNumberAttribute>() != null
             || field.FieldType == typeof(UInt32End)
             || field.FieldType == typeof(UInt16End)
             || field.FieldType == typeof(UInt64End)
             || field.FieldType == typeof(Int32End)
             || field.FieldType == typeof(Int16End)
             || field.FieldType == typeof(Int64End)
             || field.FieldType == typeof(UInt16Big)
             || field.FieldType == typeof(Int16Big)
             || field.FieldType == typeof(UInt32Big)
             || field.FieldType == typeof(Int32Big)
             || field.FieldType == typeof(UInt64Big)
             || field.FieldType == typeof(Int64Big)
             || field.FieldType == typeof(ulong)
             || field.FieldType == typeof(long)
             || field.FieldType == typeof(uint)
             || field.FieldType == typeof(int)
             || field.FieldType == typeof(ushort)
             || field.FieldType == typeof(short)
             || field.FieldType == typeof(byte)
             || field.FieldType == typeof(sbyte)
             || field.FieldType == typeof(ByteArray2)
             || field.FieldType == typeof(ByteArray3)
             || field.FieldType == typeof(ByteArray4)
             || field.FieldType == typeof(ByteArray8)
             )
            {
                var keyType = new HexNumberAttribute();
                typeNumber = keyType;
            }

            return typeNumber;
        }

        protected string GetBaseDisplayNameForField(FieldInfo field)
        {
            StringBuilder sb = new StringBuilder();

            StringBuilder processedName = new StringBuilder(field.Name);
            processedName.Replace("_X_", ".X_");
            processedName.Replace("_Y_", ".Y_");
            processedName.Replace("_Z_", ".Z_");
            processedName.Replace("_W_", ".W_");

            if (processedName.ToString().EndsWith("_X")) { processedName = processedName.Replace("_X", ".X"); }
            if (processedName.ToString().EndsWith("_Y")) { processedName = processedName.Replace("_Y", ".Y"); }
            if (processedName.ToString().EndsWith("_Z")) { processedName = processedName.Replace("_Z", ".Z"); }
            if (processedName.ToString().EndsWith("_W")) { processedName = processedName.Replace("_W", ".W"); }

            bool as_ = false;
            foreach (var item in processedName.ToString())
            {
                if (item == '_' && as_ == true)
                {
                    break;
                }
                else if (item == '_' && as_ == false)
                {
                    as_ = true;
                    sb.Append(' ');
                }
                else
                {
                    as_ = false;
                    sb.Append(item);
                }

            }
            string res = sb.ToString().Trim();
            ChangeBaseDisplayName(field, ref res);

            string key = "Property.Name." + field.Name;

            if (LangText.Property.TryGetValue(key, out var renamedName))
            {
                res = renamedName;
            }

            if (Program.DEV_MODE)
            {
#pragma warning disable CS0162
                LangText.Property[key] = res;
#pragma warning restore CS0162
            }

            return res;
        }

        protected virtual void ChangeBaseDisplayName(FieldInfo field, ref string baseDisplayName) { }

        protected Func<ReadOnlySpan<char>> GetDisplayNameForField(FieldInfo field, TypeNumberAttribute typeNumberAttribute)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder sbFloatHex = new StringBuilder();
            StringBuilder sbFloatDec = new StringBuilder();

            string baseName = GetBaseDisplayNameForField(field);
            sb.Append(baseName);

            sbFloatHex.Append(baseName);
            sbFloatDec.Append(baseName);
            sbFloatHex.Append(" [Hex] (Float)");
            sbFloatDec.Append(" [Dec] (Float)");

            if (typeNumberAttribute is DecNumberAttribute)
            {
                sb.Append(" [Dec]");
            }
            else if (typeNumberAttribute is HexNumberAttribute)
            {
                sb.Append(" [Hex]");
            }

            if (field.FieldType == typeof(UInt64End) || field.FieldType == typeof(UInt64Big) || field.FieldType == typeof(ulong))
            {
                sb.Append(" (Ulong)");
            }
            else if (field.FieldType == typeof(Int64End) || field.FieldType == typeof(Int64Big) || field.FieldType == typeof(long))
            {
                sb.Append(" (Long)");
            }
            else if (field.FieldType == typeof(UInt32End) || field.FieldType == typeof(UInt32Big) || field.FieldType == typeof(uint))
            {
                sb.Append(" (Uint)");
            }
            else if (field.FieldType == typeof(Int32End) || field.FieldType == typeof(Int32Big) || field.FieldType == typeof(int))
            {
                sb.Append(" (Int)");
            }
            else if (field.FieldType == typeof(UInt16End) || field.FieldType == typeof(UInt16Big) || field.FieldType == typeof(ushort))
            {
                sb.Append(" (Ushort)");
            }
            else if (field.FieldType == typeof(Int16End) || field.FieldType == typeof(Int16Big) || field.FieldType == typeof(short))
            {
                sb.Append(" (Short)");
            }
            else if (field.FieldType == typeof(byte))
            {
                sb.Append(" (Byte)");
            }
            else if (field.FieldType == typeof(sbyte))
            {
                sb.Append(" (Sbyte)");
            }
            else if (field.FieldType == typeof(ByteArray8))
            {
                sb.Append(" (Byte[8])");
            }
            else if (field.FieldType == typeof(ByteArray4))
            {
                sb.Append(" (Byte[4])");
            }
            else if (field.FieldType == typeof(ByteArray3))
            {
                sb.Append(" (Byte[3])");
            }
            else if (field.FieldType == typeof(ByteArray2))
            {
                sb.Append(" (Byte[2])");
            }
            else if (field.FieldType == typeof(float))
            {
                sb.Append(" (Float)");
            }
            else if (field.FieldType == typeof(INDEX))
            {
                sb.Append(" (INDEX)");
            }
            else if (field.FieldType == typeof(ONFSETID))
            {
                sb.Append(" (OnfsetID)");
            }

            Func<ReadOnlySpan<char>> res = null;
            if (field.FieldType == typeof(FloatEnd) || field.FieldType == typeof(ufloat))
            {
                string labelHex = sbFloatHex.ToString();
                string labelDec = sbFloatDec.ToString();
                res = () => {
                    if (Globals.PropertyGridUseHexFloat)
                    {
                        return labelHex;
                    }
                    return labelDec;
                };
            }
            else
            {
                string label = sb.ToString();
                res = () => label;
            }

            return res;
        }

        protected Func<ReadOnlySpan<char>> GetDisplayNameEndWithList(FieldInfo field)
        {
            StringBuilder sb = new StringBuilder();
            string baseName = GetBaseDisplayNameForField(field);
            sb.Append(baseName);
            sb.Append(" (List)");
            string label = sb.ToString();
            return () => label;
        }

        protected Func<ReadOnlySpan<char>> GetDescriptionFunc(FieldInfo field)
        {
            var attDesc = field.GetCustomAttribute<FieldDescriptionAttribute>();

            string desc = attDesc?.GetDescription() ?? null;

            string key = "Property.Desc." + field.Name;

            if (LangText.Property.TryGetValue(key, out var renamedDesc))
            {
                desc = renamedDesc;
            }

            if (Program.DEV_MODE)
            {
#pragma warning disable CS0162
                LangText.Property[key] = desc ?? "";
#pragma warning restore CS0162
            }

            return string.IsNullOrWhiteSpace(desc) == false ? () => desc : null;
        }

        protected Func<ReadOnlySpan<char>> GetOffsetDescFunc(FieldInfo field, int Index, Func<SimpleEndianBinaryIO.Endianness> GetEndianness)
        {
            bool hasFlip = false;

            string descriptionOffsetsBig = "";
            string descriptionOffsetsLittle = "";
            if (Index > -1)
            {
                int[] indexs = GetOffsetsList(field, Index);

                int[] indexsLittle = [];
                if (!(field.FieldType == typeof(ByteArray2)
                    || field.FieldType == typeof(ByteArray3)
                    || field.FieldType == typeof(ByteArray4)
                    || field.FieldType == typeof(ByteArray8)
                    || field.FieldType == typeof(byte)
                    || field.FieldType == typeof(sbyte)
                    ))
                {
                    indexsLittle = indexs.Reverse().ToArray();
                    hasFlip = true;
                }

                if (indexs.Length > 0)
                {
                    descriptionOffsetsBig = "Offset" + string.Join("", indexs.Select(x => "[0x" + x.ToString("X2") + "]"));
                    descriptionOffsetsLittle = "Offset" + string.Join("", indexsLittle.Select(x => "[0x" + x.ToString("X2") + "]"));

                    if (hasFlip)
                    {
                        return () =>
                        {
                            if (GetEndianness() == SimpleEndianBinaryIO.Endianness.BigEndian)
                            {
                                return descriptionOffsetsBig;
                            }
                            else
                            {
                                return descriptionOffsetsLittle;
                            }
                        };
                    }
                    else
                    {
                        return () => descriptionOffsetsBig;
                    }

                }

            }
            return null;
        }

        protected int[] GetOffsetsList(FieldInfo field, int Index)
        {
            int[] indexs = Array.Empty<int>();
            if (Index > -1)
            {
                if (field.FieldType == typeof(UInt64End) || field.FieldType == typeof(Int64End) || field.FieldType == typeof(ByteArray8)
                 || field.FieldType == typeof(UInt64Big) || field.FieldType == typeof(Int64Big)
                 || field.FieldType == typeof(ulong) || field.FieldType == typeof(long))
                {
                    indexs = new int[8] {
                                Index,
                                Index + 1,
                                Index + 2,
                                Index + 3,
                                Index + 4,
                                Index + 5,
                                Index + 6,
                                Index + 7};
                }
                else if (field.FieldType == typeof(UInt32End) || field.FieldType == typeof(Int32End) || field.FieldType == typeof(ByteArray4)
                      || field.FieldType == typeof(UInt32Big) || field.FieldType == typeof(Int32Big) || field.FieldType == typeof(FloatEnd)
                      || field.FieldType == typeof(uint) || field.FieldType == typeof(int)
                      || field.FieldType == typeof(ufloat) || field.FieldType == typeof(float))
                {
                    indexs = new int[4] {
                                Index,
                                Index + 1,
                                Index + 2,
                                Index + 3};
                }
                else if (field.FieldType == typeof(ByteArray3))
                {
                    indexs = new int[3] {
                                Index,
                                Index + 1,
                                Index + 2};
                }
                else if (field.FieldType == typeof(UInt16End) || field.FieldType == typeof(Int16End) || field.FieldType == typeof(ByteArray2)
                      || field.FieldType == typeof(UInt16Big) || field.FieldType == typeof(Int16Big)
                      || field.FieldType == typeof(ushort) || field.FieldType == typeof(short))
                {
                    indexs = new int[2] {
                                Index,
                                Index + 1};
                }
                else if (field.FieldType == typeof(byte) || field.FieldType == typeof(sbyte))
                {
                    indexs = new int[1] {
                                Index};
                }
            }

            int extraIndex = ExtraIndexToGetOffsetsList();
            if (extraIndex != 0)
            {
                for (int i = 0; i < indexs.Length; i++)
                {
                    indexs[i] += extraIndex;
                }
            }

            return indexs;
        }

        protected Func<ReadOnlySpan<char>> GetPathTagFunc(string[] fieldPathArr)
        {
            string text = $"PATH TAG: {string.Join("/", fieldPathArr)}";
            return () => text;
        }

        protected virtual int ExtraIndexToGetOffsetsList() { return 0; }

        protected void MakeCustomPropWithMultSelect<T>(DataComponent dataComponent, IPropWithChildren Category,
            FieldInfo fieldInfo, Func<T> get, Action<T> baseSet, ImGuiDrawFunc<T> drawFunc, Func<bool> isVisible = null, int indentText = 0, Func<SimpleEndianBinaryIO.Endianness> GetEndian = null, int fieldIndex = -1
             )
        {
            Func<ReadOnlySpan<char>> f_label = GetDisplayNameForField(fieldInfo, GetTypeNumber(fieldInfo));
            Func<ReadOnlySpan<char>> f_dec = GetDescriptionFunc(fieldInfo);
            Func<ReadOnlySpan<char>> f_offset = null;
            if (fieldIndex > -1)
            {
                GetEndian ??= () => SimpleEndianBinaryIO.Endianness.LittleEndian;
                f_offset = GetOffsetDescFunc(fieldInfo, fieldIndex, GetEndian);
            }
            Func<ReadOnlySpan<char>> f_pathTag = GetPathTagFunc(["GenProp", fieldInfo.Name]);

            DescriptionTooltip tooltip = new(f_label, f_offset, f_pathTag, f_dec);

            Action PosSetActions = GetPosSetActions(fieldInfo);

            Action<T> set = (val) =>
            {
                baseSet(val);
                PosSetActions();
            };

            IProperty prop = new ValueProperty<T>(f_label, get, set, drawFunc, tooltip.SetTooltip, null, isVisible, indentText);
            Category.Children.Add(prop);

            string fieldId = "GenProp_" + fieldInfo.Name;
            IGetSetMethods methods = new GetSetMethods<T>(get, set);
            MultiSelectionInfo info = new MultiSelectionInfo(f_label, f_offset, f_pathTag, f_dec, fieldInfo.FieldType, 0);
            dataComponent.MultiSelection.IGetSetMethodsDic.Add(fieldId, methods);
            dataComponent.MultiSelection.InfoPropsDic.Add(fieldId, info);
        }

        protected IProperty MakeCustomProp<T>(
            FieldInfo fieldInfo, Func<T> get, Action<T> baseSet, ImGuiDrawFunc<T> drawFunc, Func<bool> isVisible = null, int indentText = 0, Func<SimpleEndianBinaryIO.Endianness> GetEndian = null, int fieldIndex = -1
            )
        {
            Func<ReadOnlySpan<char>> f_label = GetDisplayNameForField(fieldInfo, GetTypeNumber(fieldInfo));
            Func<ReadOnlySpan<char>> f_dec = GetDescriptionFunc(fieldInfo);
            Func<ReadOnlySpan<char>> f_offset = null;
            if (fieldIndex > -1)
            {
                GetEndian ??= () => SimpleEndianBinaryIO.Endianness.LittleEndian;
                f_offset = GetOffsetDescFunc(fieldInfo, fieldIndex, GetEndian);
            }
            Func<ReadOnlySpan<char>> f_pathTag = GetPathTagFunc(["GenProp", fieldInfo.Name]);

            DescriptionTooltip tooltip = new(f_label, f_offset, f_pathTag, f_dec);

            Action PosSetActions = GetPosSetActions(fieldInfo);

            Action<T> set = (val) =>
            {
                baseSet(val);
                PosSetActions();
            };

            IProperty prop = new ValueProperty<T>(f_label, get, set, drawFunc, tooltip.SetTooltip, null, isVisible, indentText);
            return prop;
        }

    }
}

using AProperty.ManageProp;
using AProperty.ZDatasets;
using Archives.ZAttributes.SpecificProps.LIT;
using Archives.ZFiles.common;
using GuiControl.Controls;
using PropertyGrid.Drawers.Explicit;
using PropertyGrid.Drawers.MultiSelect;
using PropertyGrid.Drawers.Widget;
using SimpleEndianTypes;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace AProperty.GeneratePreProp.common
{
    public static class PrepropUtils
    {
        /// <summary>
        /// cria uma nova instancia do DataComponent, define a variavel "DefineTitle" e "MultiSelection.SetInAnyOffset"
        /// </summary>
        public static DataComponent InitDataComponent<AdvancedProps, DataContent>
            (Func<DataContent> GetData, out Func<SimpleEndianBinaryIO.Endianness> endian)
            where DataContent : IContentRequiredMethods<AdvancedProps> 
            where AdvancedProps : Abstract_AdvancedProps
        {
            endian = () => GetData().GetEndianness();
            DataComponent dataComponent = new DataComponent
            {
                DefineTitle = text => { GetData()?.DefineNodeName(text); }
            };

            SetInAnyOffsetFunc setInAnyOffsetFunc = (offsetStart, contentToSet) => {
                return GetData().GetAdvancedProps().Adv_SetLine_AnyOffset(GetData().InternalID(), offsetStart, contentToSet);
            };

            GetInAnyOffsetFunc getInAnyOffsetFunc = (offsetStart, fillMeToGet) => {
                return GetData().GetAdvancedProps().Adv_ReturnLine_AnyOffset(GetData().InternalID(), offsetStart, fillMeToGet);
            };

            dataComponent.MultiSelection.SetInAnyOffset = new SetInAnyOffsetRef(setInAnyOffsetFunc, getInAnyOffsetFunc, endian);

            return dataComponent;
        }

        public static IProperty GetAllBytesOfTheLineNoGL<AdvancedProps, DataContent>
            (Func<DataContent> GetData, string guiID, int bufferSize, Func<ReadOnlySpan<char>> label, Func<bool> IsVisible = null)
            where DataContent : IContentRequiredMethods<AdvancedProps>
            where AdvancedProps : Abstract_AdvancedProps
        {
            Func<Span<byte>, int> getter = (Span<byte> fillMe) => GetData().GetAdvancedProps().Adv_ReturnLineHasFillMe(GetData().InternalID(), fillMe);
            Action<ReadOnlySpan<byte>> setter = (value) => {
                GetData().GetAdvancedProps().Adv_SetLine(GetData().InternalID(), value);
            };

            return CommonAdvancedProps.GetAllBytesOfTheLineExx(guiID, bufferSize, label, getter, setter, IsVisible);
        }

        public static IProperty GetAllBytesOfTheLineWithUpdateGL<AdvancedProps, DataContent>
            (Func<DataContent> GetData, string guiID, int bufferSize, Func<ReadOnlySpan<char>> label, Func<bool> IsVisible = null)
            where DataContent : IContentRequiredMethods<AdvancedProps>
            where AdvancedProps : Abstract_AdvancedProps
        {
            Func<Span<byte>, int> getter = (Span<byte> fillMe) => GetData().GetAdvancedProps().Adv_ReturnLineHasFillMe(GetData().InternalID(), fillMe);
            Action<ReadOnlySpan<byte>> setter = (value) =>
            {
                GetData().GetAdvancedProps().Adv_SetLine(GetData().InternalID(), value);
                Viewport3D.UpdateSceneGL();
                ViewportPanel.To_Want_Update_MoveObjSelection();
                ViewportPanel.To_Want_Update_OrbitCamera();
            };

            return CommonAdvancedProps.GetAllBytesOfTheLineExx(guiID, bufferSize, label, getter, setter, IsVisible);
        }

        public static void ProcessColorProps<TCategoty>(string RGB, string ALPHA, Dictionary<string, CPreprop<TCategoty>> CPrepropsList) 
        {
            if (RGB == null) { return; }

            CPrepropsList.TryGetValue(RGB, out var Color_RGB);
            if (Color_RGB?.Preprop is Preprop<ByteArray3> prepropRGB)
            {
                DescriptionTooltip descriptionTooltipRGB = new DescriptionTooltip(prepropRGB.label, prepropRGB.offsetDesc, prepropRGB.pathTag, prepropRGB.description);

                var getterRGB = prepropRGB.getter;
                var setterRGB = prepropRGB.setter;

                Func<SysVector3> getColorRGB = () => new SysVector3(getterRGB().GetValue()[0] / 255f, getterRGB().GetValue()[1] / 255f, getterRGB().GetValue()[2] / 255f);
                Action<SysVector3> setColorRGB = (value) => {

                    ByteArray3 array = new ByteArray3();
                    array.SetValue([(byte)(value.X * 255), (byte)(value.Y * 255), (byte)(value.Z * 255)]);
                    setterRGB(array);
                };

                ColorWidget colorWidget_RGB = new ColorWidget($"##Color_{Color_RGB.FieldName}");

                IProperty newProperty_RGB = new LeftColorWithValueProperty<ByteArray3, SysVector3>(
                    prepropRGB.label,
                    prepropRGB.getter,
                    prepropRGB.setter,
                    prepropRGB.drawFunc,
                    getColorRGB, setColorRGB, colorWidget_RGB.DrawColorEdit3,
                    descriptionTooltipRGB.SetTooltip,
                    prepropRGB.isReadOnly,
                    prepropRGB.isVisible,
                    prepropRGB.indentText);


                var newCProp_RGB = new CPreprop<TCategoty>(RGB,
                    Color_RGB.Index,
                    Color_RGB.FieldInfo,
                    Color_RGB.ParentsAttributes,
                    Color_RGB.Category,
                    Color_RGB.Preprop,
                    newProperty_RGB,
                    Color_RGB.IndexList,
                    Color_RGB.MultiSelectionInfo,
                    Color_RGB.GetSetMethods);
                CPrepropsList[RGB] = newCProp_RGB;

                //--------------
                if (ALPHA == null) { return; }

                CPrepropsList.TryGetValue(ALPHA, out var Color_ALPHA);
                if (Color_ALPHA?.Preprop is Preprop<byte> prepropAlpha)
                {
                    DescriptionTooltip descriptionTooltip_Alpha = new DescriptionTooltip(prepropAlpha.label, prepropAlpha.offsetDesc, prepropAlpha.pathTag, prepropAlpha.description);

                    var getter_alpha = prepropAlpha.getter;
                    var setter_alpha = prepropAlpha.setter;

                    Func<SysVector4> getColorRGBA = () => new SysVector4(getterRGB().GetValue()[0] / 255f, getterRGB().GetValue()[1] / 255f, getterRGB().GetValue()[2] / 255f, getter_alpha() / 128f);
                    Action<SysVector4> setColorRGBA = (value) => {

                        ByteArray3 array = new ByteArray3();
                        array.SetValue([(byte)(value.X * 255), (byte)(value.Y * 255), (byte)(value.Z * 255)]);
                        setterRGB(array);

                        setter_alpha((byte)(value.W * 128));
                    };

                    ColorWidget colorWidget_Alpha = new ColorWidget($"##Color_{Color_ALPHA.FieldName}");

                    IProperty newProperty_Alpha = new LeftColorWithValueProperty<byte, SysVector4>(
                        prepropAlpha.label,
                        prepropAlpha.getter,
                        prepropAlpha.setter,
                        prepropAlpha.drawFunc,
                        getColorRGBA, setColorRGBA, colorWidget_Alpha.DrawColorEdit4,
                        descriptionTooltip_Alpha.SetTooltip,
                        prepropAlpha.isReadOnly,
                        prepropAlpha.isVisible,
                        prepropAlpha.indentText);

                    var newCProp_Alpha = new CPreprop<TCategoty>(ALPHA,
                        Color_ALPHA.Index,
                        Color_ALPHA.FieldInfo,
                        Color_ALPHA.ParentsAttributes,
                        Color_ALPHA.Category,
                        Color_ALPHA.Preprop,
                        newProperty_Alpha,
                        Color_ALPHA.IndexList,
                        Color_ALPHA.MultiSelectionInfo,
                        Color_ALPHA.GetSetMethods);
                    CPrepropsList[ALPHA] = newCProp_Alpha;

                }

            }


        }

        public static Dictionary<int, (string RGB, string ALPHA)> GetDicDefineUseColor<TCategoty>(Dictionary<string, CPreprop<TCategoty>> CPrepropsList) 
        {
            Dictionary<int, (string RGB, string ALPHA)> colorDic = [];

            foreach (var item in CPrepropsList)
            {
                if (item.Value.FieldInfo.GetCustomAttribute<DefineUseColorAttribute>() is DefineUseColorAttribute defineUseColor)
                {
                    if (defineUseColor.Part == AttColorPart.RGB)
                    {
                        if (colorDic.ContainsKey(defineUseColor.Index))
                        {
                            var v = colorDic[defineUseColor.Index];
                            v.RGB = item.Value.FieldName;
                            colorDic[defineUseColor.Index] = v;
                        }
                        else
                        {
                            colorDic.Add(defineUseColor.Index, (item.Value.FieldName, null));
                        }

                    }
                    else if (defineUseColor.Part == AttColorPart.ALPHA)
                    {
                        if (colorDic.ContainsKey(defineUseColor.Index))
                        {
                            var v = colorDic[defineUseColor.Index];
                            v.ALPHA = item.Value.FieldName;
                            colorDic[defineUseColor.Index] = v;
                        }
                        else
                        {
                            colorDic.Add(defineUseColor.Index, (null, item.Value.FieldName));
                        }
                    }
                }
            }

            return colorDic;
        }
    }
}

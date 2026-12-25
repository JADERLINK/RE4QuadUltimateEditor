using PropertyGrid.Drawers.Explicit;
using PropertyGrid.Drawers.MultiSelect;
using System;
using System.Reflection;

namespace AProperty.GeneratePreProp
{
    public class CPreprop<TCategory>(
        string fieldName, 
        int index, 
        FieldInfo fieldInfo, 
        Attribute[] parentsAttributes, 
        TCategory category, 
        APreprop preprop, 
        IProperty property, 
        int[] indexList, 
        MultiSelectionInfo multiSelectionInfo = null, 
        IGetSetMethods getSetMethods = null
        )
    {
        public string FieldName { get; private set; } = fieldName;
        public int Index { get; private set; } = index;
        public FieldInfo FieldInfo { get; private set; } = fieldInfo;
        public Attribute[] ParentsAttributes { get; private set; } = parentsAttributes;
        public TCategory Category { get; private set; } = category;
        public APreprop Preprop { get; private set; } = preprop;
        public IProperty Property { get; private set; } = property;
        public int[] IndexList { get; private set; } = indexList;
        public MultiSelectionInfo MultiSelectionInfo { get; private set; } = multiSelectionInfo;
        public IGetSetMethods GetSetMethods { get; private set; } = getSetMethods;
    }

    public abstract class APreprop(
        Func<ReadOnlySpan<char>> label,
        Func<ReadOnlySpan<char>> offsetDesc,
        Func<ReadOnlySpan<char>> pathTag,
        Func<ReadOnlySpan<char>> description,
        Func<bool> isReadOnly,
        Func<bool> isVisible,
        int indentText = 0
        )
    {
        public readonly Func<ReadOnlySpan<char>> label = label;

        public readonly Func<ReadOnlySpan<char>> offsetDesc = offsetDesc;
        public readonly Func<ReadOnlySpan<char>> pathTag = pathTag;
        public readonly Func<ReadOnlySpan<char>> description = description;

        public readonly Func<bool> isVisible = isVisible;
        public readonly Func<bool> isReadOnly = isReadOnly;

        public readonly int indentText = indentText;
    }

    public class Preprop<TValue>(
        Func<ReadOnlySpan<char>> label,
        Func<ReadOnlySpan<char>> offsetDesc,
        Func<ReadOnlySpan<char>> pathTag,
        Func<ReadOnlySpan<char>> decription,
        Func<TValue> getter,
        Action<TValue> setter,
        ImGuiDrawFunc<TValue> drawFunc,
        Func<bool> isReadOnly,
        Func<bool> isVisible,
        int indentText = 0
        ) : APreprop(label, offsetDesc, pathTag, decription, isReadOnly, isVisible, indentText)
    {
        public readonly Func<TValue> getter = getter;
        public readonly Action<TValue> setter = setter;
        public readonly ImGuiDrawFunc<TValue> drawFunc = drawFunc;
    }

}

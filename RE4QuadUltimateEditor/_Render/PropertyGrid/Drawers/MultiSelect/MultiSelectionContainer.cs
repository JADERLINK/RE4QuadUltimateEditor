using AProperty.GeneratePreProp;
using SimpleEndianBinaryIO;
using System;
using System.Collections.Generic;

namespace PropertyGrid.Drawers.MultiSelect
{
    public class MultiSelectionContainer
    {
        public Dictionary<string, MultiSelectionInfo> InfoPropsDic { get; } = [];
        public Dictionary<string, IGetSetMethods> IGetSetMethodsDic { get; } = [];
        public SetInAnyOffsetRef SetInAnyOffset { get; set; } = null;

        public void MultiAdd<TCategory>(CPreprop<TCategory> item) 
        {
            if (item != null && item.MultiSelectionInfo != null && item.GetSetMethods != null)
            {
                InfoPropsDic.Add(item.FieldName, item.MultiSelectionInfo);
                IGetSetMethodsDic.Add(item.FieldName, item.GetSetMethods);
            }
        }
    }

    public class MultiSelectionInfo( 
        Func<ReadOnlySpan<char>> labelName, 
        Func<ReadOnlySpan<char>> offsetDesc, 
        Func<ReadOnlySpan<char>> pathTag, 
        Func<ReadOnlySpan<char>> description, 
        Type propType, int bytesLength)
    {
        public readonly Func<ReadOnlySpan<char>> labelName = labelName;
        public readonly Func<ReadOnlySpan<char>> offsetDesc = offsetDesc;
        public readonly Func<ReadOnlySpan<char>> pathTag = pathTag;
        public readonly Func<ReadOnlySpan<char>> description = description;
        public readonly Type propType = propType;
        public readonly int bytesLength = bytesLength;
    }

    public interface IGetSetMethods { }

    public class GetSetMethods<T>(Func<T> getFunc, Action<T> setAction) : IGetSetMethods
    {
        public readonly Func<T> GetFunc = getFunc;
        public readonly Action<T> SetAction = setAction;
    }

    public delegate int SetInAnyOffsetFunc(int startOffset, ReadOnlySpan<byte> contentToSet);
    public delegate int GetInAnyOffsetFunc(int startOffset, Span<byte> destinationToGet);

    public class SetInAnyOffsetRef 
    {
        /// <summary>
        /// int SetInAnyOffsetFunc(int startOffset, ReadOnlySpan|byte| contentToSet);
        /// </summary>
        public readonly SetInAnyOffsetFunc SetInAnyOffset;

        /// <summary>
        /// int GetInAnyOffsetFunc(int startOffset, Span|byte| destinationToGet);
        /// </summary>
        public readonly GetInAnyOffsetFunc GetInAnyOffset;

        /// <summary>
        /// Get Current Endianness
        /// </summary>
        public readonly Func<Endianness> GetEndian;

        /// <summary>
        /// Get/Set Value In Any Offset
        /// </summary>
        public readonly MultiSelectionValueConvert GetSetValueInAnyOffset;

        public SetInAnyOffsetRef(SetInAnyOffsetFunc setInAnyOffset, GetInAnyOffsetFunc getInAnyOffset, Func<Endianness> getEndian)
        {
            SetInAnyOffset = setInAnyOffset;
            GetInAnyOffset = getInAnyOffset;
            GetEndian = getEndian;
            GetSetValueInAnyOffset = new MultiSelectionValueConvert(this);
        }
    }

}

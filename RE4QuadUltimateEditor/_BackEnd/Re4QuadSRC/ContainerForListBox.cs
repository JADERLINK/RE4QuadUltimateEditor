using PropertyGrid.Drawers.Explicit;
using Re4QuadSRC.Enums;
using System;
using System.Collections.Generic;

namespace Re4QuadSRC
{
    public class ContainerForListBox<TKey>(string defaultValue, IDictionary<TKey, string> dic) : ICustomList<TKey> where TKey : struct
    {
        public IDictionary<TKey, string> Dic { get; private init; } = dic;
        public string DefaultValue { get; private set; } = defaultValue;
    }


    public readonly struct NewEntryObjForListBox(GroupType ID, byte InitType, string Description) : IEquatable<NewEntryObjForListBox>
    {
        public GroupType ID { get; private init; } = ID;
        public byte InitType { get; private init; } = InitType;
        public string Description { get; private init; } = Description;

        public override string ToString()
        {
            return Description;
        }

        public override bool Equals(object obj)
        {
            return (obj is NewEntryObjForListBox o && o.ID == ID && o.InitType == InitType);
        }

        public override int GetHashCode()
        {
            return (byte)ID * 0x100 + InitType;
        }

        public bool Equals(NewEntryObjForListBox other)
        {
            return other.ID == ID && other.InitType == InitType;
        }

        public static bool operator ==(NewEntryObjForListBox left, NewEntryObjForListBox right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(NewEntryObjForListBox left, NewEntryObjForListBox right)
        {
            return !(left == right);
        }
    }

}

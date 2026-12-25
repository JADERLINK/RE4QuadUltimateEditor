using Re4QuadSRC.Enums;
using SimpleEndianBinaryIO;
using SimpleEndianTypes;

namespace Archives.ZMethods.CustomDelegates
{

    public delegate byte ReturnByte(ushort ID);
    public delegate sbyte ReturnSbyte(ushort ID);
    public delegate short ReturnShort(ushort ID);
    public delegate ushort ReturnUshort(ushort ID);
    public delegate int ReturnInt(ushort ID);
    public delegate uint ReturnUint(ushort ID);
    public delegate float ReturnFloat(ushort ID);
    public delegate INDEX ReturnINDEX(ushort ID);
    public delegate bool ReturnBool(ushort ID);

    //OpenTK
    public delegate OtkVector3 ReturnVector3(ushort ID);
    public delegate OtkVector4 ReturnVector4(ushort ID);
    public delegate OtkMatrix4 ReturnMatrix4(ushort ID);

    // return enum
    public delegate SpecialType ReturnSpecialType(ushort ID);
    public delegate TriggerZoneCategory ReturnTriggerZoneCategory(ushort ID);
    public delegate QuadCustomPointStatus ReturnQuadCustomPointStatus(ushort ID);
    public delegate EffectEntryTableID ReturnEffectEntryTableID(ushort ID);
    public delegate Endianness ReturnEndianness();

}

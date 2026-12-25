using System.Runtime.InteropServices;

namespace SimpleEndianTypes;

[StructLayout(LayoutKind.Explicit, Size = 4)]
public struct RgbaPixel
{
    // Canais individuais de byte
    [FieldOffset(0)] public byte R;
    [FieldOffset(1)] public byte G;
    [FieldOffset(2)] public byte B;
    [FieldOffset(3)] public byte A;

    // Valor inteiro de 32 bits completo (RGBA)
    [FieldOffset(0)] public uint PackedValue;

    //para o sistema de seleção
    [FieldOffset(0)] public ushort LineID;
    [FieldOffset(2)] public byte GroupID;
}
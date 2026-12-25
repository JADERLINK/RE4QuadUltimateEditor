using System;
using System.Runtime.CompilerServices;

namespace Re4QuadUtils
{
    public static class EnumExtensions
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasFlagFast<T>(this T value, T flag) where T : struct, Enum
        {
            // Enums de 4 bytes (int / uint - padrão do C#)
            if (Unsafe.SizeOf<T>() == sizeof(uint))
            {
                uint val = Unsafe.As<T, uint>(ref value);
                uint flg = Unsafe.As<T, uint>(ref flag);
                return (val & flg) == flg; // Retorna verdadeira somente se tiver todos as flags
            }

            // Enums de 1 byte (byte / sbyte)
            if (Unsafe.SizeOf<T>() == sizeof(byte))
            {
                byte val = Unsafe.As<T, byte>(ref value);
                byte flg = Unsafe.As<T, byte>(ref flag);
                return (val & flg) == flg;
            }

            // Enums de 2 bytes (short / ushort)
            if (Unsafe.SizeOf<T>() == sizeof(ushort))
            {
                ushort val = Unsafe.As<T, ushort>(ref value);
                ushort flg = Unsafe.As<T, ushort>(ref flag);
                return (val & flg) == flg;
            }

            // Enums de 8 bytes (long / ulong)
            if (Unsafe.SizeOf<T>() == sizeof(ulong))
            {
                ulong val = Unsafe.As<T, ulong>(ref value);
                ulong flg = Unsafe.As<T, ulong>(ref flag);
                return (val & flg) == flg;
            }

            return false;
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasAtLeastOneFlagFast<T>(this T value, T flag) where T : struct, Enum
        {
            // Enums de 4 bytes (int / uint - padrão do C#)
            if (Unsafe.SizeOf<T>() == sizeof(uint))
            {
                uint val = Unsafe.As<T, uint>(ref value);
                uint flg = Unsafe.As<T, uint>(ref flag);
                return (val & flg) != 0; // Retorna verdadeiro se pelo menos tiver uma das flags
            }

            // Enums de 1 byte (byte / sbyte)
            if (Unsafe.SizeOf<T>() == sizeof(byte))
            {
                byte val = Unsafe.As<T, byte>(ref value);
                byte flg = Unsafe.As<T, byte>(ref flag);
                return (val & flg) != 0;
            }

            // Enums de 2 bytes (short / ushort)
            if (Unsafe.SizeOf<T>() == sizeof(ushort))
            {
                ushort val = Unsafe.As<T, ushort>(ref value);
                ushort flg = Unsafe.As<T, ushort>(ref flag);
                return (val & flg) != 0;
            }

            // Enums de 8 bytes (long / ulong)
            if (Unsafe.SizeOf<T>() == sizeof(ulong))
            {
                ulong val = Unsafe.As<T, ulong>(ref value);
                ulong flg = Unsafe.As<T, ulong>(ref flag);
                return (val & flg) != 0;
            }

            return false;
        }
    }
}

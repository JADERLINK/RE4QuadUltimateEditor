using Archives.ZAttributes;
using Archives.ZAttributes.NumberAttribute;
using Archives.ZAttributes.SpecificProps.CAM;
using SimpleEndianTypes;
using System;
using System.Runtime.InteropServices;

namespace Archives.ZStructs
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Header_CAM_File
    {
        [FieldOffset(0)]
        public fixed byte FullHeader[16];

        // partes do Header
        [FieldOffset(0)] //offset 0, 1, 2 e 3 formato do arquivo, ascii: B404, B403, EMPT;
        public ByteArray4 Magic; //signature

        [FieldOffset(4)] //offset 4: uint8_t nCdat;   // Number of Camera data || table 3
        public byte Number_Camera_Data;

        [FieldOffset(5)] //offset 5: uint8_t nAdat;   // Number of Area data   || table 1 e table 2
        public byte Number_Area_Data;

        [FieldOffset(6)] //offset 6: uint8_t nLdat;   // Number of Lerp data   || table 4
        public byte Number_Lerp_Data;

        [FieldOffset(7)] //offset 7 a 15: u8 padding[9];
        public fixed byte Padding[9];

        public void SetValue(ReadOnlySpan<byte> contentToSet)
        {
            for (int i = 0; i < contentToSet.Length && i < 16; i++)
            {
                FullHeader[i] = contentToSet[i];
            }
            Number_Camera_Data = 0;
            Number_Area_Data = 0;
            Number_Lerp_Data = 0;
        }

        public byte[] Clone()
        {
            byte[] arr = new byte[16];
            for (int i = 0; i < 16; i++)
            {
                arr[i] = FullHeader[i];
            }
            return arr;
        }

        public byte this[int index] { get { return FullHeader[index]; } set { FullHeader[index] = value; } }

    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_CAM_Table1_CamCuts_LineStruct
    {
        /*
         para a table1 os 8 primeiros bytes são iguais em todas as versões
         depois vem 2 offsets, em que no PS4/NS são 8 bytes cada um, em vez de 4 bytes

        Então:
        16 bytes BIG/UHD/PS2
        20 bytes PS4/NS
         */

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[8]; // Todos os campos editaveis disponiveis

        /*
        bitfield AreaAttributes {
        bool Normal : 1; // 01
        bool Battle : 1; // 02
        bool Event : 1;  // 04
        bool Door : 1;   // 08
        bool Once : 1;   // 10
        bool Ahead : 1;  // 20
        bool Direct : 1; // 40
        bool Dislgt : 1; // 80
        };
        */
        [FieldOffset(0x00)]
        public byte AreaAttributes__CAM_Table1;

        [FieldOffset(0x01)]
        public fixed byte Dummy_Padding__CAM_Table1[7]; // aqui é nada, geralmente é um texto

        // for UHD/BIG/PS2
        // U32 AreaData_Offset
        // U32 CameraData_Offset

        // for PS4/NS
        // U64 AreaData_Offset
        // U64 CameraData_Offset
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_CAM_Table2_AreaData_LineStruct // aqui tem a "triggerZone"
    {
        /*
         Os primeiros 40 bytes são os mesmos campos em todas as versões
         
        Sendo:
        48 bytes totais para UHD/BIG/PS2
        56 bytes todais para PS4/NS
         */

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[40]; // Todos os campos editaveis disponiveis

        [FieldOffset(0x00)]
        public byte Enabled__CAM_Table2; //CamBeFlag

        [FieldDescription("Use the same LightGroupOrderID value to link to a group of lights (LIT).")]
        [FieldOffset(0x01)]
        public sbyte Number_Index__CAM_Table2;

        [FieldOffset(0x02)]
        public sbyte Suffix__CAM_Table2;

        [FieldOffset(0x03)]
        public byte AreaAttributes__CAM_Table2;

        [FieldOffset(0x04)]
        public FloatEnd Direction__CAM_Table2;

        [FieldOffset(0x08)]
        public byte CharacterTarget_Type__CAM_Table2;

        [FieldOffset(0x09)]
        public byte AreaAddress_Type__CAM_Table2;

        [FieldOffset(0x0A)]
        public fixed byte Dummy_Padding__CAM_Table2[22]; // aqui é nada, geralmente é um texto

        [FieldOffset(0x20)]
        public FloatEnd Height__CAM_Table2; // campo da "TriggerZone"

        [FieldOffset(0x24)]
        public FloatEnd Floor__CAM_Table2; // campo da "TriggerZone"

        // for UHD/BIG/PS2
        // U32 number_vertices // quantidade de pontos da "TriggerZone"
        // U32 Point3D_verticies // offset para os valores

        // for PS4/NS
        // U32 number_vertices // quantidade de pontos da "TriggerZone"
        // U32 padding // para alinhamento do offset
        // U64 Point3D_verticies // offset para os valores
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_CAM_Table3_CameraData_LineStruct
    {
        /*
        Conteudo parcial
         
        Totais:
        52 bytes UHD/BIG/PS2
        72 bytes PS4/NS
        */

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte Array[16];

        [FieldOffset(0x00)]
        public byte Enabled__CAM_Table_3; //CamBeFlag

        [FieldOffset(0x01)]
        public sbyte Number_Index__CAM_Table_3;

        [UseUpdateMethods(UpdateMethodsFlags.Update_MoveObjSelection | UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x02)]
        public byte CameraType__CAM_Table_3;

        [FieldOffset(0x03)]
        public byte Attribute__CAM_Table_3;

        [FieldOffset(0x04)]
        public FloatEnd Vec3f_X__CAM_Table_3;

        [FieldOffset(0x08)]
        public FloatEnd Vec3f_Y__CAM_Table_3;

        [FieldOffset(0x0C)]
        public FloatEnd Vec3f_Z__CAM_Table_3;

        //[FieldOffset(0x10)][IsNotProperty]
        //public My_CAM_Table3_UHD CAM_Table3_UHD;

        //[FieldOffset(0x10)][IsNotProperty]
        //public My_CAM_Table3_PS4NS CAM_Table3_PS4NS;
    }


    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_CAM_Table3_UHD //unused struct
    {
        [FieldOffset(0x00)]
        public UInt32End Frame_Offset; // somente para CameraType::Motion | CameraType::UpCut, outros é padding[4]

        [FieldOffset(0x04)]
        public My_CAM_Table3_Union Union;
    }


    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_CAM_Table3_PS4NS //unused struct
    {
        [FieldOffset(0x00)]
        public UInt64End Frame_Offset; // somente para CameraType::Motion | CameraType::UpCut, outros é padding[8]

        [FieldOffset(0x08)]
        public My_CAM_Table3_Union Union;
    }



    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_CAM_Table3_Frame
    {
        [IsNotProperty]
        [FieldOffset(0x00)]
        public fixed byte Arr[8];

        [Define_CAM_Frame_RE4_Version(CAM_Frame_RE4_VersionAttr.PS4NS)]
        [FieldOffset(0x00)]
        public ByteArray8 Garbage_Data__PS4NS;

        [Define_CAM_Frame_RE4_Version(CAM_Frame_RE4_VersionAttr.UHD)]
        [FieldOffset(0x00)]
        public ByteArray4 Garbage_Data__UHD;

        [IsNotProperty]
        [FieldOffset(0x00)]
        public UInt32End Frame_Offset__UHD; // somente para CameraType::Motion | CameraType::UpCut, outros é padding[4]
        
        [IsNotProperty]
        [FieldOffset(0x00)]
        public UInt64End Frame_Offset__PS4NS; // somente para CameraType::Motion | CameraType::UpCut, outros é padding[8]
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_CAM_Table3_Union
    {
        // Arr
        [IsNotProperty]
        [FieldOffset(0x00)]
        public fixed byte Arr[12];


        // op1:
        [FieldOffset(0x00)]
        [Define_CAM_Table3_Union_Choice(CAM_Table3_Union_ChoiceAttr.Dummy)]
        public ByteArray4 Dummy_1__CAM_Table3_Union;
        [FieldOffset(0x04)]
        [Define_CAM_Table3_Union_Choice(CAM_Table3_Union_ChoiceAttr.Dummy)]
        public ByteArray4 Dummy_2__CAM_Table3_Union;
        [FieldOffset(0x08)]
        [Define_CAM_Table3_Union_Choice(CAM_Table3_Union_ChoiceAttr.Dummy)]
        public ByteArray4 Dummy_3__CAM_Table3_Union;


        // op2:
        [FieldOffset(0x00)]
        [Define_CAM_Table3_Union_Choice(CAM_Table3_Union_ChoiceAttr.Target)]
        public FloatEnd Target_Vec3f_X__CAM_Table3_Union;
        [FieldOffset(0x04)]
        [Define_CAM_Table3_Union_Choice(CAM_Table3_Union_ChoiceAttr.Target)]
        public FloatEnd Target_Vec3f_Y__CAM_Table3_Union;
        [FieldOffset(0x08)]
        [Define_CAM_Table3_Union_Choice(CAM_Table3_Union_ChoiceAttr.Target)]
        public FloatEnd Target_Vec3f_Z__CAM_Table3_Union;


        // op3:
        [FieldOffset(0x00)]
        [Define_CAM_Table3_Union_Choice(CAM_Table3_Union_ChoiceAttr.FloorRatio)]
        public FloatEnd Floor_Ratio__CAM_Table3_Union;
        [FieldOffset(0x04)]
        [Define_CAM_Table3_Union_Choice(CAM_Table3_Union_ChoiceAttr.FloorRatio)]
        public ByteArray4 Padding_2__CAM_Table3_Union;
        [FieldOffset(0x08)]
        [Define_CAM_Table3_Union_Choice(CAM_Table3_Union_ChoiceAttr.FloorRatio)]
        public ByteArray4 Padding_3__CAM_Table3_Union;

        //Op4
        [FieldOffset(0x00)]
        [Define_CAM_Table3_Union_Choice(CAM_Table3_Union_ChoiceAttr.UInt)]
        public UInt32End Dummy_1__UInt_CAM_Table3_Union;
        [FieldOffset(0x04)]
        [Define_CAM_Table3_Union_Choice(CAM_Table3_Union_ChoiceAttr.UInt)]
        public UInt32End Dummy_2__UInt_CAM_Table3_Union;
        [FieldOffset(0x08)]
        [Define_CAM_Table3_Union_Choice(CAM_Table3_Union_ChoiceAttr.UInt)]
        public UInt32End Dummy_3__UInt_CAM_Table3_Union;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_CAM_Table4_LerpData_LineStruct
    {
        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[16];

        [FieldOffset(0x00)]
        public byte Enabled__CAM_Table_LerpData; //CamBeFlag

        [FieldOffset(0x01)]
        public sbyte Source_Number__CAM_Table_LerpData;

        [FieldOffset(0x02)]
        public sbyte Source_Suffix__CAM_Table_LerpData;

        [FieldOffset(0x03)]
        public sbyte Destination_Number__CAM_Table_LerpData;

        [FieldOffset(0x04)]
        public sbyte Destination_Suffix__CAM_Table_LerpData;

        [FieldOffset(0x05)]
        public byte Attributes__CAM_Table_LerpData;

        [FieldOffset(0x06)]
        public ByteArray2 Padding2__CAM_Table_LerpData;

        [DecNumber]
        [FieldOffset(0x08)]
        public Int32End Interpolate_Frame__CAM_Table_LerpData;

        [FieldOffset(0x0C)]
        public ByteArray4 Padding4__CAM_Table_LerpData;
    }

}

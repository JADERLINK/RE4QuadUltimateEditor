namespace Re4QuadSRC
{
    public static class ZFileConsts
    {
        // 4096 = 0x1000 // 4095 = 0x0FFF
        // 1025 = 0x0401 // 1024 = 0x0400
        //  501 = 0x01F5 //  500 = 0x01F4
        //  256 = 0x0100 //  255 = 0x00FF
        //32768 = 0x8000 //32767 = 0x7FFF 
        //16384 = 0x4000 //16383 = 0x3FFF

        //quantidade limite de objetos de cada arquivo
        public const ushort AmountLimit_ETS = 4096;
        public const ushort AmountLimit_AEV = 4096;
        public const ushort AmountLimit_ITA = 4096;
        public const ushort AmountLimit_DSE = 4096;
        public const ushort AmountLimit_FSE = 4096;
        public const ushort AmountLimit_SAR = 4096;
        public const ushort AmountLimit_EAR = 4096;
        public const ushort AmountLimit_EMI = 4096;
        public const ushort AmountLimit_ESE = 4096;
        public const ushort AmountLimit_QuadCustom = 4096;

        public const ushort AmountLimit_LIT_Groups = 501;
        public const ushort AmountLimit_LIT_Entrys = 4096;

        public const ushort AmountLimit_EFF_Table0 = 1025;
        public const ushort AmountLimit_EFF_Table1 = 1025;
        public const ushort AmountLimit_EFF_Table2 = 1025;
        public const ushort AmountLimit_EFF_Table3 = 1025;
        public const ushort AmountLimit_EFF_Table4 = 1025;
        public const ushort AmountLimit_EFF_Table6 = 1025;
        public const ushort AmountLimit_EFF_Table7and8 = 501;
        public const ushort AmountLimit_EFF_Table9_Group = 501;
        public const ushort AmountLimit_EFF_Table9_entry = 4096;
        public const ushort AmountLimit_EFF_EffectEntry = 4096;

        public const ushort AmountLimit_BLK_Table1 = 501;
        public const ushort AmountLimit_BLK_Table2 = 501;
        public const ushort AmountLimit_BLK_Table3 = 501;

        public const ushort AmountLimit_CAM_Table1 = 256;
        public const ushort AmountLimit_CAM_Table2 = 256;
        public const ushort AmountLimit_CAM_Table3 = 256;
        public const ushort AmountLimit_CAM_Table4 = 256;

        public const ushort AmountLimit_CAM_TRIGGERZONE_POINT = 16384;
        public const ushort AmountLimit_CAM_CAMERA_OBJECT = 16384;
        public const ushort AmountLimit_CAM_SUB_OBJECT = 16384;



        // tamanho da linha de cada arquivo / quantidade de bytes de cada linha

        public const ushort QuadCustomLineArrayLength = 92;
        public const ushort QuadCustomTextLength = 500;


        public const ushort LineArrayLength_ESL = 32;
        public const ushort LineArrayLength_DSE = 12;
        public const ushort LineArrayLength_EAR = 152;
        public const ushort LineArrayLength_SAR = 216;
        public const ushort LineArrayLength_FSE = 132;
        public const ushort LineArrayLength_EMI = 64; // em qualquer versão


        public const ushort LineArrayLength_ESE_PS2 = 48; // para V2007/PS2
        public const ushort LineArrayLength_ESE_UHD = 44; // para BIG/UHD/PS4/NS


        public const ushort LineArrayLength_ETS_PS2 = 64; // para V2007/PS2
        public const ushort LineArrayLength_ETS_UHD = 40; // para BIG/UHD/PS4/NS


        public const ushort LineArrayLength_SPECIAL_UHD_ALL = 156; // BIG/UHD AEV/ITA
        public const ushort LineArrayLength_SPECIAL_ITA_2007PS2 = 176;
        public const ushort LineArrayLength_SPECIAL_AEV_2007PS2 = 160;
        public const ushort LineArrayLength_SPECIAL_ITA_PS4NS = 184;
        public const ushort LineArrayLength_SPECIAL_AEV_PS4NS = 240;


        public const ushort LineArrayLength_BLK_TABLE1 = 12;
        public const ushort LineArrayLength_BLK_TABLE3 = 20;
        public const ushort LineArrayLength_BLK_TABLE2_PS4NS = 64;
        public const ushort LineArrayLength_BLK_TABLE2_UHDBIG = 56;


        public const ushort LineArrayLength_EFF_TABLE_0 = 8;
        public const ushort LineArrayLength_EFF_TABLE_1 = 8;
        public const ushort LineArrayLength_EFF_TABLE_2 = 8;
        public const ushort LineArrayLength_EFF_TABLE_3 = 8;
        public const ushort LineArrayLength_EFF_TABLE_4 = 8;
        public const ushort LineArrayLength_EFF_TABLE_6 = 32;
        public const ushort LineArrayLength_EFF_TABLE_9 = 40;
        public const ushort LineArrayLength_EFF_TableEffectEntry = 300;
        public const ushort LineArrayLength_EFF_TableEffectGroup = 46;


        public const ushort LineArrayLength_LIT_LightEntrys_PS2 = 112; // para V2007/PS2
        public const ushort LineArrayLength_LIT_LightEntrys_UHD = 300; // para BIG/UHD/PS4/NS
        public const ushort LineArrayLength_LIT_LightGroups_PS2 = 100; // para V2007/PS2
        public const ushort LineArrayLength_LIT_LightGroups_UHD = 260; // para BIG/UHD/PS4/NS

        public const ushort LineArrayLength_CAM_TABLE_1 = 8; // todos, sem considerar a parte dos offset

        public const ushort LineArrayLength_CAM_TABLE_2 = 40; // todos, sem considerar a parte dos offset

        public const ushort LineArrayLength_CAM_TABLE_3 = 16; // todos parcial

        public const ushort LineArrayLength_CAM_TABLE_3_FULL_UHD = 32; // linha no UHD/Outros sem a parte dos offsets
        public const ushort LineArrayLength_CAM_TABLE_3_FULL_PS4NS = 36; // linha no PS4/MS sem a parte dos offsets

        public const ushort LineArrayLength_CAM_TABLE_4 = 16; // todos
    }
}

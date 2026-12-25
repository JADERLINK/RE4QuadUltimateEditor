namespace Re4QuadSRC.Enums
{
   public enum GroupType : byte
    {
        // AVISO:
        // A SEGUNDA PARTE DO BYTE É O ENUM: GroupSubType
        // EXCETO PRA 0x0N, 0x1N E 0XFN, QUE É USADO A SEGUNDA PARTE DO BYTE.

        NULL = 0x00, // SCENARIO

        // ARQUIVOS COM UM UNICO OBJETO
        // BASE 0x0N
        ESL = 0x01, // SOMENTE UM OBJETO, AÇÕES: MOVER / ROTACIONAR
        ETS = 0x02, // SOMENTE UM OBJETO, AÇÕES: MOVER / ROTACIONAR / ESCALAR
        EMI = 0x03, // SOMENTE UM OBJETO, AÇÕES: MOVER / ROTACIONAR(Y)
        ESE = 0x04, // SOMENTE UM OBJETO, AÇÕES: MOVER
        EFF_Table9 = 0x05, // SOMENTE UM OBJETO, AÇÕES: MOVER
        EFF_Table7_Effect_0 = 0x06, // SOMENTE UM OBJETO, AÇÕES: MOVER / ROTACIONAR
        EFF_Table8_Effect_1 = 0x07, // SOMENTE UM OBJETO, AÇÕES: MOVER / ROTACIONAR
        EXTRAS = 0x08, // CADA NODE É UM SO OBJETO, AÇÕES: VARIAVEIS
        LIT_ENTRYS = 0x09, // CADA NODE É UM SO OBJETO

        ASHLEYZONE = 0x10, // only in PickUp SelectMode // usando na seleção SecondObj (AshleyHidingZone)

        CAM_Table2 = 0x0A, // Aqui a triggerZone é considerado como um objeto só
        CAM_TRIGGERZONE_POINT = 0x0B, // aqui Representa os pontos da triggerzone da CAM
        CAM_TRIGGERZONE_WALL = 0x0C, // only in PickUp SelectMode // representa cada um dos wall da triggerzone da CAM
        CAM_CAMERA_OBJECT = 0x0D, // representa cada uma das cameras que tem na table 3
        CAM_SUB_OBJECT = 0x0E, // representa cada sub part uma das cameras que tem na table 3

        // NODES COM MULTIPLAS AÇÕES

        ITA = 0x20,

        AEV = 0x30,

        QUAD_CUSTOM = 0x40,

        // SOMENTE TRIGGERZONE
        
        EAR = 0x50,

        FSE = 0x60,
        
        SAR = 0x70,
        
        BLK_Table2 = 0x80,

        //MULTIPLOS OBJETOS

        EFF_EffectEntry = 0xC0,
        
        CAM_Table3 = 0xD0,

        // BASE 0XFN NÃO TEM OBJETO
        LIT_GROUPS = 0xF3,
        CAM_Table1 = 0xF4,
        CAM_Table4 = 0xF5,
        EFF_Table6 = 0xF6,
        EFF_Table0 = 0xF7,
        EFF_Table1 = 0xF8,
        EFF_Table2 = 0xF9,
        EFF_Table3 = 0xFA,
        EFF_Table4 = 0xFB,
        BLK_Table1 = 0xFC,
        BLK_Table3 = 0xFD,
        DSE = 0xFE,

        END_BACKGROUND = 0xFF // FUNDO DA IMAGEM
    }

    public enum SubObjType : byte 
    {
        MAIN_OBJ = 0x00, // NODE | OBJETO | TRIGGERZONE COMO OBJETO
        __TRIGGERZONE_CORNER_0 = 0x01, // TRIGGERZONE CORNER_0
        __TRIGGERZONE_CORNER_1 = 0x02, // TRIGGERZONE CORNER_1
        __TRIGGERZONE_CORNER_2 = 0x03, // TRIGGERZONE CORNER_2
        __TRIGGERZONE_CORNER_3 = 0x04, // TRIGGERZONE CORNER_3
        __TRIGGERZONE_WALL_01 = 0x05,  // TRIGGERZONE CORNER_0 + CORNER_1
        __TRIGGERZONE_WALL_12 = 0x06,  // TRIGGERZONE CORNER_1 + CORNER_2
        __TRIGGERZONE_WALL_23 = 0x07,  // TRIGGERZONE CORNER_2 + CORNER_3
        __TRIGGERZONE_WALL_30 = 0x08,  // TRIGGERZONE CORNER_3 + CORNER_0
        __TRIGGERZONE_TOP = 0x09,      // PODE SELECIONAR O TOPO DA TRIGGERZONE
        __TRIGGERZONE_FLOOR = 0x0A,    // PODE SELECIONAR O CHÃO DA TRIGGERZONE
        __SPECIAL_ITEM = 0x0B,         // REPRESENTA O OBJETO DE ITEM
        __SPECIAL_AURA = 0x0C,         // REPRESENTA A AURA DO ITEM (TEM UMA POSIÇÃO)
        __SECOND_OBJ = 0x0D,           // REPRESENTA O SEGUNDO OBJETO  // REPRESENTA O WALL QUE FICA JUNTO COM O NODE DO POINT DA TRIGGERZONE DA CAM // REPRESENTA ASHLEYZONE
        __RESERVED_E = 0x0E,
        __RESERVED_F = 0x0F,

        // RESERVADO 0xYZ sendo Y maior que 0

        ___NULL = 0xFF, // usado no sistema de seleção
    }
}

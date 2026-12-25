using Re4QuadLangSRC;
using System;
using System.Collections.Generic;

namespace Re4QuadSRC
{
    public static class BitflagPropData
    {
        public static List<byte> ValidFlagslist;
        public static Dictionary<byte, Func<ReadOnlySpan<char>>> CAM_AreaAttributes_DIC;
        public static Dictionary<byte, Func<ReadOnlySpan<char>>> CAM_CameraAttributes_DIC;
        public static Dictionary<byte, Func<ReadOnlySpan<char>>> CAM_CameraAttributesBeside_DIC;
        public static Dictionary<byte, Func<ReadOnlySpan<char>>> CAM_CharacterTarget_DIC;
        public static Dictionary<byte, Func<ReadOnlySpan<char>>> CAM_AreaAddress_DIC;

        public static Dictionary<byte, Func<ReadOnlySpan<char>>> SPECIAL_ItemObjectFlag_DIC;
        public static Dictionary<byte, Func<ReadOnlySpan<char>>> SPECIAL_PositionSetFlag_DIC;
        public static Dictionary<byte, Func<ReadOnlySpan<char>>> SPECIAL_Hit_Type_DIC;
        public static Dictionary<byte, Func<ReadOnlySpan<char>>> SPECIAL_Trigger_Type_DIC;
        public static Dictionary<byte, Func<ReadOnlySpan<char>>> SPECIAL_Target_Type_DIC;
        public static Dictionary<byte, Func<ReadOnlySpan<char>>> SPECIAL_Damage_Flags_DIC;

        public static Dictionary<byte, Func<ReadOnlySpan<char>>> LIT_LightMask_DIC;
        public static Dictionary<byte, Func<ReadOnlySpan<char>>> LIT_ObjectSettingsAttributes_DIC;

        public static void StartSetBitflagPropData()
        {
            ValidFlagslist = [0x01, 0x02, 0x04, 0x08, 0x10, 0x20, 0x40, 0x80];

            CAM_AreaAttributes_DIC = [];
            CAM_AreaAttributes_DIC.Add(0x01, () => LangText.Bitflag_CAM_AreaAttributes_1);
            CAM_AreaAttributes_DIC.Add(0x02, () => LangText.Bitflag_CAM_AreaAttributes_2);
            CAM_AreaAttributes_DIC.Add(0x04, () => LangText.Bitflag_CAM_AreaAttributes_3);
            CAM_AreaAttributes_DIC.Add(0x08, () => LangText.Bitflag_CAM_AreaAttributes_4);
            CAM_AreaAttributes_DIC.Add(0x10, () => LangText.Bitflag_CAM_AreaAttributes_5);
            CAM_AreaAttributes_DIC.Add(0x20, () => LangText.Bitflag_CAM_AreaAttributes_6);
            CAM_AreaAttributes_DIC.Add(0x40, () => LangText.Bitflag_CAM_AreaAttributes_7);
            CAM_AreaAttributes_DIC.Add(0x80, () => LangText.Bitflag_CAM_AreaAttributes_8);

            CAM_CameraAttributes_DIC = [];
            CAM_CameraAttributes_DIC.Add(0x01, () => LangText.Bitflag_CAM_CameraAttributes_1);
            CAM_CameraAttributes_DIC.Add(0x02, () => LangText.Bitflag_CAM_CameraAttributes_2);
            CAM_CameraAttributes_DIC.Add(0x04, () => LangText.Bitflag_CAM_CameraAttributes_3);
            CAM_CameraAttributes_DIC.Add(0x08, () => LangText.Bitflag_CAM_CameraAttributes_4);
            CAM_CameraAttributes_DIC.Add(0x10, () => LangText.Bitflag_CAM_CameraAttributes_5);
            CAM_CameraAttributes_DIC.Add(0x20, () => LangText.Bitflag_CAM_CameraAttributes_6);
            CAM_CameraAttributes_DIC.Add(0x40, () => LangText.Bitflag_CAM_CameraAttributes_7);
            CAM_CameraAttributes_DIC.Add(0x80, () => LangText.Bitflag_CAM_CameraAttributes_8);

            CAM_CameraAttributesBeside_DIC = [];
            CAM_CameraAttributesBeside_DIC.Add(0x01, () => LangText.Bitflag_CAM_CameraAttributesBeside_1);
            CAM_CameraAttributesBeside_DIC.Add(0x02, () => LangText.Bitflag_CAM_CameraAttributesBeside_2);
            CAM_CameraAttributesBeside_DIC.Add(0x04, () => LangText.Bitflag_CAM_CameraAttributesBeside_3);
            CAM_CameraAttributesBeside_DIC.Add(0x08, () => LangText.Bitflag_CAM_CameraAttributesBeside_4);
            CAM_CameraAttributesBeside_DIC.Add(0x10, () => LangText.Bitflag_CAM_CameraAttributesBeside_5);
            CAM_CameraAttributesBeside_DIC.Add(0x20, () => LangText.Bitflag_CAM_CameraAttributesBeside_6);
            CAM_CameraAttributesBeside_DIC.Add(0x40, () => LangText.Bitflag_CAM_CameraAttributesBeside_7);
            CAM_CameraAttributesBeside_DIC.Add(0x80, () => LangText.Bitflag_CAM_CameraAttributesBeside_8);

            CAM_CharacterTarget_DIC = [];
            CAM_CharacterTarget_DIC.Add(0x01, () => LangText.Bitflag_CAM_CharacterTarget_1);
            CAM_CharacterTarget_DIC.Add(0x02, () => LangText.Bitflag_CAM_CharacterTarget_2);
            CAM_CharacterTarget_DIC.Add(0x04, () => LangText.Bitflag_CAM_CharacterTarget_3);
            CAM_CharacterTarget_DIC.Add(0x08, () => LangText.Bitflag_CAM_CharacterTarget_4);
            CAM_CharacterTarget_DIC.Add(0x10, () => LangText.Bitflag_CAM_CharacterTarget_5);
            CAM_CharacterTarget_DIC.Add(0x20, () => LangText.Bitflag_CAM_CharacterTarget_6);
            CAM_CharacterTarget_DIC.Add(0x40, () => LangText.Bitflag_CAM_CharacterTarget_7);
            CAM_CharacterTarget_DIC.Add(0x80, () => LangText.Bitflag_CAM_CharacterTarget_8);

            CAM_AreaAddress_DIC = [];
            CAM_AreaAddress_DIC.Add(0x01, () => LangText.Bitflag_CAM_AreaAddress_1);
            CAM_AreaAddress_DIC.Add(0x02, () => LangText.Bitflag_CAM_AreaAddress_2);
            CAM_AreaAddress_DIC.Add(0x04, () => LangText.Bitflag_CAM_AreaAddress_3);
            CAM_AreaAddress_DIC.Add(0x08, () => LangText.Bitflag_CAM_AreaAddress_4);
            CAM_AreaAddress_DIC.Add(0x10, () => LangText.Bitflag_CAM_AreaAddress_5);
            CAM_AreaAddress_DIC.Add(0x20, () => LangText.Bitflag_CAM_AreaAddress_6);
            CAM_AreaAddress_DIC.Add(0x40, () => LangText.Bitflag_CAM_AreaAddress_7);
            CAM_AreaAddress_DIC.Add(0x80, () => LangText.Bitflag_CAM_AreaAddress_8);


            SPECIAL_ItemObjectFlag_DIC = [];
            SPECIAL_ItemObjectFlag_DIC.Add(0x01, () => LangText.Bitflag_Special_ItemObjectFlag_1);
            SPECIAL_ItemObjectFlag_DIC.Add(0x02, () => LangText.Bitflag_Special_ItemObjectFlag_2);
            SPECIAL_ItemObjectFlag_DIC.Add(0x04, () => LangText.Bitflag_Special_ItemObjectFlag_3);
            SPECIAL_ItemObjectFlag_DIC.Add(0x08, () => LangText.Bitflag_Special_ItemObjectFlag_4);
            SPECIAL_ItemObjectFlag_DIC.Add(0x10, () => LangText.Bitflag_Special_ItemObjectFlag_5);
            SPECIAL_ItemObjectFlag_DIC.Add(0x20, () => LangText.Bitflag_Special_ItemObjectFlag_6);
            SPECIAL_ItemObjectFlag_DIC.Add(0x40, () => LangText.Bitflag_Special_ItemObjectFlag_7);
            SPECIAL_ItemObjectFlag_DIC.Add(0x80, () => LangText.Bitflag_Special_ItemObjectFlag_8);

            SPECIAL_PositionSetFlag_DIC = [];
            SPECIAL_PositionSetFlag_DIC.Add(0x01, () => LangText.Bitflag_Special_PositionSetFlag_1);
            SPECIAL_PositionSetFlag_DIC.Add(0x02, () => LangText.Bitflag_Special_PositionSetFlag_2);
            SPECIAL_PositionSetFlag_DIC.Add(0x04, () => LangText.Bitflag_Special_PositionSetFlag_3);
            SPECIAL_PositionSetFlag_DIC.Add(0x08, () => LangText.Bitflag_Special_PositionSetFlag_4);
            SPECIAL_PositionSetFlag_DIC.Add(0x10, () => LangText.Bitflag_Special_PositionSetFlag_5);
            SPECIAL_PositionSetFlag_DIC.Add(0x20, () => LangText.Bitflag_Special_PositionSetFlag_6);
            SPECIAL_PositionSetFlag_DIC.Add(0x40, () => LangText.Bitflag_Special_PositionSetFlag_7);
            SPECIAL_PositionSetFlag_DIC.Add(0x80, () => LangText.Bitflag_Special_PositionSetFlag_8);

            SPECIAL_Hit_Type_DIC = [];
            SPECIAL_Hit_Type_DIC.Add(0x01, () => LangText.Bitflag_Special_Hit_Type_1);
            SPECIAL_Hit_Type_DIC.Add(0x02, () => LangText.Bitflag_Special_Hit_Type_2);
            SPECIAL_Hit_Type_DIC.Add(0x04, () => LangText.Bitflag_Special_Hit_Type_3);
            SPECIAL_Hit_Type_DIC.Add(0x08, () => LangText.Bitflag_Special_Hit_Type_4);
            SPECIAL_Hit_Type_DIC.Add(0x10, () => LangText.Bitflag_Special_Hit_Type_5);
            SPECIAL_Hit_Type_DIC.Add(0x20, () => LangText.Bitflag_Special_Hit_Type_6);
            SPECIAL_Hit_Type_DIC.Add(0x40, () => LangText.Bitflag_Special_Hit_Type_7);
            SPECIAL_Hit_Type_DIC.Add(0x80, () => LangText.Bitflag_Special_Hit_Type_8);

            SPECIAL_Trigger_Type_DIC = [];
            SPECIAL_Trigger_Type_DIC.Add(0x01, () => LangText.Bitflag_Special_Trigger_Type_1);
            SPECIAL_Trigger_Type_DIC.Add(0x02, () => LangText.Bitflag_Special_Trigger_Type_2);
            SPECIAL_Trigger_Type_DIC.Add(0x04, () => LangText.Bitflag_Special_Trigger_Type_3);
            SPECIAL_Trigger_Type_DIC.Add(0x08, () => LangText.Bitflag_Special_Trigger_Type_4);
            SPECIAL_Trigger_Type_DIC.Add(0x10, () => LangText.Bitflag_Special_Trigger_Type_5);
            SPECIAL_Trigger_Type_DIC.Add(0x20, () => LangText.Bitflag_Special_Trigger_Type_6);
            SPECIAL_Trigger_Type_DIC.Add(0x40, () => LangText.Bitflag_Special_Trigger_Type_7);
            SPECIAL_Trigger_Type_DIC.Add(0x80, () => LangText.Bitflag_Special_Trigger_Type_8);

            SPECIAL_Target_Type_DIC = [];
            SPECIAL_Target_Type_DIC.Add(0x01, () => LangText.Bitflag_Special_Target_Type_1);
            SPECIAL_Target_Type_DIC.Add(0x02, () => LangText.Bitflag_Special_Target_Type_2);
            SPECIAL_Target_Type_DIC.Add(0x04, () => LangText.Bitflag_Special_Target_Type_3);
            SPECIAL_Target_Type_DIC.Add(0x08, () => LangText.Bitflag_Special_Target_Type_4);
            SPECIAL_Target_Type_DIC.Add(0x10, () => LangText.Bitflag_Special_Target_Type_5);
            SPECIAL_Target_Type_DIC.Add(0x20, () => LangText.Bitflag_Special_Target_Type_6);
            SPECIAL_Target_Type_DIC.Add(0x40, () => LangText.Bitflag_Special_Target_Type_7);
            SPECIAL_Target_Type_DIC.Add(0x80, () => LangText.Bitflag_Special_Target_Type_8);

            SPECIAL_Damage_Flags_DIC = [];
            SPECIAL_Damage_Flags_DIC.Add(0x01, () => LangText.Bitflag_Special_Damage_Flags_1);
            SPECIAL_Damage_Flags_DIC.Add(0x02, () => LangText.Bitflag_Special_Damage_Flags_2);
            SPECIAL_Damage_Flags_DIC.Add(0x04, () => LangText.Bitflag_Special_Damage_Flags_3);
            SPECIAL_Damage_Flags_DIC.Add(0x08, () => LangText.Bitflag_Special_Damage_Flags_4);
            SPECIAL_Damage_Flags_DIC.Add(0x10, () => LangText.Bitflag_Special_Damage_Flags_5);
            SPECIAL_Damage_Flags_DIC.Add(0x20, () => LangText.Bitflag_Special_Damage_Flags_6);
            SPECIAL_Damage_Flags_DIC.Add(0x40, () => LangText.Bitflag_Special_Damage_Flags_7);
            SPECIAL_Damage_Flags_DIC.Add(0x80, () => LangText.Bitflag_Special_Damage_Flags_8);

            LIT_LightMask_DIC = [];
            LIT_LightMask_DIC.Add(0x01, () => LangText.Bitflag_LIT_LightMask_1);
            LIT_LightMask_DIC.Add(0x02, () => LangText.Bitflag_LIT_LightMask_2);
            LIT_LightMask_DIC.Add(0x04, () => LangText.Bitflag_LIT_LightMask_3);
            LIT_LightMask_DIC.Add(0x08, () => LangText.Bitflag_LIT_LightMask_4);
            LIT_LightMask_DIC.Add(0x10, () => LangText.Bitflag_LIT_LightMask_5);
            LIT_LightMask_DIC.Add(0x20, () => LangText.Bitflag_LIT_LightMask_6);
            LIT_LightMask_DIC.Add(0x40, () => LangText.Bitflag_LIT_LightMask_7);
            LIT_LightMask_DIC.Add(0x80, () => LangText.Bitflag_LIT_LightMask_8);

            LIT_ObjectSettingsAttributes_DIC = [];
            LIT_ObjectSettingsAttributes_DIC.Add(0x01, () => LangText.Bitflag_LIT_ObjectSettingsAttributes_1);
            LIT_ObjectSettingsAttributes_DIC.Add(0x02, () => LangText.Bitflag_LIT_ObjectSettingsAttributes_2);
            LIT_ObjectSettingsAttributes_DIC.Add(0x04, () => LangText.Bitflag_LIT_ObjectSettingsAttributes_3);
            LIT_ObjectSettingsAttributes_DIC.Add(0x08, () => LangText.Bitflag_LIT_ObjectSettingsAttributes_4);
            LIT_ObjectSettingsAttributes_DIC.Add(0x10, () => LangText.Bitflag_LIT_ObjectSettingsAttributes_5);
            LIT_ObjectSettingsAttributes_DIC.Add(0x20, () => LangText.Bitflag_LIT_ObjectSettingsAttributes_6);
            LIT_ObjectSettingsAttributes_DIC.Add(0x40, () => LangText.Bitflag_LIT_ObjectSettingsAttributes_7);
            LIT_ObjectSettingsAttributes_DIC.Add(0x80, () => LangText.Bitflag_LIT_ObjectSettingsAttributes_8);
        }

    }
}

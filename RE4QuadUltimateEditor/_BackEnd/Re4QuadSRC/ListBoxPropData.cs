using Archives.ZAttributes.SpecificProps.Category;
using Re4QuadLangSRC;
using Re4QuadSRC.Enums;
using System.Collections.Generic;

namespace Re4QuadSRC
{
    /// <summary>
    /// Conteudo usado nas Listbox/ComboBox
    /// </summary>
    public static class ListBoxPropData
    {
        // listas de objetos a serem selecionados nos list box

        public static ContainerForListBox<ushort> Enemies_List;
        public static ContainerForListBox<ushort> Items_List;
        public static ContainerForListBox<ushort> Etcmodels_List;
        public static ContainerForListBox<uint> QuadCustomModelID_List;


        public static ContainerForListBox<byte> EnemyEnable_List;
        public static ContainerForListBox<bool> FloatType_List;
        public static ContainerForListBox<SpecialType> SpecialType_List;
        public static ContainerForListBox<RefInteractionType> RefInteractionType_List;
        public static ContainerForListBox<RefInteractionType> SnakeInBoxAddonRefInteractionType_List;
        public static ContainerForListBox<byte> TriggerZoneCategory_List;
        public static ContainerForListBox<byte> Special_ItemAuraType_List;
        public static ContainerForListBox<byte> Special_PromptMessage_List;
        public static ContainerForListBox<byte> Special_MessageColor_List;
        public static ContainerForListBox<byte> QuadCustomPointStatus_List;
        public static ContainerForListBox<FSE_SubType> FSE_Type_List;
        public static ContainerForListBox<byte> CAM_CameraType_List;
        public static ContainerForListBox<byte> SPECIAL_Damage_Type_List;

        public static ContainerForListBox<byte> LIT_Parameter_Type_List;
        public static ContainerForListBox<byte> LIT_Attribute_Type_List;
        public static ContainerForListBox<byte> LIT_ObjectSettingsParent_List;

        public static IEnumerable<(long ID, string DESC)> YieldQuadCustomModelIDFromList()
        {
            foreach (var item in QuadCustomModelID_List.Dic)
            {
                yield return (item.Key, item.Value);
            }
        }

        public static IEnumerable<(long ID, string DESC)> YieldEtcModelsFromList()
        {
            foreach (var item in Etcmodels_List.Dic)
            {
                yield return (item.Key, item.Value);
            }
        }

        public static IEnumerable<(long ID, string DESC)> YieldItemsFromList()
        {
            foreach (var item in Items_List.Dic)
            {
                yield return (item.Key, item.Value);
            }
        }

        public static IEnumerable<(long ID, string DESC)> YieldPromptMessageFromList()
        {
            foreach (var item in Special_PromptMessage_List.Dic)
            {
                yield return (item.Key, item.Value);
            }
        }

        public static IEnumerable<(long ID, string DESC)> GetEnemiesFromList()
        {
            foreach (var item in Enemies_List.Dic)
            {
                yield return (item.Key, item.Value);
            }
        }

        public static IEnumerable<(long ID, string DESC)> YieldAnyFromList()
        {
            foreach (var item in Enemies_List.Dic)
            {
                yield return (item.Key, item.Value);
            }

            foreach (var item in Etcmodels_List.Dic)
            {
                yield return (item.Key, item.Value);
            }

            foreach (var item in Items_List.Dic)
            {
                yield return (item.Key, item.Value);
            }

            foreach (var item in Special_PromptMessage_List.Dic)
            {
                yield return (item.Key, item.Value);
            }
        }


        public static void StartSetListBoxPropData()
        {
            Dictionary<bool, string> floatType = new Dictionary<bool, string>();
            floatType.Add(false, LangText.ListBox_FloatType_Disable);
            floatType.Add(true, LangText.ListBox_FloatType_Enable);
            FloatType_List = new ContainerForListBox<bool>(string.Empty, floatType);

            Dictionary<byte, string> enemyEnable = new Dictionary<byte, string>();
            enemyEnable.Add(0x00, "00: " + LangText.ListBox_Disable);
            enemyEnable.Add(0x01, "01: " + LangText.ListBox_Enable);
            EnemyEnable_List = new ContainerForListBox<byte>(LangText.ListBox_Another_Value, enemyEnable);

            Dictionary<byte, string> triggerZoneCategory = new Dictionary<byte, string>();
            triggerZoneCategory.Add(0x00, "00: " + LangText.ListBox_TriggerZone_Category_00);
            triggerZoneCategory.Add(0x01, "01: " + LangText.ListBox_TriggerZone_Category_01);
            triggerZoneCategory.Add(0x02, "02: " + LangText.ListBox_TriggerZone_Category_02);
            TriggerZoneCategory_List = new ContainerForListBox<byte>(LangText.ListBox_TriggerZone_Category_Another_Value, triggerZoneCategory);

            Dictionary<byte, string> quadCustomPointStatus = new Dictionary<byte, string>();
            quadCustomPointStatus.Add(0x00, "00: " + LangText.ListBox_QuadCustomPointStatus_00);
            quadCustomPointStatus.Add(0x01, "01: " + LangText.ListBox_QuadCustomPointStatus_01);
            quadCustomPointStatus.Add(0x02, "02: " + LangText.ListBox_QuadCustomPointStatus_02);
            QuadCustomPointStatus_List = new ContainerForListBox<byte>(LangText.ListBox_QuadCustomPointStatus_Another_Value, quadCustomPointStatus);

            Dictionary<RefInteractionType, string> refInteractionType = new Dictionary<RefInteractionType, string>();
            Dictionary<RefInteractionType, string> snakeAddonRefIType = new Dictionary<RefInteractionType, string>();

            refInteractionType.Add(RefInteractionType.Disable, "00: " + LangText.ListBox_RefInteractionType_00);
            snakeAddonRefIType.Add(RefInteractionType.Disable, "00: " + LangText.ListBox_RefInteractionType_00);
            refInteractionType.Add(RefInteractionType.Enemy, "01: " + LangText.ListBox_RefInteractionType_01_Enemy);
            snakeAddonRefIType.Add(RefInteractionType.Enemy, "01: " + LangText.ListBox_RefInteractionType_01_Enemy);
            refInteractionType.Add(RefInteractionType.EtcModel, "02: " + LangText.ListBox_RefInteractionType_02_EtcModel);
            snakeAddonRefIType.Add(RefInteractionType.EtcModel, "02: " + LangText.ListBox_RefInteractionType_02_EtcModel);

            snakeAddonRefIType.Add(RefInteractionType.EnemyPersistentlySpawn, "03: " + LangText.ListBox_RefInteractionType_03_Enemy_Persistently_Spawn);
            RefInteractionType_List = new ContainerForListBox<RefInteractionType>(LangText.ListBox_RefInteractionType_Another_Value, refInteractionType);
            SnakeInBoxAddonRefInteractionType_List = new ContainerForListBox<RefInteractionType>(LangText.ListBox_RefInteractionType_Another_Value, snakeAddonRefIType);

            Dictionary<byte, string> itemAuraType = new Dictionary<byte, string>();
            itemAuraType.Add(0x00, "00: " + LangText.ListBox_ItemAuraType_00);
            itemAuraType.Add(0x01, "01: " + LangText.ListBox_ItemAuraType_01);
            itemAuraType.Add(0x02, "02: " + LangText.ListBox_ItemAuraType_02);
            itemAuraType.Add(0x03, "03: " + LangText.ListBox_ItemAuraType_03);
            itemAuraType.Add(0x04, "04: " + LangText.ListBox_ItemAuraType_04);
            itemAuraType.Add(0x05, "05: " + LangText.ListBox_ItemAuraType_05);
            itemAuraType.Add(0x06, "06: " + LangText.ListBox_ItemAuraType_06);
            itemAuraType.Add(0x07, "07: " + LangText.ListBox_ItemAuraType_07);
            itemAuraType.Add(0x08, "08: " + LangText.ListBox_ItemAuraType_08);
            itemAuraType.Add(0x09, "09: " + LangText.ListBox_ItemAuraType_09);
            Special_ItemAuraType_List = new ContainerForListBox<byte>(LangText.ListBox_ItemAuraType_Another_Value, itemAuraType);

            Dictionary<byte, string> messageColor = new Dictionary<byte, string>();
            messageColor.Add(0x00, "00: " + LangText.ListBox_MessageColor_00);
            messageColor.Add(0x01, "01: " + LangText.ListBox_MessageColor_01);
            messageColor.Add(0x02, "02: " + LangText.ListBox_MessageColor_02);
            Special_MessageColor_List = new ContainerForListBox<byte>(LangText.ListBox_MessageColor_Another_Value, messageColor);

            Dictionary<SpecialType, string> specialType = new Dictionary<SpecialType, string>();
            specialType.Add(SpecialType.T00_GeneralPurpose, LangText.SpecialType00_GeneralPurpose);
            specialType.Add(SpecialType.T01_WarpDoor, LangText.SpecialType01_WarpDoor);
            specialType.Add(SpecialType.T02_CutSceneEvents, LangText.SpecialType02_CutSceneEvents);
            specialType.Add(SpecialType.T03_Items, LangText.SpecialType03_Items);
            specialType.Add(SpecialType.T04_GroupedEnemyTrigger, LangText.SpecialType04_GroupedEnemyTrigger);
            specialType.Add(SpecialType.T05_Message, LangText.SpecialType05_Message);
            specialType.Add(SpecialType.T06_Unused, LangText.SpecialType06_Unused);
            specialType.Add(SpecialType.T07_Unused, LangText.SpecialType07_Unused);
            specialType.Add(SpecialType.T08_TypeWriter, LangText.SpecialType08_TypeWriter);
            specialType.Add(SpecialType.T09_Unused, LangText.SpecialType09_Unused);
            specialType.Add(SpecialType.T0A_DamagesThePlayer, LangText.SpecialType0A_DamagesThePlayer);
            specialType.Add(SpecialType.T0B_FalseCollision, LangText.SpecialType0B_FalseCollision);
            specialType.Add(SpecialType.T0C_Unused, LangText.SpecialType0C_Unused);
            specialType.Add(SpecialType.T0D_FieldInfo, LangText.SpecialType0D_FieldInfo);
            specialType.Add(SpecialType.T0E_Crouch, LangText.SpecialType0E_Crouch);
            specialType.Add(SpecialType.T0F_Unused, LangText.SpecialType0F_Unused);
            specialType.Add(SpecialType.T10_FixedLadderClimbUp, LangText.SpecialType10_FixedLadderClimbUp);
            specialType.Add(SpecialType.T11_ItemDependentEvents, LangText.SpecialType11_ItemDependentEvents);
            specialType.Add(SpecialType.T12_AshleyHideCommand, LangText.SpecialType12_AshleyHideCommand);
            specialType.Add(SpecialType.T13_LocalTeleportation, LangText.SpecialType13_LocalTeleportation);
            specialType.Add(SpecialType.T14_UsedForElevators, LangText.SpecialType14_UsedForElevators);
            specialType.Add(SpecialType.T15_AdaGrappleGun, LangText.SpecialType15_AdaGrappleGun);
            SpecialType_List = new ContainerForListBox<SpecialType>(LangText.SpecialTypeUnspecifiedType, specialType);

            Dictionary<FSE_SubType, string> FSE_Type = new Dictionary<FSE_SubType, string>();
            FSE_Type.Add(FSE_SubType.SubType_FootSE, "00: " + LangText.ListBox_FSE_Type_FootSE);
            FSE_Type.Add(FSE_SubType.SubType_SEVolumeControl, "01: " + LangText.ListBox_FSE_Type_SEVolumeControl);
            FSE_Type.Add(FSE_SubType.SubType_BMGVolumeControl, "02: " + LangText.ListBox_FSE_Type_BMGVolumeControl);
            FSE_Type.Add(FSE_SubType.SubType_ThunderVolume, "03: " + LangText.ListBox_FSE_Type_ThunderVolume);
            FSE_Type_List = new ContainerForListBox<FSE_SubType>(LangText.ListBox_FSE_Type_Unknown, FSE_Type);

            Dictionary<byte, string> CAM_CameraType = new Dictionary<byte, string>();
            CAM_CameraType.Add(0x00, "00: " + LangText.ListBox_CAM_CameraType_00);
            CAM_CameraType.Add(0x01, "01: " + LangText.ListBox_CAM_CameraType_01);
            CAM_CameraType.Add(0x02, "02: " + LangText.ListBox_CAM_CameraType_02);
            CAM_CameraType.Add(0x03, "03: " + LangText.ListBox_CAM_CameraType_03);
            CAM_CameraType.Add(0x04, "04: " + LangText.ListBox_CAM_CameraType_04);
            CAM_CameraType.Add(0x05, "05: " + LangText.ListBox_CAM_CameraType_05);
            CAM_CameraType.Add(0x06, "06: " + LangText.ListBox_CAM_CameraType_06);
            CAM_CameraType.Add(0x07, "07: " + LangText.ListBox_CAM_CameraType_07);
            CAM_CameraType.Add(0x08, "08: " + LangText.ListBox_CAM_CameraType_08);
            CAM_CameraType_List = new ContainerForListBox<byte>(LangText.ListBox_CAM_CameraType_Another_Value, CAM_CameraType);

            Dictionary<byte, string> SPECIAL_Damage_Type = new Dictionary<byte, string>();
            SPECIAL_Damage_Type.Add(0x00, "00: " + LangText.ListBox_SPECIAL_Damage_Type_00);
            SPECIAL_Damage_Type.Add(0x01, "01: " + LangText.ListBox_SPECIAL_Damage_Type_01);
            SPECIAL_Damage_Type.Add(0x02, "02: " + LangText.ListBox_SPECIAL_Damage_Type_02);
            SPECIAL_Damage_Type.Add(0x03, "03: " + LangText.ListBox_SPECIAL_Damage_Type_03);
            SPECIAL_Damage_Type.Add(0x04, "04: " + LangText.ListBox_SPECIAL_Damage_Type_04);
            SPECIAL_Damage_Type.Add(0x05, "05: " + LangText.ListBox_SPECIAL_Damage_Type_05);
            SPECIAL_Damage_Type.Add(0x06, "06: " + LangText.ListBox_SPECIAL_Damage_Type_06);
            SPECIAL_Damage_Type_List = new ContainerForListBox<byte>(LangText.ListBox_SPECIAL_Damage_Type_Another_Value, SPECIAL_Damage_Type);

            Dictionary<byte, string> LIT_Parameter_Type = new Dictionary<byte, string>();
            LIT_Parameter_Type.Add(0x00, "00: " + LangText.ListBox_LIT_Parameter_Type_00);
            LIT_Parameter_Type.Add(0x01, "01: " + LangText.ListBox_LIT_Parameter_Type_01);
            LIT_Parameter_Type.Add(0x02, "02: " + LangText.ListBox_LIT_Parameter_Type_02);
            LIT_Parameter_Type.Add(0x03, "03: " + LangText.ListBox_LIT_Parameter_Type_03);
            LIT_Parameter_Type.Add(0x04, "04: " + LangText.ListBox_LIT_Parameter_Type_04);
            LIT_Parameter_Type.Add(0x05, "05: " + LangText.ListBox_LIT_Parameter_Type_05);
            LIT_Parameter_Type.Add(0x06, "06: " + LangText.ListBox_LIT_Parameter_Type_06);
            LIT_Parameter_Type.Add(0x07, "07: " + LangText.ListBox_LIT_Parameter_Type_07);
            LIT_Parameter_Type_List = new ContainerForListBox<byte>(LangText.ListBox_LIT_Parameter_Type_Another_Value, LIT_Parameter_Type);

            Dictionary<byte, string> LIT_Attribute_Type = new Dictionary<byte, string>();
            LIT_Attribute_Type.Add(0x00, "00: " + LangText.ListBox_LIT_Attribute_Type_00);
            LIT_Attribute_Type.Add(0x01, "01: " + LangText.ListBox_LIT_Attribute_Type_01);
            LIT_Attribute_Type.Add(0x02, "02: " + LangText.ListBox_LIT_Attribute_Type_02);
            LIT_Attribute_Type.Add(0x03, "03: " + LangText.ListBox_LIT_Attribute_Type_03);
            LIT_Attribute_Type.Add(0x04, "04: " + LangText.ListBox_LIT_Attribute_Type_04);
            LIT_Attribute_Type.Add(0x05, "05: " + LangText.ListBox_LIT_Attribute_Type_05);
            LIT_Attribute_Type.Add(0x06, "06: " + LangText.ListBox_LIT_Attribute_Type_06);
            LIT_Attribute_Type.Add(0x07, "07: " + LangText.ListBox_LIT_Attribute_Type_07);
            LIT_Attribute_Type_List = new ContainerForListBox<byte>(LangText.ListBox_LIT_Attribute_Type_Another_Value, LIT_Attribute_Type);

            Dictionary<byte, string> LIT_ObjectSettingsParent = new Dictionary<byte, string>();
            LIT_ObjectSettingsParent.Add(0x00, "00: " + LangText.ListBox_LIT_ObjectSettingsParent_00);
            LIT_ObjectSettingsParent.Add(0x01, "01: " + LangText.ListBox_LIT_ObjectSettingsParent_01);
            LIT_ObjectSettingsParent.Add(0x02, "02: " + LangText.ListBox_LIT_ObjectSettingsParent_02);
            LIT_ObjectSettingsParent.Add(0x03, "03: " + LangText.ListBox_LIT_ObjectSettingsParent_03);
            LIT_ObjectSettingsParent.Add(0x04, "04: " + LangText.ListBox_LIT_ObjectSettingsParent_04);
            LIT_ObjectSettingsParent_List = new ContainerForListBox<byte>(LangText.ListBox_LIT_ObjectSettingsParent_Another_Value, LIT_ObjectSettingsParent);
        }

    }
}

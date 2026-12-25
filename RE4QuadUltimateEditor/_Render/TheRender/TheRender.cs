using Archives.AProject;
using Archives.ZAttributes.SpecificProps.LIT;
using Archives.ZFiles;
using Archives.ZMethodsForGL;
using Archives.ZNodes;
using Archives.ZNodes.TreeNode;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using Re4QuadShaders;
using Re4QuadSRC;
using Re4QuadSRC.Enums;
using Re4QuadUtils;
using System;
using System.Collections.Generic;
using ViewerBase;

namespace NsTheRender
{
    /// <summary>
    /// Classe destinada a renderizar tudo no cenario (No ambiente GL);
    /// </summary>
    public static class TheRender
    {
        private static readonly Vector3 boundNoneEnemy = new Vector3(3f, 4f, 3f);
        private static readonly Vector3 boundNoneEtcModel = new Vector3(3f, 3f, 3f);
        private static readonly Vector3 boundNoneItem = new Vector3(1.5f, 1.5f, 1.5f);
        private static readonly Vector3 boundNoneExtras = new Vector3(2f, 2f, 2f);
        private static readonly Vector3 boundNoneQuadCustom = new Vector3(2f, 2f, 2f);
        private static readonly Vector3 boundNoneESE = new Vector3(2f, 2f, 2f);
        private static readonly Vector3 boundNoneEMI = new Vector3(2f, 2f, 2f);
        private static readonly Vector3 boundNoneLIT = new Vector3(2f, 2f, 2f);
        private static readonly Vector3 boundNoneEFF = new Vector3(2f, 2f, 2f);
        private static readonly Vector3 boundNoneEFFTable9 = new Vector3(0.3f, 0.3f, 0.3f);

        public static void AllRender(ref Matrix4 camMtx, ref Matrix4 ProjMatrix, Vector3 camPos, float objY, bool IsSelectMode = false)
        {
            Shader.ResetCurrentShader();
            GLMeshPart.ResetCurrentVAO();

            GL.Enable(EnableCap.DepthTest);
            GL.DepthFunc(DepthFunction.Less);

            //cullingface
            GL.Enable(EnableCap.CullFace);
            GL.CullFace(TriangleFace.Back);
            GL.FrontFace(FrontFaceDirection.Ccw);

            if (IsSelectMode)
            {
                GL.ClearColor(Color4.White);
            }
            else
            {
                GL.ClearColor(Globals.SkyColor);
            }
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            var cameraData = new CameraDataUBO
            {
                view = camMtx,
                projection = ProjMatrix
            };

            DataShader.CameraData.SetCamera(ref cameraData);

            if (IsSelectMode == false && Globals.CamGridEnable && Globals.CamGridvalue != 0) //render mode
            {
                Grid.RenderViewer(objY, Globals.CamGridvalue, Globals.GL_ColorGrid);
            }

            if (IsSelectMode == true && Globals.RenderRoom && SceneManager.GetSelectedRoom != null) // select mode
            {
                SceneManager.GetSelectedRoom.Render_Solid();
            }

            Init_CAM_Camera_OBJ_Cache_To_Render();
            Init_RenderFileLIT_Cache_To_Render();

            //select mode box
            if (IsSelectMode)
            {
                RenderEnemyESL(RenderMode.SelectMode);

                if (SceneManager.SelectedProject != null)
                {
                    RenderSpecial_SnakeInBoxAddon(RenderMode.SelectMode);
                    RenderExtras(RenderMode.SelectMode);
                    RenderFileESE(RenderMode.SelectMode);
                    RenderFileEMI(RenderMode.SelectMode);
                    RenderFileLIT(RenderMode.SelectMode);
                    RenderFileEFF(RenderMode.SelectMode);
                    RenderITA_TriggerZone(RenderMode.SelectMode);
                    RenderAEV_TriggerZone(RenderMode.SelectMode);
                    RenderFileFSE_TriggerZone(RenderMode.SelectMode);
                    RenderFileEAR_TriggerZone(RenderMode.SelectMode);
                    RenderFileSAR_TriggerZone(RenderMode.SelectMode);
                    RenderFileBLK_TriggerZone(RenderMode.SelectMode);
                    RenderFileCAM_TZ_Points(RenderMode.SelectMode);
                    RenderFileCAM_TriggerZone(RenderMode.SelectMode);
                    RenderFileCAM_CAMERA_SUB_PART(RenderMode.SelectMode);
                    RenderFileCAM_CAMERA_OBJ(RenderMode.SelectMode);
                }

                RenderFileQuadCustom_TriggerZone(RenderMode.SelectMode);
                RenderQuadCustomPoint(RenderMode.SelectMode);

                if (SceneManager.SelectedProject != null)
                {
                    RenderITA_ItemObj(RenderMode.SelectMode);
                    RenderAEV_ItemObj(RenderMode.SelectMode);
                    RenderEtcModelETS(RenderMode.SelectMode);
                    RenderSpecial_ItemAura(RenderMode.SelectMode);
                }
            }
            else // box mode
            {
                RenderEnemyESL(RenderMode.BoxMode);

                if (SceneManager.SelectedProject != null)
                {
                    RenderSpecial_SnakeInBoxAddon(RenderMode.BoxMode);
                    RenderExtras(RenderMode.BoxMode);
                    RenderFileESE(RenderMode.BoxMode);
                    RenderFileEMI(RenderMode.BoxMode);
                    RenderFileLIT(RenderMode.BoxMode);
                    RenderFileEFF(RenderMode.BoxMode);
                    RenderITA_TriggerZone(RenderMode.BoxMode);
                    RenderAEV_TriggerZone(RenderMode.BoxMode);
                    RenderFileFSE_TriggerZone(RenderMode.BoxMode);
                    RenderFileEAR_TriggerZone(RenderMode.BoxMode);
                    RenderFileSAR_TriggerZone(RenderMode.BoxMode);
                    RenderFileBLK_TriggerZone(RenderMode.BoxMode);
                    RenderFileCAM_TZ_Points(RenderMode.BoxMode);
                    RenderFileCAM_TriggerZone(RenderMode.BoxMode);
                    RenderFileCAM_CAMERA_SUB_PART(RenderMode.BoxMode);
                    RenderFileCAM_CAMERA_OBJ(RenderMode.BoxMode);
                }

                RenderFileQuadCustom_TriggerZone(RenderMode.BoxMode);
                RenderQuadCustomPoint(RenderMode.BoxMode);

                if (SceneManager.SelectedProject != null)
                {
                    RenderITA_ItemObj(RenderMode.BoxMode);
                    RenderAEV_ItemObj(RenderMode.BoxMode);
                    RenderEtcModelETS(RenderMode.BoxMode);
                    RenderSpecial_ItemTrigggerRadius_RenderModeBoxMode();
                }
            }


            if (IsSelectMode == false && Globals.RenderRoom && SceneManager.GetSelectedRoom != null)
            {
                DataShader.Shader_Room.Use();
                DataShader.Shader_Room.SetVector3(SHUN.CameraPosition, camPos);
                SceneManager.GetSelectedRoom.Render();
            }

            if (IsSelectMode == false) // render model
            {
                DataShader.Shader_ObjModel.Use();
                DataShader.Shader_ObjModel.SetVector3(SHUN.CameraPosition, camPos);

                DataShader.Shader_ObjModelPlus.Use();
                DataShader.Shader_ObjModelPlus.SetVector3(SHUN.CameraPosition, camPos);

                ObjModel3D.PreRender();
                ObjModel3D.PreRenderStep2();
                ObjModel3D.PreRenderStep3();

                RenderQuadCustomPoint(RenderMode.ModelMode);

                if (SceneManager.SelectedProject != null)
                {
                    RenderExtras(RenderMode.ModelMode);
                    RenderFileESE(RenderMode.ModelMode);
                    RenderFileEMI(RenderMode.ModelMode);
                    RenderFileLIT(RenderMode.ModelMode);
                    RenderFileEFF(RenderMode.ModelMode);
                }

                RenderEnemyESL(RenderMode.ModelMode);

                if (SceneManager.SelectedProject != null)
                {
                    RenderSpecial_SnakeInBoxAddon(RenderMode.ModelMode);
                    RenderITA_ItemObj(RenderMode.ModelMode);
                    RenderAEV_ItemObj(RenderMode.ModelMode);
                    RenderEtcModelETS(RenderMode.ModelMode);
                }

                ObjModel3D.PosRender();

                RenderSpecial_ItemAura(RenderMode.BoxMode);

                //final, transparencia da triggerzone
                RenderFileCAM_CAMERA_OBJ_TRANSPARENTSOLID();
                RenderFileCAM_PosTriggerZoneBox();
                RenderPosTriggerZoneBox();
            }

            //disable cullingface
            GL.Disable(EnableCap.DepthTest);
            GL.Disable(EnableCap.CullFace);
        }

        private static void RenderEnemyESL(RenderMode mode)
        {
            if (Globals.RenderEnemyESL)
            {
                foreach (ItemNode item in SceneManager.MyESL.NodeESL.Items)
                {
                    ushort ID = item.ObjLineRef;
                    ushort EnemiesID = SceneManager.MyESL.NodeESL.MethodsForGL().GetEnemyModelID(ID);
                    ushort EnemyRoom = SceneManager.MyESL.NodeESL.MethodsForGL().GetEnemyRoom(ID);
                    byte EnableState = SceneManager.MyESL.NodeESL.MethodsForGL().GetEnableState(ID);

                    Vector4 useColor = new Vector4(((byte)ID) / 255f, ((byte)(ID >> 8)) / 255f, (byte)GroupType.ESL / 255f, 1f);

                    if ((Globals.RenderDisabledEnemy || EnableState != 0)
                      && (Globals.RenderDontShowOnlyDefinedRoom || EnemyRoom == Globals.RenderEnemyFromDefinedRoom))
                    {
                        if (mode == RenderMode.BoxMode)
                        {
                            useColor = Globals.GL_ColorESL;
                            if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode()))
                            {
                                useColor = Globals.GL_ColorSelected;
                            }
                        }

                        RspFix rspFix = new RspFix(
                        Vector3.One, //scale
                        SceneManager.MyESL.NodeESL.MethodsForGL().GetPosition(ID),
                        SceneManager.MyESL.NodeESL.MethodsForGL().GetRotation(ID));
                        RenderEnemyMethod(mode, EnemiesID, ref useColor, ref rspFix);
                    }

                }
            }
        }

        private static void RenderEnemyMethod(RenderMode mode, ushort EnemiesID, ref Vector4 useColor, ref RspFix rspFix)
        {
            if (!DataBase.EnemiesIDs.List.ContainsKey(EnemiesID))
            {
                EnemiesID = (ushort)((EnemiesID & 0xFF00) + 0x00FF);
            }

            if (DataBase.EnemiesIDs.List.ContainsKey(EnemiesID) && DataBase.EnemiesModels.ContainsKey(DataBase.EnemiesIDs.List[EnemiesID].ObjectModel))
            {
                if (mode == RenderMode.ModelMode)
                {
                    DataBase.EnemiesModels.RenderModel(DataBase.EnemiesIDs.List[EnemiesID].ObjectModel, rspFix);
                }
                else if (mode == RenderMode.BoxMode)
                {
                    RenderAppModel.BoundingBoxViewer(DataBase.EnemiesModels.GetBoundingBoxLimit(DataBase.EnemiesIDs.List[EnemiesID].ObjectModel), rspFix, useColor);
                }
                else if (mode == RenderMode.SelectMode)
                {
                    RenderAppModel.BoundingBoxToSelect(DataBase.EnemiesModels.GetBoundingBoxLimit(DataBase.EnemiesIDs.List[EnemiesID].ObjectModel), rspFix, useColor);
                }
            }
            else
            {
                if (mode == RenderMode.BoxMode)
                {
                    RenderAppModel.NoneBoundingBoxViewer(boundNoneEnemy, -boundNoneEnemy, rspFix, useColor);
                }
                else if (mode == RenderMode.SelectMode)
                {
                    RenderAppModel.NoneBoundingBoxToSelect(boundNoneEnemy, -boundNoneEnemy, rspFix, useColor);
                }

            }
        }

        private static void RenderEtcModelETS(RenderMode mode)
        {
            if (Globals.RenderEtcmodelETS)
            {
                foreach (ItemNode item in SceneManager.SelectedProject.MyETS.NodeETS.Items)
                {
                    ushort ID = item.ObjLineRef;
                    ushort EtcModelID = SceneManager.SelectedProject.MyETS.NodeETS.MethodsForGL().GetEtcModelID(ID);

                    Vector4 useColor = new Vector4(((byte)ID) / 255f, ((byte)(ID >> 8)) / 255f, (byte)GroupType.ETS / 255f, 1f);

                    if (mode == RenderMode.BoxMode)
                    {
                        useColor = Globals.GL_ColorETS;
                        if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode()))
                        {
                            useColor = Globals.GL_ColorSelected;
                        }
                    }

                    RspFix rspFix = new RspFix(
                        SceneManager.SelectedProject.MyETS.NodeETS.MethodsForGL().GetScale(ID),
                        SceneManager.SelectedProject.MyETS.NodeETS.MethodsForGL().GetPosition(ID),
                        SceneManager.SelectedProject.MyETS.NodeETS.MethodsForGL().GetAngle(ID));

                    if (DataBase.EtcModelIDs.List.ContainsKey(EtcModelID) && DataBase.EtcModels.ContainsKey(DataBase.EtcModelIDs.List[EtcModelID].ObjectModel))
                    {
                        if (mode == RenderMode.ModelMode)
                        {
                            DataBase.EtcModels.RenderModel(DataBase.EtcModelIDs.List[EtcModelID].ObjectModel, rspFix);
                        }
                        else if (mode == RenderMode.BoxMode)
                        {
                            RenderAppModel.BoundingBoxViewer(DataBase.EtcModels.GetBoundingBoxLimit(DataBase.EtcModelIDs.List[EtcModelID].ObjectModel), rspFix, useColor);
                        }
                        else if (mode == RenderMode.SelectMode)
                        {
                            RenderAppModel.BoundingBoxToSelect(DataBase.EtcModels.GetBoundingBoxLimit(DataBase.EtcModelIDs.List[EtcModelID].ObjectModel), rspFix, useColor);
                        }

                    }
                    else
                    {
                        if (mode == RenderMode.BoxMode)
                        {
                            RenderAppModel.NoneBoundingBoxViewer(boundNoneEtcModel, -boundNoneEtcModel, rspFix, useColor);
                        }
                        else if (mode == RenderMode.SelectMode)
                        {
                            RenderAppModel.NoneBoundingBoxToSelect(boundNoneEtcModel, -boundNoneEtcModel, rspFix, useColor);
                        }

                    }

                }
            }
        }

        private static void RenderFileESE(RenderMode mode)
        {
            if (Globals.RenderFileESE)
            {
                foreach (ItemNode item in SceneManager.SelectedProject.MyESE.NodeESE.Items)
                {
                    ushort ID = item.ObjLineRef;

                    Vector4 useColor = new Vector4(((byte)ID) / 255f, ((byte)(ID >> 8)) / 255f, (byte)GroupType.ESE / 255f, 1f);

                    if (mode == RenderMode.BoxMode)
                    {
                        useColor = Globals.GL_ColorESE;
                        if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode()))
                        {
                            useColor = Globals.GL_ColorSelected;
                        }
                    }

                    RspFix rspFix = new RspFix(
                        Vector3.One,
                        SceneManager.SelectedProject.MyESE.NodeESE.MethodsForGL().GetPosition(ID),
                        Matrix4.Identity);

                    if (DataBase.InternalModels.ContainsKey(Consts.ModelKey_ESE_Point))
                    {
                        if (mode == RenderMode.ModelMode)
                        {
                            DataBase.InternalModels.RenderModel(Consts.ModelKey_ESE_Point, rspFix);
                        }
                        else if (mode == RenderMode.BoxMode)
                        {
                            RenderAppModel.BoundingBoxViewer(DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKey_ESE_Point), rspFix, useColor);
                        }
                        else if (mode == RenderMode.SelectMode)
                        {
                            RenderAppModel.BoundingBoxToSelect(DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKey_ESE_Point), rspFix, useColor);
                        }

                    }
                    else
                    {
                        if (mode == RenderMode.BoxMode)
                        {
                            RenderAppModel.NoneBoundingBoxViewer(boundNoneESE, -boundNoneESE, rspFix, useColor);
                        }
                        else if (mode == RenderMode.SelectMode)
                        {
                            RenderAppModel.NoneBoundingBoxToSelect(boundNoneESE, -boundNoneESE, rspFix, useColor);
                        }

                    }

                }
            }
        }

        private static void RenderFileEMI(RenderMode mode)
        {
            if (Globals.RenderFileEMI)
            {
                foreach (ItemNode item in SceneManager.SelectedProject.MyEMI.NodeEMI.Items)
                {
                    ushort ID = item.ObjLineRef;

                    Vector4 useColor = new Vector4(((byte)ID) / 255f, ((byte)(ID >> 8)) / 255f, (byte)GroupType.EMI / 255f, 1f);

                    if (mode == RenderMode.BoxMode)
                    {
                        useColor = Globals.GL_ColorEMI;
                        if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode()))
                        {
                            useColor = Globals.GL_ColorSelected;
                        }
                    }

                    RspFix rspFix = new RspFix(
                        Vector3.One,
                        SceneManager.SelectedProject.MyEMI.NodeEMI.MethodsForGL().GetPosition(ID),
                        SceneManager.SelectedProject.MyEMI.NodeEMI.MethodsForGL().GetAngle(ID));

                    if (DataBase.InternalModels.ContainsKey(Consts.ModelKey_EMI_Point))
                    {
                        if (mode == RenderMode.ModelMode)
                        {
                            DataBase.InternalModels.RenderModel(Consts.ModelKey_EMI_Point, rspFix);
                        }
                        else if (mode == RenderMode.BoxMode)
                        {
                            RenderAppModel.BoundingBoxViewer(DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKey_EMI_Point), rspFix, useColor);
                        }
                        else if (mode == RenderMode.SelectMode)
                        {
                            RenderAppModel.BoundingBoxToSelect(DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKey_EMI_Point), rspFix, useColor);
                        }

                    }
                    else
                    {
                        if (mode == RenderMode.BoxMode)
                        {
                            RenderAppModel.NoneBoundingBoxViewer(boundNoneEMI, -boundNoneEMI, rspFix, useColor);
                        }
                        else if (mode == RenderMode.SelectMode)
                        {
                            RenderAppModel.NoneBoundingBoxToSelect(boundNoneEMI, -boundNoneEMI, rspFix, useColor);
                        }

                    }

                }
            }
        }

        private static void RenderFileLIT(RenderMode mode)
        {
            if (Globals.RenderFileLIT)
            {
                //RenderLitPointBorder And RenderLitPointColor
                if (Globals.LIT_EnableLightColor && mode == RenderMode.ModelMode)
                {
                    foreach (var item in RenderFileLIT_Cache_List)
                    {
                        if (item.RenderThisEntry)
                        {
                            RenderAppModel.RenderLitPointBorder(item.ObjPos, Globals.GL_ColorLIT);
                        }
                    }

                    foreach (var item in RenderFileLIT_Cache_List)
                    {
                        if (item.RenderThisEntry)
                        {
                            RenderAppModel.RenderLitPointColor(item.ObjPos, item.GetLightColor);
                        }
                    }
                }

                // renderiza o objeto do LIT (posição)
                foreach (var item in RenderFileLIT_Cache_List)
                {
                    if (item.RenderThisEntry) 
                    {
                        Vector4 useColor = item.SelectModeColor;

                        if (mode == RenderMode.BoxMode)
                        {
                            useColor = Globals.GL_ColorLIT;
                            if (Globals.LIT_EnableLightColor)
                            {
                                useColor = item.GetLightColor;
                            }
                            if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.NodeHashCode))
                            {
                                useColor = Globals.GL_ColorSelected;
                            }
                        }

                        RspFix rspFix = new RspFix(Vector3.One, item.ObjPos, item.Rot);

                        if (DataBase.InternalModels.ContainsKey(Consts.ModelKey_LIT_Point))
                        {
                            if (mode == RenderMode.ModelMode && Globals.LIT_EnableLightColor == false)
                            {
                                DataBase.InternalModels.RenderModel(Consts.ModelKey_LIT_Point, rspFix);
                            }
                            else if (mode == RenderMode.BoxMode)
                            {
                                RenderAppModel.BoundingBoxViewer(DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKey_LIT_Point), rspFix, useColor);
                            }
                            else if (mode == RenderMode.SelectMode)
                            {
                                RenderAppModel.BoundingBoxToSelect(DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKey_LIT_Point), rspFix, useColor);
                            }

                        }
                        else
                        {
                            if (mode == RenderMode.BoxMode)
                            {
                                RenderAppModel.NoneBoundingBoxViewer(boundNoneLIT, -boundNoneLIT, rspFix, useColor);
                            }
                            else if (mode == RenderMode.SelectMode)
                            {
                                RenderAppModel.NoneBoundingBoxToSelect(boundNoneLIT, -boundNoneLIT, rspFix, useColor);
                            }

                        }
                    }
                }

                // conteudo adicional
                if (mode == RenderMode.BoxMode)
                {
                    //RenderRangeRadius
                    foreach (var item in RenderFileLIT_Cache_List) 
                    {
                        if (item.RenderThisEntry)
                        {
                            ushort ID = item.InternalID;

                            Vector4 useColor = Globals.GL_ColorLIT;
                            if (Globals.LIT_EnableLightColor)
                            {
                                useColor = item.GetLightColor;
                            }
                            if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.NodeHashCode))
                            {
                                useColor = Globals.GL_ColorSelectedAlt;
                            }

                            float RangeRadius = SceneManager.SelectedProject.MyLIT.NodeLIT_Entrys.MethodsForGL().GetRangeRadius(ID);
                            if (RangeRadius != 0)
                            {
                                RenderAppModel.CircleRadiusViewer(new Vector4(SceneManager.SelectedProject.MyLIT.NodeLIT_Entrys.MethodsForGL().GetPosition(ID), RangeRadius), useColor);
                            }
                        }

                    }

                    //RenderThinBoxLine
                    foreach (var item in RenderFileLIT_Cache_List)
                    {
                        if (item.RenderThisEntry)
                        {
                            ushort ID = item.InternalID;

                            Vector4 altPartColor = Globals.GL_ColorLIT_AltObj;
                            if (Globals.LIT_EnableLightColor)
                            {
                                altPartColor = item.GetLightColor;
                            }
                            if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.NodeHashCode))
                            {
                                altPartColor = Globals.GL_ColorSelectedAlt2;
                            }


                            if (item.LightType == (byte)LIT_Subtype_Parameter.Parameter_Parallel) // 0x05
                            {
                                var (P1, T2, Render) = Extra_LIT_Funcs.GenerateThinBoxLine_LIT(item.ObjPos, item.DirectionAngle);

                                if (Render)
                                {
                                    RenderAppModel.RenderThinBoxLine(P1, T2, altPartColor);
                                }
                            }

                            else if (item.LightType == (byte)LIT_Subtype_Parameter.Parameter_SpotLight // 0x03
                                  || item.LightType == (byte)LIT_Subtype_Parameter.Parameter_SpotQuad) // 0x06
                            {
                                var range = SceneManager.SelectedProject.MyLIT.NodeLIT_Entrys.MethodsForGL().GetLightParameterRange(ID);
                                var endPos = Extra_LIT_Funcs.GetTargetPosition(item.ObjPos, item.AltRot, range);

                                var (P1, T2, Render) = Extra_LIT_Funcs.GenerateThinBoxLine_LIT(item.ObjPos, endPos);

                                if (Render)
                                {
                                    RenderAppModel.RenderThinBoxLine(P1, T2, altPartColor);
                                }
                            }

                        }
                    }

                    //CircleRadiusWithRotViewer LIT_Subtype_Parameter.Parameter_Spot
                    foreach (var item in RenderFileLIT_Cache_List)
                    {
                        if (item.RenderThisEntry)
                        {
                            if (item.LightType == (byte)LIT_Subtype_Parameter.Parameter_SpotLight // 0x03
                             || item.LightType == (byte)LIT_Subtype_Parameter.Parameter_SpotQuad) // 0x06
                            {
                                ushort ID = item.InternalID;

                                Vector4 altPartColor = Globals.GL_ColorLIT_AltObj;
                                if (Globals.LIT_EnableLightColor)
                                {
                                    altPartColor = item.GetLightColor;
                                }
                                if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.NodeHashCode))
                                {
                                    altPartColor = Globals.GL_ColorSelectedAlt2;
                                }

                                var range = SceneManager.SelectedProject.MyLIT.NodeLIT_Entrys.MethodsForGL().GetLightParameterRange(ID);
                                var endPos = Extra_LIT_Funcs.GetTargetPosition(item.ObjPos, item.AltRot, range);

                                RenderAppModel.CircleRadiusWithRotViewer(new Vector4(endPos, range), item.Rot, altPartColor);
                            }

                        }
                    }

                }

            }
        }

        private static void Init_RenderFileLIT_Cache_To_Render() 
        {
            if (SceneManager.SelectedProject != null && Globals.RenderFileLIT)
            {
                // arruma tamanho da listagem.
                if (RenderFileLIT_Cache_List.Count != SceneManager.SelectedProject.MyLIT.NodeLIT_Entrys.Items.Count)
                {
                    if (RenderFileLIT_Cache_List.Count < SceneManager.SelectedProject.MyLIT.NodeLIT_Entrys.Items.Count)
                    {
                        int dif = SceneManager.SelectedProject.MyLIT.NodeLIT_Entrys.Items.Count - RenderFileLIT_Cache_List.Count;

                        for (int i = 0; i < dif; i++)
                        {
                            RenderFileLIT_Cache cache = new RenderFileLIT_Cache();
                            RenderFileLIT_Cache_List.Add(cache);
                        }
                    }
                    else if (RenderFileLIT_Cache_List.Count > SceneManager.SelectedProject.MyLIT.NodeLIT_Entrys.Items.Count)
                    {
                        int dif = RenderFileLIT_Cache_List.Count - SceneManager.SelectedProject.MyLIT.NodeLIT_Entrys.Items.Count;
                        RenderFileLIT_Cache_List.RemoveRange(0, dif);
                    }
                }

                // atualiza a lista
                for (int i = 0; i < SceneManager.SelectedProject.MyLIT.NodeLIT_Entrys.Items.Count; i++)
                {
                    var InternalID = SceneManager.SelectedProject.MyLIT.NodeLIT_Entrys.Items[i].ObjLineRef;
                    var NodeHashCode = SceneManager.SelectedProject.MyLIT.NodeLIT_Entrys.Items[i].GetHashCode();
                    int GroupOrderID = SceneManager.SelectedProject.MyLIT.NodeLIT_Entrys.MethodsForGL().GetGroupOrderID(InternalID);

                    bool RenderThisEntry = Globals.LIT_ShowOnlySelectedGroup == false || (Globals.LIT_ShowOnlySelectedGroup && Globals.LIT_SelectedGroup == GroupOrderID);

                    byte LightType = 0;
                    Vector4 SelectModeColor = Vector4.Zero;
                    Vector4 GetLightColor = Vector4.One;
                    Matrix4 AltRot = Matrix4.Identity;
                    Vector3 DirectionAngle = Vector3.Zero;
                    Vector3 ObjPos = Vector3.Zero;
                    Matrix4 Rot = Matrix4.Identity;

                    if (RenderThisEntry)
                    {
                        LightType = SceneManager.SelectedProject.MyLIT.NodeLIT_Entrys.MethodsForGL().GetLightType(InternalID);
                        SelectModeColor = new Vector4(((byte)InternalID) / 255f, ((byte)(InternalID >> 8)) / 255f, (byte)GroupType.LIT_ENTRYS / 255f, 1f);
                        GetLightColor = SceneManager.SelectedProject.MyLIT.NodeLIT_Entrys.MethodsForGL().GetLightColor(InternalID);

                        ObjPos = SceneManager.SelectedProject.MyLIT.NodeLIT_Entrys.MethodsForGL().GetPosition(InternalID);

                        if (LightType == (byte)LIT_Subtype_Parameter.Parameter_SpotLight
                        || LightType == (byte)LIT_Subtype_Parameter.Parameter_SpotQuad)
                        {
                            DirectionAngle = SceneManager.SelectedProject.MyLIT.NodeLIT_Entrys.MethodsForGL().GetLightParameterDirectionOrAngle(InternalID);
                            AltRot = OtkMatrix4.CreateRotationX(DirectionAngle.X) * OtkMatrix4.CreateRotationY(DirectionAngle.Y) * OtkMatrix4.CreateRotationZ(DirectionAngle.Z);
                        }
                        else if (LightType == (byte)LIT_Subtype_Parameter.Parameter_Parallel)
                        {
                            DirectionAngle = SceneManager.SelectedProject.MyLIT.NodeLIT_Entrys.MethodsForGL().GetLightParameterDirectionOrAngle(InternalID) / 100f;
                            AltRot = Extra_LIT_Funcs.GetRotationMatrixBetweenPoints(ObjPos, DirectionAngle);
                        }

                        if (LightType == (byte)LIT_Subtype_Parameter.Parameter_SpotLight
                         || LightType == (byte)LIT_Subtype_Parameter.Parameter_SpotQuad
                         || LightType == (byte)LIT_Subtype_Parameter.Parameter_Parallel)
                        {
                            Rot = Extra_LIT_Funcs.CreateLookAtRotationMatrix_LIT(ObjPos, Extra_LIT_Funcs.GetTargetPosition(ObjPos, AltRot, 1000));
                        }
                    }


                    RenderFileLIT_Cache_List[i] = new RenderFileLIT_Cache(
                        InternalID,
                        NodeHashCode,
                        GroupOrderID,
                        RenderThisEntry,
                        LightType,
                        SelectModeColor,
                        GetLightColor,
                        AltRot,
                        DirectionAngle,
                        ObjPos,
                        Rot);
                }

            }
        }

        private static readonly List<RenderFileLIT_Cache> RenderFileLIT_Cache_List = [];

        private readonly struct RenderFileLIT_Cache(ushort internalID, int nodeHashCode, int groupOrderID, bool renderThisEntry, byte lightType, OtkVector4 selectModeColor, OtkVector4 getLightColor, OtkMatrix4 altRot, OtkVector3 directionAngle, OtkVector3 objPos, OtkMatrix4 rot)
        {
            public readonly ushort InternalID = internalID;
            public readonly int NodeHashCode = nodeHashCode;
            public readonly int GroupOrderID = groupOrderID;
            public readonly bool RenderThisEntry = renderThisEntry;
            public readonly byte LightType = lightType;
            public readonly Vector4 SelectModeColor = selectModeColor;
            public readonly Vector4 GetLightColor = getLightColor;
            public readonly Matrix4 AltRot = altRot;
            public readonly Vector3 DirectionAngle = directionAngle;
            public readonly Vector3 ObjPos = objPos;
            public readonly Matrix4 Rot = rot;
        }


        #region extra LIT Funcs
        private static class Extra_LIT_Funcs
        {
            internal static OtkVector3 GetTargetPosition(OtkVector3 pos, OtkMatrix4 rotationMatrix, float distance)
            {
                // 1. Extrai o vetor 'forward' rotacionado a partir da matriz.
                // Usamos Vector3.TransformNormal para garantir que a translação da matriz (se houver) 
                // não afete o vetor de direção.
                // (Assumimos o eixo Z local como a frente. Se for -Z, use -Vector3.UnitZ)
                OtkVector3 forward = OtkVector3.TransformNormal(OtkVector3.UnitZ, rotationMatrix);

                if (forward.LengthSquared < 1e-8f)
                {
                    return pos + Vector3.UnitZ * distance;
                }

                forward = OtkVector3.Normalize(forward);

                // 2. Calcula e retorna a posição final no espaço 3D
                return pos + forward * distance;
            }

            internal static OtkMatrix4 CreateLookAtRotationMatrix_LIT(OtkVector3 point1, OtkVector3 point2)
            {
                // 1. Calcula a direção de ponto1 para ponto2
                OtkVector3 dir = point2 - point1;
                if (dir.LengthSquared < 0.0001f)
                {
                    return OtkMatrix4.Identity; // Evita erros se os pontos forem exatamente iguais
                }

                // 2. Define o vetor 'Forward' (frente) normalizado
                // No OpenGL/OpenTK, o padrão costuma ser olhar para -Z ou +Z. 
                // Vamos usar +Z como frente. Se o seu modelo olhar para -Z, inverta para -Vector3.Normalize(dir).
                OtkVector3 forward = OtkVector3.Normalize(dir);

                // 3. Define um vetor 'WorldUp' de referência (geralmente o eixo Y para cima)
                OtkVector3 worldUp = OtkVector3.UnitY;

                // Proteção caso o vetor de direção esteja perfeitamente alinhado com o eixo Y global (Gimbal Lock)
                if (MathF.Abs(OtkVector3.Dot(forward, worldUp)) > 0.999f)
                {
                    worldUp = OtkVector3.UnitZ; // Usa o eixo Z como alternativa de segurança
                }

                // 4. Calcula os eixos 'Right' (direita) e 'Up' (cima) locais do objeto
                OtkVector3 right = OtkVector3.Normalize(OtkVector3.Cross(worldUp, forward));
                OtkVector3 up = Vector3.Normalize(OtkVector3.Cross(forward, right));

                // 5. Monta a Matrix4 de rotação pura usando os eixos ortogonais
                OtkMatrix4 rotationMatrix = new OtkMatrix4(
                    new OtkVector4(right, 0.0f),
                    new OtkVector4(forward, 0.0f),
                    new OtkVector4(up, 0.0f),
                    new OtkVector4(0.0f, 0.0f, 0.0f, 1.0f)
                );

                return rotationMatrix;
            }

            internal static (OtkMatrix4 P1, OtkMatrix4 T2, bool Render) GenerateThinBoxLine_LIT(OtkVector3 pos, OtkVector3 target)
            {
                const float thickness = 0.03f;

                OtkVector3 dir = target - pos;
                if (dir.LengthSquared < 0.0001f) { return (OtkMatrix4.Zero, OtkMatrix4.Zero, false); } // Evita erro se pos e target forem iguais

                // 1. Direção da linha e comprimento
                OtkVector3 forward = OtkVector3.Normalize(dir);

                // 2. Encontrar eixos perpendiculares (Right e Up) para a espessura
                OtkVector3 worldUp = new OtkVector3(0.0f, 1.0f, 0.0f);
                if (MathF.Abs(OtkVector3.Dot(forward, worldUp)) > 0.99f)
                {
                    worldUp = new OtkVector3(0.0f, 0.0f, 1.0f); // Proteção contra Gimbal Lock vertical
                }

                OtkVector3 right = OtkVector3.Normalize(OtkVector3.Cross(forward, worldUp)) * thickness;
                OtkVector3 up = OtkVector3.Normalize(OtkVector3.Cross(right, forward)) * thickness;

                // 3. Os 4 vértices na base (ao redor de 'pos')
                OtkVector3 v0 = pos - right - up; // Inferior Esquerda
                OtkVector3 v1 = pos + right - up; // Inferior Direita
                OtkVector3 v2 = pos + right + up; // Superior Direita
                OtkVector3 v3 = pos - right + up; // Superior Esquerda

                // 4. Os 4 vértices no topo (ao redor de 'target')
                OtkVector3 v4 = target - right - up; // Inferior Esquerda (Alvo)
                OtkVector3 v5 = target + right - up; // Inferior Direita (Alvo)
                OtkVector3 v6 = target + right + up; // Superior Direita (Alvo)
                OtkVector3 v7 = target - right + up; // Superior Esquerda (Alvo)

                // Retorna a lista com os 8 vértices
                return (new OtkMatrix4(
                    new OtkVector4(v0, 0),
                    new OtkVector4(v1, 0),
                    new OtkVector4(v2, 0),
                    new OtkVector4(v3, 0)
                    ), new OtkMatrix4(
                    new OtkVector4(v4, 0),
                    new OtkVector4(v5, 0),
                    new OtkVector4(v6, 0),
                    new OtkVector4(v7, 0)
                    ), true
                    );
            }

            internal static OtkMatrix4 GetRotationMatrixBetweenPoints(OtkVector3 point1, OtkVector3 point2)
            {
                // 1. Calcula a direção do ponto1 para o ponto2
                OtkVector3 dir = point2 - point1;
                if (dir.LengthSquared < 0.0001f)
                {
                    return OtkMatrix4.Identity; // Retorna identidade se os pontos forem iguais
                }

                OtkVector3 forward = OtkVector3.Normalize(dir);
                OtkVector3 defaultForward = OtkVector3.UnitZ; // Z como a frente padrão do objeto

                // 2. Calcula o eixo e o ângulo de rotação entre a frente padrão e a direção desejada
                OtkVector3 axis = OtkVector3.Cross(defaultForward, forward);
                float dot = OtkVector3.Dot(defaultForward, forward);

                OtkQuaternion rotation;

                // Tratamento de casos limites (paralelos ou opostos)
                if (axis.LengthSquared < 0.0001f)
                {
                    if (dot < 0.0f)
                    {
                        // Se estiverem em direções opostas (180 graus), rotaciona em torno do eixo Y
                        rotation = OtkQuaternion.FromAxisAngle(OtkVector3.UnitY, MathF.PI);
                    }
                    else
                    {
                        // Se estiverem na mesma direção, nenhuma rotação necessária
                        rotation = OtkQuaternion.Identity;
                    }
                }
                else
                {
                    axis = OtkVector3.Normalize(axis);
                    float angle = MathF.Acos(Math.Clamp(dot, -1.0f, 1.0f));
                    rotation = OtkQuaternion.FromAxisAngle(axis, angle);
                }

                // 3. Converte o Quaternion para uma Matrix4 de rotação pura
                return OtkMatrix4.CreateFromQuaternion(rotation);
            }
        }

        #endregion

        private readonly struct GroupIDEffectEntryTableID(ushort groupID, EffectEntryTableID tableID) : IEquatable<GroupIDEffectEntryTableID>
        {
            public readonly ushort GroupID = groupID;
            public readonly EffectEntryTableID TableID = tableID;

            public override readonly bool Equals(object obj)
            {
                return obj is GroupIDEffectEntryTableID key && key.GroupID == GroupID && key.TableID == TableID;
            }

            public readonly bool Equals(GroupIDEffectEntryTableID other)
            {
                return other.GroupID == GroupID && other.TableID == TableID;
            }

            public override readonly int GetHashCode()
            {
                return ((byte)TableID * 0x10000) + GroupID;
            }

            public static bool operator ==(GroupIDEffectEntryTableID left, GroupIDEffectEntryTableID right)
            {
                return left.Equals(right);
            }

            public static bool operator !=(GroupIDEffectEntryTableID left, GroupIDEffectEntryTableID right)
            {
                return !(left == right);
            }
        }

        private static readonly Dictionary<GroupIDEffectEntryTableID, ushort> Association = [];

        private static void RenderFileEFF(RenderMode mode)
        {
            if (Globals.RenderFileEFFBLOB)
            {
                //(GroupID, TableID), GroupInternalID
                Association.Clear();

                if (Globals.EFF_RenderTable7)
                {
                    foreach (var item in SceneManager.SelectedProject.MyEFF.NodeEFF_Table7_Effect_0.Items)
                    {
                        ushort ID = item.ObjLineRef;

                        ushort EntryOrderID = SceneManager.SelectedProject.MyEFF.NodeEFF_Table7_Effect_0.MethodsForGL().GetEntryOrderID(ID);
                        Association.Add( new GroupIDEffectEntryTableID(EntryOrderID, EffectEntryTableID.Table7), ID);

                        if (Globals.EFF_ShowOnlySelectedGroup == false || (Globals.EFF_ShowOnlySelectedGroup && Globals.EFF_SelectedGroup == EntryOrderID))
                        {
                            Vector4 useColor = new Vector4(((byte)ID) / 255f, ((byte)(ID >> 8)) / 255f, (byte)GroupType.EFF_Table7_Effect_0 / 255f, 1f);

                            if (mode == RenderMode.BoxMode)
                            {
                                useColor = Globals.GL_ColorEFF_Table7;
                                if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode()))
                                {
                                    useColor = Globals.GL_ColorSelected;
                                }
                            }

                            RspFix rspFix = new RspFix(
                                  Vector3.One,
                                  SceneManager.SelectedProject.MyEFF.NodeEFF_Table7_Effect_0.MethodsForGL().GetPosition(ID),
                                  SceneManager.SelectedProject.MyEFF.NodeEFF_Table7_Effect_0.MethodsForGL().GetAngle(ID));

                            if (DataBase.InternalModels.ContainsKey(Consts.ModelKey_EFF_GroupPoint))
                            {
                                if (mode == RenderMode.ModelMode)
                                {
                                    DataBase.InternalModels.RenderModel(Consts.ModelKey_EFF_GroupPoint, rspFix);
                                }
                                else if (mode == RenderMode.BoxMode)
                                {
                                    RenderAppModel.BoundingBoxViewer(DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKey_EFF_GroupPoint), rspFix, useColor);
                                }
                                else if (mode == RenderMode.SelectMode)
                                {
                                    RenderAppModel.BoundingBoxToSelect(DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKey_EFF_GroupPoint), rspFix, useColor);
                                }

                            }
                            else
                            {
                                if (mode == RenderMode.BoxMode)
                                {
                                    RenderAppModel.NoneBoundingBoxViewer(boundNoneEFF, -boundNoneEFF, rspFix, useColor);
                                }
                                else if (mode == RenderMode.SelectMode)
                                {
                                    RenderAppModel.NoneBoundingBoxToSelect(boundNoneEFF, -boundNoneEFF, rspFix, useColor);
                                }

                            }
                        }

                    }
                }

                if (Globals.EFF_RenderTable8)
                {
                    foreach (var item in SceneManager.SelectedProject.MyEFF.NodeEFF_Table8_Effect_1.Items)
                    {
                        ushort ID = item.ObjLineRef;

                        ushort EntryOrderID = SceneManager.SelectedProject.MyEFF.NodeEFF_Table8_Effect_1.MethodsForGL().GetEntryOrderID(ID);
                        Association.Add(new GroupIDEffectEntryTableID(EntryOrderID, EffectEntryTableID.Table8), ID);

                        if (Globals.EFF_ShowOnlySelectedGroup == false || (Globals.EFF_ShowOnlySelectedGroup && Globals.EFF_SelectedGroup == EntryOrderID))
                        {
                            Vector4 useColor = new Vector4(((byte)ID) / 255f, ((byte)(ID >> 8)) / 255f, (byte)GroupType.EFF_Table8_Effect_1 / 255f, 1f);

                            if (mode == RenderMode.BoxMode)
                            {
                                useColor = Globals.GL_ColorEFF_Table8;
                                if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode()))
                                {
                                    useColor = Globals.GL_ColorSelected;
                                }
                            }

                            RspFix rspFix = new RspFix(
                                  Vector3.One,
                                  SceneManager.SelectedProject.MyEFF.NodeEFF_Table8_Effect_1.MethodsForGL().GetPosition(ID),
                                  SceneManager.SelectedProject.MyEFF.NodeEFF_Table8_Effect_1.MethodsForGL().GetAngle(ID));

                            if (DataBase.InternalModels.ContainsKey(Consts.ModelKey_EFF_GroupPoint))
                            {
                                if (mode == RenderMode.ModelMode)
                                {
                                    DataBase.InternalModels.RenderModel(Consts.ModelKey_EFF_GroupPoint, rspFix);
                                }
                                else if (mode == RenderMode.BoxMode)
                                {
                                    RenderAppModel.BoundingBoxViewer(DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKey_EFF_GroupPoint), rspFix, useColor);
                                }
                                else if (mode == RenderMode.SelectMode)
                                {
                                    RenderAppModel.BoundingBoxToSelect(DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKey_EFF_GroupPoint), rspFix, useColor);
                                }

                            }
                            else
                            {
                                if (mode == RenderMode.BoxMode)
                                {
                                    RenderAppModel.NoneBoundingBoxViewer(boundNoneEFF, -boundNoneEFF, rspFix, useColor);
                                }
                                else if (mode == RenderMode.SelectMode)
                                {
                                    RenderAppModel.NoneBoundingBoxToSelect(boundNoneEFF, -boundNoneEFF, rspFix, useColor);
                                }

                            }
                        }

                    }
                }

                if (Globals.EFF_RenderTable9)
                {
                    foreach (var item in SceneManager.SelectedProject.MyEFF.NodeEFF_Table9.Items)
                    {
                        ushort ID = item.ObjLineRef;
                        ushort GroupOrderID = SceneManager.SelectedProject.MyEFF.NodeEFF_Table9.MethodsForGL().GetGroupOrderID(ID);

                        if (Globals.EFF_ShowOnlySelectedGroup == false || (Globals.EFF_ShowOnlySelectedGroup && Globals.EFF_SelectedGroup == GroupOrderID))
                        {
                            Vector4 useColor = new Vector4(((byte)ID) / 255f, ((byte)(ID >> 8)) / 255f, (byte)GroupType.EFF_Table9 / 255f, 1f);

                            if (mode == RenderMode.BoxMode)
                            {
                                useColor = Globals.GL_ColorEFF_Table9;
                                if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode()))
                                {
                                    useColor = Globals.GL_ColorSelected;
                                }
                            }

                            RspFix rspFix = new RspFix(
                                  Vector3.One,
                                  SceneManager.SelectedProject.MyEFF.NodeEFF_Table9.MethodsForGL().GetPosition(ID),
                                  Matrix4.Identity);

                            if (DataBase.InternalModels.ContainsKey(Consts.ModelKey_EFF_Table9) && mode == RenderMode.ModelMode)
                            {
                                DataBase.InternalModels.RenderModel(Consts.ModelKey_EFF_Table9, rspFix);
                            }
                            else
                            {
                                if (mode == RenderMode.BoxMode)
                                {
                                    RenderAppModel.NoneBoundingBoxViewer(boundNoneEFFTable9, -boundNoneEFFTable9, rspFix, useColor);
                                }
                                else if (mode == RenderMode.SelectMode)
                                {
                                    RenderAppModel.NoneBoundingBoxToSelect(boundNoneEFFTable9, -boundNoneEFFTable9, rspFix, useColor);
                                }

                            }
                        }
                    }
                }

                if (Globals.EFF_RenderTable7 || Globals.EFF_RenderTable8) // NodeEFF_EffectEntry so tem entry dessas duas tabelas
                {
                    foreach (ItemNode item in SceneManager.SelectedProject.MyEFF.NodeEFF_EffectEntry.Items)
                    {
                        ushort ID = item.ObjLineRef;
                        ushort GroupOrderID = SceneManager.SelectedProject.MyEFF.NodeEFF_EffectEntry.MethodsForGL().GetGroupOrderID(ID);
                        var TableID = SceneManager.SelectedProject.MyEFF.NodeEFF_EffectEntry.MethodsForGL().GetTableID(ID);

                        bool RenderIsTable7 = Globals.EFF_RenderTable7 && TableID == EffectEntryTableID.Table7;
                        bool RenderIsTable8 = Globals.EFF_RenderTable8 && TableID == EffectEntryTableID.Table8;
                        bool RenderIsOnlySelected = Globals.EFF_ShowOnlySelectedGroup == false || (Globals.EFF_ShowOnlySelectedGroup && Globals.EFF_SelectedGroup == GroupOrderID);

                        if ((RenderIsTable7 || RenderIsTable8) && RenderIsOnlySelected)
                        {
                            Vector4 useColor = new Vector4(((byte)ID) / 255f, ((byte)(ID >> 8)) / 255f, (byte)GroupType.EFF_EffectEntry / 255f, 1f);

                            if (mode == RenderMode.BoxMode)
                            {
                                if (TableID == EffectEntryTableID.Table7)
                                {
                                    useColor = Globals.GL_ColorEFF_Table7;
                                }
                                else if (TableID == EffectEntryTableID.Table8)
                                {
                                    useColor = Globals.GL_ColorEFF_Table8;
                                }
                                else
                                {
                                    useColor = Globals.GL_ColorEFF_EffectEntry;
                                }

                                if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode()))
                                {
                                    useColor = Globals.GL_ColorSelected;
                                }
                            }

                            RspFix rspFix2 = new RspFix(Vector3.One, Vector3.Zero, Matrix4.Identity);
                            var key = new GroupIDEffectEntryTableID(GroupOrderID, TableID);
                            if (Association.TryGetValue(key, out ushort GroupInternalID) && Globals.EFF_Use_Group_Position)
                            {
                                if (TableID == EffectEntryTableID.Table7)
                                {
                                    rspFix2 = new RspFix(
                                    Vector3.One,
                                    SceneManager.SelectedProject.MyEFF.NodeEFF_Table7_Effect_0.MethodsForGL().GetPosition(GroupInternalID),
                                    SceneManager.SelectedProject.MyEFF.NodeEFF_Table7_Effect_0.MethodsForGL().GetAngle(GroupInternalID));
                                }
                                else if (TableID == EffectEntryTableID.Table8)
                                {
                                    rspFix2 = new RspFix(
                                    Vector3.One,
                                    SceneManager.SelectedProject.MyEFF.NodeEFF_Table8_Effect_1.MethodsForGL().GetPosition(GroupInternalID),
                                    SceneManager.SelectedProject.MyEFF.NodeEFF_Table8_Effect_1.MethodsForGL().GetAngle(GroupInternalID));
                                }
                            }

                            RspFix rspFix = new RspFix(
                                   Vector3.One,
                                   SceneManager.SelectedProject.MyEFF.NodeEFF_EffectEntry.MethodsForGL().GetPosition(ID),
                                   SceneManager.SelectedProject.MyEFF.NodeEFF_EffectEntry.MethodsForGL().GetAngle(ID));

                            if (DataBase.InternalModels.ContainsKey(Consts.ModelKey_EFF_EntryPoint))
                            {
                                if (mode == RenderMode.ModelMode)
                                {
                                    DataBase.InternalModels.RenderModel(Consts.ModelKey_EFF_EntryPoint, rspFix, rspFix2);
                                }
                                else if (mode == RenderMode.BoxMode)
                                {
                                    RenderAppModel.BoundingBoxViewer(DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKey_EFF_EntryPoint), rspFix, rspFix2, useColor);
                                }
                                else if (mode == RenderMode.SelectMode)
                                {
                                    RenderAppModel.BoundingBoxToSelect(DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKey_EFF_EntryPoint), rspFix, rspFix2, useColor);
                                }

                            }
                            else
                            {
                                if (mode == RenderMode.BoxMode)
                                {
                                    RenderAppModel.NoneBoundingBoxViewer(boundNoneEFF, -boundNoneEFF, rspFix, rspFix2, useColor);
                                }
                                else if (mode == RenderMode.SelectMode)
                                {
                                    RenderAppModel.NoneBoundingBoxToSelect(boundNoneEFF, -boundNoneEFF, rspFix, rspFix2, useColor);
                                }

                            }
                        }

                    }
                }

            }
        }

        private static void RenderITA_TriggerZone(RenderMode mode)
        {
            if (Globals.RenderItemsITA)
            {
                foreach (ItemNode item in SceneManager.SelectedProject.MySpecial.NodeITA.Items)
                {
                    RenderSpecial_TriggerZone((ObjectNode)item, SceneManager.SelectedProject.MySpecial.NodeITA.MethodsForGL(), mode);
                }

                foreach (ItemNode item in SceneManager.SelectedProject.MySpecial.NodeITA.Items)
                {
                    RenderSpecial_TZ_Points((ObjectNode)item, SceneManager.SelectedProject.MySpecial.NodeITA.MethodsForGL(), mode);
                }
            }
        }

        private static void RenderAEV_TriggerZone(RenderMode mode)
        {
            if (Globals.RenderEventsAEV)
            {
                foreach (ItemNode item in SceneManager.SelectedProject.MySpecial.NodeAEV.Items)
                {
                    RenderSpecial_TriggerZone((ObjectNode)item, SceneManager.SelectedProject.MySpecial.NodeAEV.MethodsForGL(), mode);
                }

                foreach (ItemNode item in SceneManager.SelectedProject.MySpecial.NodeAEV.Items)
                {
                    RenderSpecial_TZ_Points((ObjectNode)item, SceneManager.SelectedProject.MySpecial.NodeAEV.MethodsForGL(), mode);
                }
            }
        }

        private static void RenderSpecial_TZ_Points(ObjectNode item, SpecialMethodsForGL MethodsForGL, RenderMode mode) 
        {
            ushort ID = item.ObjLineRef;
            GroupType Group = item.Group;
            SpecialType specialType = MethodsForGL.GetSpecialType(ID);

            if ( (specialType == SpecialType.T03_Items && Globals.RenderItemTriggerZone)
              || (specialType != SpecialType.T03_Items && Globals.RenderSpecialTriggerZone) )
            {
                Render_Any_TriggerZone_Points(ID, item.GetHashCode(), Group, MethodsForGL, mode);
            }
        }

        private static void RenderSpecial_TriggerZone(ObjectNode item, SpecialMethodsForGL MethodsForGL, RenderMode mode)
        {
            ushort ID = item.ObjLineRef;
            GroupType Group = item.Group;

            if (MethodsForGL.GetSpecialType(ID) == SpecialType.T03_Items)
            {
                if (Globals.RenderItemTriggerZone)
                {
                    Vector4 TriggerZoneColor = Globals.GL_ColorItemTriggerZone;

                    if (mode == RenderMode.BoxMode && SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode()) // triggerzone do item selecionado
                    && SceneManager.SelectedTreeView.SelectedNodes[item.GetHashCode()].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.MAIN_OBJ))
                    {
                        TriggerZoneColor = Globals.GL_ColorSelected;
                    }
                    else if (mode == RenderMode.BoxMode && SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode()) // item ou Aura selecionado
                    && !SceneManager.SelectedTreeView.SelectedNodes[item.GetHashCode()].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.MAIN_OBJ))
                    {
                        TriggerZoneColor = Globals.GL_ColorItemTriggerZoneSelected;
                    }

                    Render_Any_TriggerZone(ID, item.GetHashCode(), Group, MethodsForGL, mode, TriggerZoneColor);
                }
            }
            else
            {
                if (Globals.RenderSpecialTriggerZone)
                {
                    Vector4 mColor = new Vector4(0f, 0f, 0f, 1f);

                    if (mode == RenderMode.BoxMode)
                    {
                        if (Group == GroupType.ITA)
                        {
                            mColor = Globals.GL_ColorITA;
                        }
                        else if (Group == GroupType.AEV)
                        {
                            mColor = Globals.GL_ColorAEV;
                        }

                        if (Globals.UseMoreSpecialColors)
                        {
                            mColor = ReturnMoreSpecialColor(MethodsForGL.GetSpecialType(ID), mColor);
                        }
                    }

                    Render_Any_TriggerZone_With_Main_Select_Check(ID, item.GetHashCode(), Group, MethodsForGL, mode, mColor);
                }
            }
        }

        private static void RenderITA_ItemObj(RenderMode mode)
        {
            if (Globals.RenderItemsITA)
            {
                foreach (ItemNode item in SceneManager.SelectedProject.MySpecial.NodeITA.Items)
                {
                    RenderSpecial_ItemObj((ObjectNode)item, SceneManager.SelectedProject.MySpecial.NodeITA.MethodsForGL(), mode);
                }
            }
        }

        private static void RenderAEV_ItemObj(RenderMode mode)
        {
            if (Globals.RenderEventsAEV)
            {
                foreach (ItemNode item in SceneManager.SelectedProject.MySpecial.NodeAEV.Items)
                {
                    RenderSpecial_ItemObj((ObjectNode)item, SceneManager.SelectedProject.MySpecial.NodeAEV.MethodsForGL(), mode);
                }
            }
        }

        private static void RenderSpecial_ItemObj(ObjectNode item, SpecialMethodsForGL MethodsForGL, RenderMode mode)
        {
            ushort ID = item.ObjLineRef;
            GroupType Group = item.Group;

            if (MethodsForGL.GetSpecialType(ID) != SpecialType.T03_Items) { return; }

            byte itemGroup = (byte)((((byte)Group) & 0xF0) + (byte)SubObjType.__SPECIAL_ITEM);
            Vector4 useColor = new Vector4(((byte)ID) / 255f, ((byte)(ID >> 8)) / 255f, itemGroup / 255f, 1f);

            Vector4 mColor = new Vector4(0, 0, 0, 1f);
            if (Group == GroupType.ITA)
            {
                mColor = Globals.GL_ColorITA;
            }
            else if (Group == GroupType.AEV)
            {
                mColor = Globals.GL_ColorAEV;
            }

            bool IsSelected = SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode());

            // do objeto item
            if (IsSelected && SceneManager.SelectedTreeView.SelectedNodes[item.GetHashCode()].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.__SPECIAL_ITEM))
            {
                mColor = Globals.GL_ColorSelected;
            }
            else if (IsSelected)
            {
                mColor = Globals.GL_ColorItemTriggerZoneSelected;
            }

            RspFix rspFix = new RspFix(Vector3.One, MethodsForGL.GetItemPosition(ID), MethodsForGL.GetItemRotation(ID));

            ushort item_ID = MethodsForGL.GetItemModelID(ID);
            ushort enemy_ID = MethodsForGL.GetEnemyID_SnakeSpawn(ID);

            // snakeInBoxAddon
            if (Globals.EnableCustomSnakeInBoxAddon != CustomSnakeInBoxAddon.OFF && item_ID == 0x1000 && enemy_ID != 0x0000
             && MethodsForGL.GetEndianness() == SimpleEndianBinaryIO.Endianness.LittleEndian)
            {
                //Vector4 sColor = mode == RenderMode.SelectMode ? useColor : mColor;
                //RenderEnemyMethod(mode, enemy_ID, ref sColor, ref rspFix);
                // esse codigo é executado no metodo RenderSpecial_SnakeInBoxAddon, por uma questão de performace na troca de shader
                // esse if existe ainda para manter a logica funcionando.
            }

            // Render Item Model
            else if (DataBase.ItemsIDs.List.ContainsKey(item_ID) && DataBase.ItemsModels.ContainsKey(DataBase.ItemsIDs.List[item_ID].ObjectModel))
            {
                if (mode == RenderMode.ModelMode)
                {
                    DataBase.ItemsModels.RenderModel(DataBase.ItemsIDs.List[item_ID].ObjectModel, rspFix);
                }
                else if (mode == RenderMode.BoxMode)
                {
                    RenderAppModel.BoundingBoxViewer(
                        DataBase.ItemsModels.GetBoundingBoxLimit(DataBase.ItemsIDs.List[item_ID].ObjectModel),
                        rspFix, mColor);
                }
                else if (mode == RenderMode.SelectMode)
                {
                    RenderAppModel.BoundingBoxToSelect(
                        DataBase.ItemsModels.GetBoundingBoxLimit(DataBase.ItemsIDs.List[item_ID].ObjectModel),
                        rspFix, useColor);
                }
            }
            else if (DataBase.InternalModels.ContainsKey(Consts.ModelKey_NO_MODEL))
            {
                if (mode == RenderMode.ModelMode)
                {
                    DataBase.InternalModels.RenderModel(Consts.ModelKey_NO_MODEL, rspFix);
                }
                else if (mode == RenderMode.BoxMode)
                {
                    RenderAppModel.BoundingBoxViewer(
                        DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKey_NO_MODEL),
                        rspFix, mColor);
                }
                else if (mode == RenderMode.SelectMode)
                {
                    RenderAppModel.BoundingBoxToSelect(
                        DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKey_NO_MODEL),
                        rspFix, useColor);
                }
            }
            else
            {
                if (mode == RenderMode.BoxMode)
                {
                    RenderAppModel.NoneBoundingBoxViewer(boundNoneItem, -boundNoneItem, rspFix, mColor);
                }
                else if (mode == RenderMode.SelectMode)
                {
                    RenderAppModel.NoneBoundingBoxToSelect(boundNoneItem, -boundNoneItem, rspFix, useColor);
                }
            }

        }

        private static void RenderSpecial_SnakeInBoxAddon(RenderMode mode) 
        {
            if (Globals.EnableCustomSnakeInBoxAddon != CustomSnakeInBoxAddon.OFF)
            {
                if (Globals.RenderItemsITA)
                {
                    foreach (ItemNode item in SceneManager.SelectedProject.MySpecial.NodeITA.Items)
                    {
                        RenderSpecial_SnakeInBoxAddon_SubPart((ObjectNode)item, SceneManager.SelectedProject.MySpecial.NodeITA.MethodsForGL(), mode);
                    }
                }

                if (Globals.RenderEventsAEV)
                {
                    foreach (ItemNode item in SceneManager.SelectedProject.MySpecial.NodeAEV.Items)
                    {
                        RenderSpecial_SnakeInBoxAddon_SubPart((ObjectNode)item, SceneManager.SelectedProject.MySpecial.NodeAEV.MethodsForGL(), mode);
                    }
                }
            }
        }

        private static void RenderSpecial_SnakeInBoxAddon_SubPart(ObjectNode item, SpecialMethodsForGL MethodsForGL, RenderMode mode) 
        {
            ushort ID = item.ObjLineRef;
            GroupType Group = item.Group;

            if (MethodsForGL.GetSpecialType(ID) != SpecialType.T03_Items) { return; }

            byte itemGroup = (byte)((((byte)Group) & 0xF0) + (byte)SubObjType.__SPECIAL_ITEM);
            Vector4 useColor = new Vector4(((byte)ID) / 255f, ((byte)(ID >> 8)) / 255f, itemGroup / 255f, 1f);

            Vector4 mColor = new Vector4(0, 0, 0, 1f);
            if (Group == GroupType.ITA)
            {
                mColor = Globals.GL_ColorITA;
            }
            else if (Group == GroupType.AEV)
            {
                mColor = Globals.GL_ColorAEV;
            }

            bool IsSelected = SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode());

            // do objeto item
            if (IsSelected && SceneManager.SelectedTreeView.SelectedNodes[item.GetHashCode()].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.__SPECIAL_ITEM))
            {
                mColor = Globals.GL_ColorSelected;
            }
            else if (IsSelected)
            {
                mColor = Globals.GL_ColorItemTriggerZoneSelected;
            }

            RspFix rspFix = new RspFix(Vector3.One, MethodsForGL.GetItemPosition(ID), MethodsForGL.GetItemRotation(ID));

            ushort item_ID = MethodsForGL.GetItemModelID(ID);
            ushort enemy_ID = MethodsForGL.GetEnemyID_SnakeSpawn(ID);

            // snakeInBoxAddon
            if (Globals.EnableCustomSnakeInBoxAddon != CustomSnakeInBoxAddon.OFF && item_ID == 0x1000 && enemy_ID != 0x0000
             && MethodsForGL.GetEndianness() == SimpleEndianBinaryIO.Endianness.LittleEndian)
            {
                Vector4 sColor = mode == RenderMode.SelectMode ? useColor : mColor;
                RenderEnemyMethod(mode, enemy_ID, ref sColor, ref rspFix);
            }
        }

        private static void RenderSpecial_ItemTrigggerRadius_RenderModeBoxMode() 
        {
            if (Globals.RenderItemTriggerRadius)
            {
                if (Globals.RenderItemsITA)
                {
                    foreach (ItemNode item in SceneManager.SelectedProject.MySpecial.NodeITA.Items)
                    {
                        RenderSpecial_ItemTrigggerRadius_RenderModeBoxMode_SubPart((ObjectNode)item, SceneManager.SelectedProject.MySpecial.NodeITA.MethodsForGL());
                    }
                }

                if (Globals.RenderEventsAEV)
                {
                    foreach (ItemNode item in SceneManager.SelectedProject.MySpecial.NodeAEV.Items)
                    {
                        RenderSpecial_ItemTrigggerRadius_RenderModeBoxMode_SubPart((ObjectNode)item, SceneManager.SelectedProject.MySpecial.NodeAEV.MethodsForGL());
                    }
                }
            }
        }

        private static void RenderSpecial_ItemTrigggerRadius_RenderModeBoxMode_SubPart(ObjectNode item, SpecialMethodsForGL MethodsForGL) 
        {
            ushort ID = item.ObjLineRef;
            if (MethodsForGL.GetSpecialType(ID) != SpecialType.T03_Items) { return; }

            //RenderItemTriggerRadius
            float ItemTrigggerRadius = MethodsForGL.GetItemTrigggerRadius(ID);
            if (ItemTrigggerRadius != 0)
            {
                Vector4 RadiusColor = Globals.GL_ColorItemTrigggerRadius;

                if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode()))
                {
                    RadiusColor = Globals.GL_ColorItemTrigggerRadiusSelected;
                }

                RenderAppModel.CircleRadiusViewer(new Vector4(MethodsForGL.GetItemPosition(ID), ItemTrigggerRadius), RadiusColor);
            }
        }

        private static void RenderSpecial_ItemAura(RenderMode mode)
        {
            if (SceneManager.SelectedProject != null && Globals.RenderItemAura && Globals.RenderItemsITA)
            {
                foreach (ItemNode item in SceneManager.SelectedProject.MySpecial.NodeITA.Items)
                {
                    RenderSpecial_ItemAura_SubPart((ObjectNode)item, SceneManager.SelectedProject.MySpecial.NodeITA.MethodsForGL(), mode);
                }
            }
  
            if (SceneManager.SelectedProject != null && Globals.RenderItemAura && Globals.RenderEventsAEV)
            {
                foreach (ItemNode item in SceneManager.SelectedProject.MySpecial.NodeAEV.Items)
                {
                    RenderSpecial_ItemAura_SubPart((ObjectNode)item, SceneManager.SelectedProject.MySpecial.NodeAEV.MethodsForGL(), mode);
                }
            }
        }

        private static void RenderSpecial_ItemAura_SubPart(ObjectNode item, SpecialMethodsForGL MethodsForGL, RenderMode mode)
        {
            ushort ID = item.ObjLineRef;
         
            if (MethodsForGL.GetSpecialType(ID) != SpecialType.T03_Items) { return; }

            byte auraType = MethodsForGL.GetAuraType(ID);
            OtkVector3 auraPos = MethodsForGL.GetAuraPos(ID);

            if (mode == RenderMode.BoxMode)
            {
                Vector4 mColor = new Vector4(0.8f, 0.8f, 0.8f, 0.4f);
                Vector4 borderColor = new Vector4(0.4f, 0.4f, 0.4f, 0.5f);

                Vector4 auraColor = new Vector4(1f, 1f, 1f, 0.5f); // case 2 and 8

                switch (auraType)
                {
                    case 3:
                        auraColor = new Vector4(0x3A / 255f, 0x9B / 255f, 0xE0 / 255f, 0.5f);
                        break;
                    case 4:
                        auraColor = new Vector4(0xDA / 255f, 0xEF / 255f, 0x9B / 255f, 0.5f);
                        break;
                    case 5:
                        auraColor = new Vector4(0xEF / 255f, 0xB4 / 255f, 0x8D / 255f, 0.5f);
                        break;
                    case 7:
                        auraColor = new Vector4(0xD5 / 255f, 0xE0 / 255f, 0xD7 / 255f, 0.5f);
                        break;
                    case 9:
                        auraColor = new Vector4(0xE0 / 255f, 0xAF / 255f, 0x64 / 255f, 0.5f);
                        break;
                }

                bool IsSelected = SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode());
                if (IsSelected && SceneManager.SelectedTreeView.SelectedNodes[item.GetHashCode()].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.__SPECIAL_AURA))
                {
                    mColor = Globals.GL_ColorSelected;
                    borderColor = Globals.GL_ColorSelected;
                    mColor.W = 0.2f;
                    auraColor = Globals.GL_ColorSelected;
                    auraColor.W = 0.8f;
                }
                else if (IsSelected)
                {
                    mColor = Globals.GL_ColorItemTriggerZoneSelected;
                    borderColor = Globals.GL_ColorItemTriggerZoneSelected;
                    mColor.W = 0.1f;
                    borderColor.W = 0.5f;
                    auraColor = Globals.GL_ColorSelectedAlt2;
                    auraColor.W = 0.8f;
                }

                switch (auraType)
                {
                    case 1:
                        RenderAppModel.Render_Aura_Sparkle_BARY(auraPos, mColor, borderColor);
                        break;
                    case 2:
                    case 3:
                    case 4:
                    case 5:
                        RenderAppModel.Render_Aura_Base(auraPos, auraColor);
                        break;
                    case 6:
                        if (IsSelected)
                        {
                            RenderAppModel.Render_Aura_Base(auraPos, auraColor);
                        }
                        else
                        {
                            RenderAppModel.Render_Aura_AutoColored(auraPos);
                        }
                        break;
                    case 7:
                        RenderAppModel.Render_Aura_Type7_Viewer(auraPos, auraColor);
                        break;
                    case 8:
                        RenderAppModel.Render_Aura_Type8_Viewer(auraPos, auraColor);
                        break;
                    case 9:
                        RenderAppModel.Render_Aura_Type9_Viewer(auraPos, auraColor);
                        break;
                    default:
                        RenderAppModel.Render_Aura_None_BARY(auraPos, mColor, borderColor);
                        break;
                }
            }
            else if (mode == RenderMode.SelectMode)
            {
                GroupType Group = item.Group;
                byte itemGroup = (byte)((((byte)Group) & 0xF0) + (byte)SubObjType.__SPECIAL_AURA);
                Vector4 useColor = new Vector4(((byte)ID) / 255f, ((byte)(ID >> 8)) / 255f, itemGroup / 255f, 1f);

                switch (auraType)
                {
                    case 1:
                        RenderAppModel.Render_Aura_Sparkle_Solid(auraPos, useColor);
                        break;
                    case 2:
                    case 3:
                    case 4:
                    case 5:
                    case 6:
                        RenderAppModel.Render_Aura_Solid(auraPos, useColor);
                        break;
                    case 7:
                        RenderAppModel.Render_Aura_Type7_Solid(auraPos, useColor);
                        break;
                    case 8:
                        RenderAppModel.Render_Aura_Type8_Solid(auraPos, useColor);
                        break;
                    case 9:
                        RenderAppModel.Render_Aura_Type9_Solid(auraPos, useColor);
                        break;
                    default:
                        RenderAppModel.Render_Aura_None_Solid(auraPos, useColor);
                        break;
                }
            }

        }


        private static void RenderQuadCustomPoint(RenderMode mode)
        {
            if (Globals.RenderFileQuadCustom)
            {
                foreach (ItemNode item in SceneManager.MyQuadCustom.NodeQuadCustom.Items)
                {
                    Vector4 mColor = Globals.GL_ColorQuadCustom;
                    ushort ID = item.ObjLineRef;

                    if (mode == RenderMode.BoxMode && Globals.UseMoreQuadCustomColors)
                    {
                        mColor = SceneManager.MyQuadCustom.NodeQuadCustom.MethodsForGL().GetCustomColor(ID);
                    }

                    if (mode == RenderMode.BoxMode && SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode())
                     && SceneManager.SelectedTreeView.SelectedNodes[item.GetHashCode()].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.__SPECIAL_ITEM))
                    {
                        mColor = Globals.GL_ColorSelected;
                    }
                    else if (mode == RenderMode.BoxMode && SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode()))
                    {
                        mColor = Globals.GL_ColorItemTriggerZoneSelected;
                    }

                    byte itemGroup = (((byte)GroupType.QUAD_CUSTOM) & 0xF0) + (byte)SubObjType.__SPECIAL_ITEM;
                    Vector4 useColor = new Vector4(((byte)ID) / 255f, ((byte)(ID >> 8)) / 255f, itemGroup / 255f, 1f);

                    RspFix rspFix = new RspFix(
                        SceneManager.MyQuadCustom.NodeQuadCustom.MethodsForGL().GetScale(ID),
                        SceneManager.MyQuadCustom.NodeQuadCustom.MethodsForGL().GetPosition(ID),
                        SceneManager.MyQuadCustom.NodeQuadCustom.MethodsForGL().GetAngle(ID));

                    var status = SceneManager.MyQuadCustom.NodeQuadCustom.MethodsForGL().GetQuadCustomPointStatus(ID);
                    if (status == QuadCustomPointStatus.ArrowPoint01)
                    {

                        if (DataBase.InternalModels.ContainsKey(Consts.ModelKeyQuadCustomPoint))
                        {
                            if (mode == RenderMode.ModelMode)
                            {
                                DataBase.InternalModels.RenderModel(Consts.ModelKeyQuadCustomPoint, rspFix);
                            }
                            else if (mode == RenderMode.BoxMode)
                            {
                                RenderAppModel.BoundingBoxViewer(
                                    DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyQuadCustomPoint),
                                    rspFix, mColor);
                            }
                            else if (mode == RenderMode.SelectMode)
                            {
                                RenderAppModel.BoundingBoxToSelect(
                                    DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyQuadCustomPoint),
                                    rspFix, useColor);
                            }
                        }
                        else
                        {
                            if (mode == RenderMode.BoxMode)
                            {
                                RenderAppModel.NoneBoundingBoxViewer(boundNoneQuadCustom, -boundNoneQuadCustom, rspFix, mColor);
                            }
                            else if (mode == RenderMode.SelectMode)
                            {
                                RenderAppModel.NoneBoundingBoxToSelect(boundNoneQuadCustom, -boundNoneQuadCustom, rspFix, useColor);
                            }

                        }

                    }
                    else if (status == QuadCustomPointStatus.CustomModel02)
                    {
                        uint CustomModelID = SceneManager.MyQuadCustom.NodeQuadCustom.MethodsForGL().GetPointModelID(ID);

                        if (DataBase.QuadCustomIDs.List.ContainsKey(CustomModelID) && DataBase.QuadCustomModels.ContainsKey(DataBase.QuadCustomIDs.List[CustomModelID].ObjectModel))
                        {
                            if (mode == RenderMode.ModelMode)
                            {
                                DataBase.QuadCustomModels.RenderModel(DataBase.QuadCustomIDs.List[CustomModelID].ObjectModel, rspFix);
                            }
                            else if (mode == RenderMode.BoxMode)
                            {
                                RenderAppModel.BoundingBoxViewer(
                                    DataBase.QuadCustomModels.GetBoundingBoxLimit(DataBase.QuadCustomIDs.List[CustomModelID].ObjectModel),
                                    rspFix, mColor);
                            }
                            else if (mode == RenderMode.SelectMode)
                            {
                                RenderAppModel.BoundingBoxToSelect(
                                    DataBase.QuadCustomModels.GetBoundingBoxLimit(DataBase.QuadCustomIDs.List[CustomModelID].ObjectModel),
                                    rspFix, useColor);
                            }
                        }
                        else
                        {
                            if (mode == RenderMode.BoxMode)
                            {
                                RenderAppModel.NoneBoundingBoxViewer(boundNoneQuadCustom, -boundNoneQuadCustom, rspFix, mColor);
                            }
                            else if (mode == RenderMode.SelectMode)
                            {
                                RenderAppModel.NoneBoundingBoxToSelect(boundNoneQuadCustom, -boundNoneQuadCustom, rspFix, useColor);
                            }
                        }

                    }

                }
            }

        }


        private static void RenderExtras(RenderMode mode)
        {
            if (Globals.RenderExtraObjs)
            {
                foreach (ItemNode item in SceneManager.SelectedProject.MySpecial.NodeEXTRAS.Items)
                {
                    ushort ID = item.ObjLineRef;
                    var association = SceneManager.SelectedProject.MySpecial.Extras.GetAssociationObj(ID);
                    if (association.FileFormat == SpecialFileFormat.AEV && Globals.RenderEventsAEV)
                    {
                        RenderExtrasSubPart((ObjectNode)item, SceneManager.SelectedProject.MySpecial.FileAEV.ExtrasMethodsForGL, association.LineID, association.SubObjID, SpecialFileFormat.AEV, mode);
                    }
                    else if (association.FileFormat == SpecialFileFormat.ITA && Globals.RenderItemsITA)
                    {
                        RenderExtrasSubPart((ObjectNode)item, SceneManager.SelectedProject.MySpecial.FileITA.ExtrasMethodsForGL, association.LineID, association.SubObjID, SpecialFileFormat.ITA, mode);
                    }

                }
            }

        }

        private static void RenderExtrasSubPart(ObjectNode item, ExtrasMethodsForGL MethodsForGL, ushort ID, byte SubId, SpecialFileFormat FileFormat, RenderMode mode)
        {
            SpecialType specialType = MethodsForGL.GetSpecialType(ID);
            ushort ExtraID = item.ObjLineRef;

            Vector4 useColor = new Vector4(((byte)ExtraID) / 255f, ((byte)(ExtraID >> 8)) / 255f, (byte)GroupType.EXTRAS / 255f, 1f); // selectmode
            Vector4 mColor = Globals.GL_ColorEXTRAS;

            switch (specialType)
            {
                case SpecialType.T01_WarpDoor:
                    if (Globals.RenderExtraWarpDoor)
                    {
                        if (Globals.UseMoreSpecialColors)
                        {
                            mColor = Globals.GL_MoreColor_T01_DoorWarp;
                        }

                        if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode()))
                        {
                            mColor = Globals.GL_ColorSelected;
                        }

                        RspFix rspFix = new RspFix(
                        Vector3.One, //scale
                        MethodsForGL.GetFirstPosition(ID),
                        MethodsForGL.GetWarpRotation(ID));

                        if (DataBase.InternalModels.ContainsKey(Consts.ModelKeyWarpPoint))
                        {
                            if (mode == RenderMode.ModelMode)
                            {
                                DataBase.InternalModels.RenderModel(Consts.ModelKeyWarpPoint, rspFix);
                            }
                            else if (mode == RenderMode.BoxMode)
                            {
                                RenderAppModel.BoundingBoxViewer(
                                    DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyWarpPoint),
                                    rspFix, mColor);
                            }
                            else if (mode == RenderMode.SelectMode)
                            {
                                RenderAppModel.BoundingBoxToSelect(
                                    DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyWarpPoint),
                                    rspFix, useColor);
                            }
                        }
                        else
                        {
                            if (mode == RenderMode.BoxMode)
                            {
                                RenderAppModel.NoneBoundingBoxViewer(boundNoneExtras, -boundNoneExtras, rspFix, mColor);
                            }
                            else if (mode == RenderMode.SelectMode)
                            {
                                RenderAppModel.NoneBoundingBoxToSelect(boundNoneExtras, -boundNoneExtras, rspFix, useColor);
                            }

                        }
                    }
                    break;
                case SpecialType.T13_LocalTeleportation:
                    if (!Globals.HideExtraExceptWarpDoor)
                    {
                        if (Globals.UseMoreSpecialColors)
                        {
                            mColor = Globals.GL_MoreColor_T13_LocalTeleportation;
                        }

                        if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode()))
                        {
                            mColor = Globals.GL_ColorSelected;
                        }

                        RspFix rspFix = new RspFix(
                        Vector3.One, //scale
                        MethodsForGL.GetFirstPosition(ID),
                        MethodsForGL.GetLocationAndLadderRotation(ID));

                        if (DataBase.InternalModels.ContainsKey(Consts.ModelKeyLocalTeleportationPoint))
                        {
                            if (mode == RenderMode.ModelMode)
                            {
                                DataBase.InternalModels.RenderModel(Consts.ModelKeyLocalTeleportationPoint, rspFix);
                            }
                            else if (mode == RenderMode.BoxMode)
                            {
                                RenderAppModel.BoundingBoxViewer(
                                    DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyLocalTeleportationPoint),
                                    rspFix, mColor);
                            }
                            else if (mode == RenderMode.SelectMode)
                            {
                                RenderAppModel.BoundingBoxToSelect(
                                    DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyLocalTeleportationPoint),
                                    rspFix, useColor);
                            }

                        }
                        else
                        {
                            if (mode == RenderMode.BoxMode)
                            {
                                RenderAppModel.NoneBoundingBoxViewer(boundNoneExtras, -boundNoneExtras, rspFix, mColor);
                            }
                            else if (mode == RenderMode.SelectMode)
                            {
                                RenderAppModel.NoneBoundingBoxToSelect(boundNoneExtras, -boundNoneExtras, rspFix, useColor);
                            }

                        }
                    }
                    break;
                case SpecialType.T10_FixedLadderClimbUp:
                    if (!Globals.HideExtraExceptWarpDoor)
                    {
                        if (Globals.UseMoreSpecialColors)
                        {
                            mColor = Globals.GL_MoreColor_T10_FixedLadderClimbUp;
                        }

                        if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode()))
                        {
                            mColor = Globals.GL_ColorSelected;
                        }

                        RspFix rspFix = new RspFix(
                        Vector3.One, //scale
                        MethodsForGL.GetFirstPosition(ID),
                        MethodsForGL.GetLocationAndLadderRotation(ID));

                        if (DataBase.InternalModels.ContainsKey(Consts.ModelKeyLadderPoint)
                         && DataBase.InternalModels.ContainsKey(Consts.ModelKeyLadderObj))
                        {
                            //renderiza o X que aparece no chão
                            if (mode == RenderMode.ModelMode)
                            {
                                DataBase.InternalModels.RenderModel(Consts.ModelKeyLadderPoint, rspFix);
                            }
                            else if (mode == RenderMode.BoxMode)
                            {
                                RenderAppModel.BoundingBoxViewer(
                                    DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyLadderPoint),
                                    rspFix, mColor);
                            }
                            else if (mode == RenderMode.SelectMode)
                            {
                                RenderAppModel.BoundingBoxToSelect(
                                    DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyLadderPoint),
                                    rspFix, useColor);
                            }

                            //renderiza a escada
                            sbyte stepCount = MethodsForGL.GetLadderStepCount(ID);
                            if (stepCount >= 2)
                            {
                                if (mode == RenderMode.ModelMode)
                                {
                                    float maxHeight = DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyLadderObj).UpperBoundary.Y;
                                    DataBase.InternalModels.RenderModel(Consts.ModelKeyLadderObj, rspFix);

                                    for (int i = 1; i < stepCount; i++)
                                    {
                                        Vector3 position = new Vector3(MethodsForGL.GetFirstPosition(ID).X,
                                            MethodsForGL.GetFirstPosition(ID).Y + maxHeight,
                                            MethodsForGL.GetFirstPosition(ID).Z);

                                        RspFix irspFix = new RspFix(
                                        rspFix.Scale, //scale
                                        position,
                                        rspFix.Rotation);

                                        DataBase.InternalModels.RenderModel(Consts.ModelKeyLadderObj, irspFix);

                                        maxHeight += DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyLadderObj).UpperBoundary.Y;
                                    }
                                }

                                Vector3 UpperBoundary = new Vector3(
                                    DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyLadderObj).UpperBoundary.X,
                                    DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyLadderObj).UpperBoundary.Y * stepCount, //altura correta
                                    DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyLadderObj).UpperBoundary.Z);
                                Vector3 LowerBoundary = DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyLadderObj).LowerBoundary;

                                if (mode == RenderMode.BoxMode)
                                {
                                    RenderAppModel.BoundingBoxViewer(new BoundingBoxLimit(LowerBoundary, UpperBoundary), rspFix, mColor);
                                }
                                else if (mode == RenderMode.SelectMode)
                                {
                                    RenderAppModel.BoundingBoxToSelect(new BoundingBoxLimit(LowerBoundary, UpperBoundary), rspFix, useColor);
                                }

                            }
                            else if (stepCount <= -2)
                            {
                                if (mode == RenderMode.ModelMode)
                                {
                                    float minHeight = DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyLadderObj).UpperBoundary.Y;
                                    Vector3 position1 = new Vector3(
                                          MethodsForGL.GetFirstPosition(ID).X,
                                          MethodsForGL.GetFirstPosition(ID).Y - minHeight,
                                          MethodsForGL.GetFirstPosition(ID).Z);


                                    RspFix inrspFix = new RspFix(
                                    rspFix.Scale, //scale
                                    position1,
                                    rspFix.Rotation);

                                    DataBase.InternalModels.RenderModel(Consts.ModelKeyLadderObj, inrspFix);

                                    for (int i = 1; i < -stepCount; i++)
                                    {
                                        minHeight += DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyLadderObj).UpperBoundary.Y;

                                        Vector3 position = new Vector3(
                                            MethodsForGL.GetFirstPosition(ID).X,
                                            MethodsForGL.GetFirstPosition(ID).Y - minHeight,
                                            MethodsForGL.GetFirstPosition(ID).Z);

                                        RspFix irspFix = new RspFix(
                                        rspFix.Scale, //scale
                                        position,
                                        rspFix.Rotation);

                                        DataBase.InternalModels.RenderModel(Consts.ModelKeyLadderObj, irspFix);
                                    }
                                }

                                Vector3 UpperBoundary = new Vector3(
                                    DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyLadderObj).UpperBoundary.X,
                               DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyLadderObj).LowerBoundary.Y,
                               DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyLadderObj).UpperBoundary.Z);

                                float _minHeight = DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyLadderObj).UpperBoundary.Y * (-stepCount);
                                Vector3 LowerBoundary = new Vector3(
                                    DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyLadderObj).LowerBoundary.X,
                                   -_minHeight,
                                   DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyLadderObj).LowerBoundary.Z);

                                if (mode == RenderMode.BoxMode)
                                {
                                    RenderAppModel.BoundingBoxViewer(new BoundingBoxLimit(LowerBoundary, UpperBoundary), rspFix, mColor);
                                }
                                else if (mode == RenderMode.SelectMode)
                                {
                                    RenderAppModel.BoundingBoxToSelect(new BoundingBoxLimit(LowerBoundary, UpperBoundary), rspFix, useColor);
                                }
                            }
                            else
                            {
                                if (DataBase.InternalModels.ContainsKey(Consts.ModelKeyLadderError))
                                {
                                    if (mode == RenderMode.ModelMode)
                                    {
                                        DataBase.InternalModels.RenderModel(Consts.ModelKeyLadderError, rspFix);
                                    }
                                    else if (mode == RenderMode.BoxMode)
                                    {
                                        RenderAppModel.BoundingBoxViewer(
                                            DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyLadderError),
                                            rspFix, mColor);
                                    }
                                    else if (mode == RenderMode.SelectMode)
                                    {
                                        RenderAppModel.BoundingBoxToSelect(
                                            DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyLadderError),
                                            rspFix, useColor);
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (mode == RenderMode.BoxMode)
                            {
                                RenderAppModel.NoneBoundingBoxViewer(boundNoneExtras, -boundNoneExtras, rspFix, mColor);
                            }
                            else if (mode == RenderMode.SelectMode)
                            {
                                RenderAppModel.NoneBoundingBoxToSelect(boundNoneExtras, -boundNoneExtras, rspFix, useColor);
                            }
                        }
                    }
                    break;
                case SpecialType.T12_AshleyHideCommand:
                    if (!Globals.HideExtraExceptWarpDoor)
                    {
                        if (Globals.UseMoreSpecialColors)
                        {
                            mColor = Globals.GL_MoreColor_T12_AshleyHideCommand;
                        }

                        Vector4 zoneColor = mColor;

                        if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode()))
                        {
                            var subObjectType = SceneManager.SelectedTreeView.SelectedNodes[item.GetHashCode()].Obj.SubObjectType;
                            bool hasPointSelected = subObjectType.HasAtLeastOneFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_0 | SelectedSubObjType.__TRIGGERZONE_CORNER_1 | SelectedSubObjType.__TRIGGERZONE_CORNER_2 | SelectedSubObjType.__TRIGGERZONE_CORNER_3);

                            if (hasPointSelected)
                            {
                                zoneColor = Globals.GL_ColorSelectedAlt2;
                                mColor = Globals.GL_ColorSelectedAlt2;
                            }

                            if (subObjectType.HasFlagFast(SelectedSubObjType.MAIN_OBJ))
                            {
                                mColor = Globals.GL_ColorSelected;
                                if (subObjectType.HasFlagFast(SelectedSubObjType.__SECOND_OBJ) == false)
                                {
                                    zoneColor = Globals.GL_ColorSelectedAlt2;
                                }
                            }

                            if (subObjectType.HasFlagFast(SelectedSubObjType.__SECOND_OBJ))
                            {
                                zoneColor = Globals.GL_ColorSelected;
                                if (subObjectType.HasFlagFast(SelectedSubObjType.MAIN_OBJ) == false)
                                {
                                    mColor = Globals.GL_ColorSelectedAlt2;
                                }
                            }
                        }

                        RspFix rspFix = new RspFix(
                        Vector3.One, //scale
                        MethodsForGL.GetAshleyPoint(ID),
                        Matrix4.Identity); //Rotation

                        if (DataBase.InternalModels.ContainsKey(Consts.ModelKeyAshleyPoint))
                        {
                            if (mode == RenderMode.ModelMode)
                            {
                                DataBase.InternalModels.RenderModel(Consts.ModelKeyAshleyPoint, rspFix);
                            }
                            else if (mode == RenderMode.BoxMode)
                            {
                                RenderAppModel.BoundingBoxViewer(
                                    DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyAshleyPoint),
                                    rspFix, mColor);
                            }
                            else if (mode == RenderMode.SelectMode)
                            {
                                RenderAppModel.BoundingBoxToSelect(
                                       DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyAshleyPoint),
                                       rspFix, useColor);
                            }
                        }
                        else
                        {
                            if (mode == RenderMode.BoxMode)
                            {
                                RenderAppModel.NoneBoundingBoxViewer(boundNoneExtras, -boundNoneExtras, rspFix, mColor);
                            }
                            else if (mode == RenderMode.SelectMode)
                            {
                                RenderAppModel.NoneBoundingBoxToSelect(boundNoneExtras, -boundNoneExtras, rspFix, useColor);
                            }
                        }

                        // AshleyZone
                        if (mode == RenderMode.BoxMode)
                        {
                            RenderAppModel.PlaneZoneViewer(MethodsForGL.GetAshleyHidingZoneCornerMatrix4(ID), zoneColor);
                        }
                        else if (mode == RenderMode.SelectMode)
                        {
                            Vector4 useZoneColor = new Vector4(((byte)ExtraID) / 255f, ((byte)(ExtraID >> 8)) / 255f, (byte)GroupType.ASHLEYZONE / 255f, 1f); // selectmode
                            RenderAppModel.PlaneZoneSolid(MethodsForGL.GetAshleyHidingZoneCornerMatrix4(ID), useZoneColor);
                        }
                    }
                    break;
                case SpecialType.T15_AdaGrappleGun:
                    if (!Globals.HideExtraExceptWarpDoor)
                    {
                        if (SubId == 0)
                        {
                            RenderGrappleGun(item, MethodsForGL, ID, SubId, FileFormat, MethodsForGL.GetFirstPosition(ID), mode);
                        }
                        else if (SubId == 1)
                        {
                            RenderGrappleGun(item, MethodsForGL, ID, SubId, FileFormat, MethodsForGL.GetGrappleGunEndPosition(ID), mode);
                        }
                        else if (SubId == 2 && MethodsForGL.GetGrappleGunParameter3(ID) != 0)
                        {
                            RenderGrappleGun(item, MethodsForGL, ID, SubId, FileFormat, MethodsForGL.GetGrappleGunThirdPosition(ID), mode);
                        }
                    }
                    break;
                default:
                    break;
            }
        }

        private static void RenderGrappleGun(ObjectNode item, ExtrasMethodsForGL MethodsForGL, ushort ID, byte SubId, SpecialFileFormat FileFormat, Vector3 position, RenderMode mode)
        {
            ushort ExtraID = item.ObjLineRef;

            Vector4 useColor = new Vector4(((byte)ExtraID) / 255f, ((byte)(ExtraID >> 8)) / 255f, (byte)GroupType.EXTRAS / 255f, 1f);

            Vector4 mColor = Globals.GL_ColorEXTRAS;
            if (Globals.UseMoreSpecialColors)
            {
                mColor = Globals.GL_MoreColor_T15_AdaGrappleGun;
            }

            if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode()))
            {
                mColor = Globals.GL_ColorSelected;
            }

            RspFix rspFix = new RspFix(
                Vector3.One, //scale
                position,
                MethodsForGL.GetGrappleGunFacingAngleRotation(ID));

            if (DataBase.InternalModels.ContainsKey(Consts.ModelKeyGrappleGunPoint))
            {
                if (mode == RenderMode.ModelMode)
                {
                    DataBase.InternalModels.RenderModel(Consts.ModelKeyGrappleGunPoint, rspFix);
                }
                else if (mode == RenderMode.BoxMode)
                {
                    RenderAppModel.BoundingBoxViewer(
                               DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyGrappleGunPoint),
                               rspFix, mColor);
                }
                else if (mode == RenderMode.SelectMode)
                {
                    RenderAppModel.BoundingBoxToSelect(
                         DataBase.InternalModels.GetBoundingBoxLimit(Consts.ModelKeyGrappleGunPoint),
                         rspFix, useColor);
                }
            }
            else
            {
                if (mode == RenderMode.BoxMode)
                {
                    RenderAppModel.NoneBoundingBoxViewer(boundNoneExtras, -boundNoneExtras, rspFix, mColor);
                }
                else if (mode == RenderMode.SelectMode)
                {
                    RenderAppModel.NoneBoundingBoxToSelect(boundNoneExtras, -boundNoneExtras, rspFix, useColor);
                }
            }
        }


        private static void RenderPosTriggerZoneBox()
        {
            if (SceneManager.SelectedProject != null && Globals.RenderItemsITA)
            {
                foreach (ObjectNode item in SceneManager.SelectedProject.MySpecial.NodeITA.Items)
                {
                    RenderPosTriggerZoneBoxSubPartSpecial(item, SceneManager.SelectedProject.MySpecial.NodeITA.MethodsForGL(), Globals.GL_ColorITA);
                }
            }

            if (SceneManager.SelectedProject != null && Globals.RenderEventsAEV)
            {
                foreach (ObjectNode item in SceneManager.SelectedProject.MySpecial.NodeAEV.Items)
                {
                    RenderPosTriggerZoneBoxSubPartSpecial(item, SceneManager.SelectedProject.MySpecial.NodeAEV.MethodsForGL(), Globals.GL_ColorAEV);
                }
            }

            if (SceneManager.SelectedProject != null && Globals.RenderFileFSE)
            {
                foreach (ObjectNode item in SceneManager.SelectedProject.MyFSE.NodeFSE.Items)
                {
                    RenderPosTriggerZoneBoxSubPart(item, SceneManager.SelectedProject.MyFSE.NodeFSE.MethodsForGL(), Globals.GL_ColorFSE);
                }
            }

            if (SceneManager.SelectedProject != null && Globals.RenderFileSAR)
            {
                foreach (ObjectNode item in SceneManager.SelectedProject.MySAR.NodeSAR.Items)
                {
                    RenderPosTriggerZoneBoxSubPart(item, SceneManager.SelectedProject.MySAR.NodeSAR.MethodsForGL(), Globals.GL_ColorSAR);
                }
            }

            if (SceneManager.SelectedProject != null && Globals.RenderFileEAR)
            {
                foreach (ObjectNode item in SceneManager.SelectedProject.MyEAR.NodeEAR.Items)
                {
                    RenderPosTriggerZoneBoxSubPart(item, SceneManager.SelectedProject.MyEAR.NodeEAR.MethodsForGL(), Globals.GL_ColorEAR);
                }
            }

            if (Globals.RenderFileQuadCustom)
            {
                foreach (ObjectNode item in SceneManager.MyQuadCustom.NodeQuadCustom.Items)
                {
                    ushort ID = item.ObjLineRef;

                    Vector4 mColor = Globals.GL_ColorQuadCustom;

                    if (Globals.UseMoreQuadCustomColors)
                    {
                        mColor = SceneManager.MyQuadCustom.NodeQuadCustom.MethodsForGL().GetCustomColor(ID);
                    }

                    RenderPosTriggerZoneBoxSubPart(item, SceneManager.MyQuadCustom.NodeQuadCustom.MethodsForGL(), mColor);
                }
            }

            if (SceneManager.SelectedProject != null && Globals.RenderFileBLK)
            {
                foreach (ObjectNode item in SceneManager.SelectedProject.MyBLK.NodeBLK_Table2.Items)
                {
                    RenderPosTriggerZoneBoxSubPart(item, SceneManager.SelectedProject.MyBLK.NodeBLK_Table2.MethodsForGL(), Globals.GL_ColorBLK);
                }
            }
        }

        private static void RenderPosTriggerZoneBoxSubPartSpecial(ObjectNode item, SpecialMethodsForGL MethodsForGL, Vector4 frontColor)
        {
            ushort ID = item.ObjLineRef;

            if (MethodsForGL.GetSpecialType(ID) != SpecialType.T03_Items && Globals.RenderSpecialTriggerZone)
            {
                if (Globals.UseMoreSpecialColors)
                {
                    frontColor = ReturnMoreSpecialColor(MethodsForGL.GetSpecialType(ID), frontColor);
                }

                RenderPosTriggerZoneBoxSubPart(item, MethodsForGL, frontColor);
            }
            else if (Globals.RenderItemTriggerZone && MethodsForGL.IsType03WithUseTZ(ID))
            {
                Vector4 TriggerZoneColor = Globals.GL_ColorItemTriggerZone;

                if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode()) // triggerzone do item selecionado
                && SceneManager.SelectedTreeView.SelectedNodes[item.GetHashCode()].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.MAIN_OBJ))
                {
                    TriggerZoneColor = Globals.GL_ColorSelected;
                }
                else if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode()) // item ou Aura selecionado
                && !SceneManager.SelectedTreeView.SelectedNodes[item.GetHashCode()].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.MAIN_OBJ))
                {
                    TriggerZoneColor = Globals.GL_ColorItemTriggerZoneSelected;
                }

                RenderPosTriggerZoneBoxSubPart(item, MethodsForGL, TriggerZoneColor);
            }
        }

        private static void RenderPosTriggerZoneBoxSubPart(ObjectNode item, BaseTriggerZoneMethodsForGL MethodsForGL, Vector4 frontColor)
        {
            ushort Internal_ID = item.ObjLineRef;

            if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode())
             && SceneManager.SelectedTreeView.SelectedNodes[item.GetHashCode()].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.MAIN_OBJ))
            {
                frontColor = Globals.GL_ColorSelected;
            }
            else if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode())
             && SceneManager.SelectedTreeView.SelectedNodes[item.GetHashCode()].Obj.SubObjectType.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_POINT_PARTS))
            {
                frontColor = Globals.GL_ColorSelectedAlt2;
            }

            frontColor.W = TriggerZoneTransparentLevel;

            TriggerZoneCategory currentTzCategory = MethodsForGL.GetZoneCategory(Internal_ID);

            if (currentTzCategory == TriggerZoneCategory.Category01)
            {
                Render_Any_TriggerZoneBoxTransparentSolid(Internal_ID, item.HashCodeID, MethodsForGL, frontColor);
            }
            else if (currentTzCategory == TriggerZoneCategory.Category02)
            {
                Render_Any_TriggerZoneCylinderTransparentSolid(Internal_ID, item.HashCodeID, MethodsForGL, frontColor);
            }
        }


        private static Vector4 ReturnMoreSpecialColor(SpecialType specialType, Vector4 color)
        {
            return specialType switch
            {
                SpecialType.T00_GeneralPurpose => Globals.GL_MoreColor_T00_GeneralPurpose,
                SpecialType.T01_WarpDoor => Globals.GL_MoreColor_T01_DoorWarp,
                SpecialType.T02_CutSceneEvents => Globals.GL_MoreColor_T02_CutSceneEvents,
                SpecialType.T04_GroupedEnemyTrigger => Globals.GL_MoreColor_T04_GroupedEnemyTrigger,
                SpecialType.T05_Message => Globals.GL_MoreColor_T05_Message,
                SpecialType.T08_TypeWriter => Globals.GL_MoreColor_T08_TypeWriter,
                SpecialType.T0A_DamagesThePlayer => Globals.GL_MoreColor_T0A_DamagesThePlayer,
                SpecialType.T0B_FalseCollision => Globals.GL_MoreColor_T0B_FalseCollision,
                SpecialType.T0D_FieldInfo => Globals.GL_MoreColor_T0D_FieldInfo,
                SpecialType.T0E_Crouch => Globals.GL_MoreColor_T0E_Crouch,
                SpecialType.T10_FixedLadderClimbUp => Globals.GL_MoreColor_T10_FixedLadderClimbUp,
                SpecialType.T11_ItemDependentEvents => Globals.GL_MoreColor_T11_ItemDependentEvents,
                SpecialType.T12_AshleyHideCommand => Globals.GL_MoreColor_T12_AshleyHideCommand,
                SpecialType.T13_LocalTeleportation => Globals.GL_MoreColor_T13_LocalTeleportation,
                SpecialType.T14_UsedForElevators => Globals.GL_MoreColor_T14_UsedForElevators,
                SpecialType.T15_AdaGrappleGun => Globals.GL_MoreColor_T15_AdaGrappleGun,
                _ => color,
            };
        }

        private static void RenderFileFSE_TriggerZone(RenderMode mode)
        {
            if (Globals.RenderFileFSE)
            {
                foreach (ItemNode item in SceneManager.SelectedProject.MyFSE.NodeFSE.Items)
                {
                    ushort ID = item.ObjLineRef;
                    Render_Any_TriggerZone_With_Main_Select_Check(ID, item.GetHashCode(), GroupType.FSE, SceneManager.SelectedProject.MyFSE.NodeFSE.MethodsForGL(), mode, Globals.GL_ColorFSE);
                }

                foreach (ItemNode item in SceneManager.SelectedProject.MyFSE.NodeFSE.Items)
                {
                    ushort ID = item.ObjLineRef;
                    Render_Any_TriggerZone_Points(ID, item.GetHashCode(), GroupType.FSE, SceneManager.SelectedProject.MyFSE.NodeFSE.MethodsForGL(), mode);
                }
            }

        }

        private static void RenderFileSAR_TriggerZone(RenderMode mode)
        {
            if (Globals.RenderFileSAR)
            {
                foreach (ItemNode item in SceneManager.SelectedProject.MySAR.NodeSAR.Items)
                {
                    ushort ID = item.ObjLineRef;
                    Render_Any_TriggerZone_With_Main_Select_Check(ID, item.GetHashCode(), GroupType.SAR, SceneManager.SelectedProject.MySAR.NodeSAR.MethodsForGL(), mode, Globals.GL_ColorSAR);
                }

                foreach (ItemNode item in SceneManager.SelectedProject.MySAR.NodeSAR.Items)
                {
                    ushort ID = item.ObjLineRef;
                    Render_Any_TriggerZone_Points(ID, item.GetHashCode(), GroupType.SAR, SceneManager.SelectedProject.MySAR.NodeSAR.MethodsForGL(), mode);
                }
            }

        }

        private static void RenderFileEAR_TriggerZone(RenderMode mode)
        {
            if (Globals.RenderFileEAR)
            {
                foreach (ItemNode item in SceneManager.SelectedProject.MyEAR.NodeEAR.Items)
                {
                    ushort ID = item.ObjLineRef;
                    Render_Any_TriggerZone_With_Main_Select_Check(ID, item.GetHashCode(), GroupType.EAR, SceneManager.SelectedProject.MyEAR.NodeEAR.MethodsForGL(), mode, Globals.GL_ColorEAR);
                }

                foreach (ItemNode item in SceneManager.SelectedProject.MyEAR.NodeEAR.Items)
                {
                    ushort ID = item.ObjLineRef;
                    Render_Any_TriggerZone_Points(ID, item.GetHashCode(), GroupType.EAR, SceneManager.SelectedProject.MyEAR.NodeEAR.MethodsForGL(), mode);
                }
            }

        }

        private static void RenderFileBLK_TriggerZone(RenderMode mode)
        {
            if (Globals.RenderFileBLK)
            {
                foreach (ItemNode item in SceneManager.SelectedProject.MyBLK.NodeBLK_Table2.Items)
                {
                    ushort ID = item.ObjLineRef;
                    Render_Any_TriggerZone_With_Main_Select_Check(ID, item.GetHashCode(), GroupType.BLK_Table2, SceneManager.SelectedProject.MyBLK.NodeBLK_Table2.MethodsForGL(), mode, Globals.GL_ColorBLK);
                }

                foreach (ItemNode item in SceneManager.SelectedProject.MyBLK.NodeBLK_Table2.Items)
                {
                    ushort ID = item.ObjLineRef;
                    Render_Any_TriggerZone_Points(ID, item.GetHashCode(), GroupType.BLK_Table2, SceneManager.SelectedProject.MyBLK.NodeBLK_Table2.MethodsForGL(), mode);
                }
            }
        }

        private static void RenderFileQuadCustom_TriggerZone(RenderMode mode)
        {
            if (Globals.RenderFileQuadCustom)
            {
                foreach (ItemNode item in SceneManager.MyQuadCustom.NodeQuadCustom.Items)
                {
                    ushort ID = item.ObjLineRef;

                    Vector4 mColor = Globals.GL_ColorQuadCustom;

                    if (mode == RenderMode.BoxMode && Globals.UseMoreQuadCustomColors)
                    {
                        mColor = SceneManager.MyQuadCustom.NodeQuadCustom.MethodsForGL().GetCustomColor(ID);
                    }

                    Render_Any_TriggerZone_With_Main_Select_Check(ID, item.GetHashCode(), GroupType.QUAD_CUSTOM, SceneManager.MyQuadCustom.NodeQuadCustom.MethodsForGL(), mode, mColor);
                }

                foreach (ItemNode item in SceneManager.MyQuadCustom.NodeQuadCustom.Items)
                {
                    ushort ID = item.ObjLineRef;
                    Render_Any_TriggerZone_Points(ID, item.GetHashCode(), GroupType.QUAD_CUSTOM, SceneManager.MyQuadCustom.NodeQuadCustom.MethodsForGL(), mode);
                }
            }

        }

        private static void Render_Any_TriggerZone_BoxMode_Category01(ushort Internal_ID, int HashcodeID, GroupType groupType, BaseTriggerZoneMethodsForGL MethodsForGL, Vector4 mColor)
        {
            Matrix4 tz = MethodsForGL.GetTriggerZoneMatrix4(Internal_ID);

            bool wall01Selected = SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(HashcodeID) && SceneManager.SelectedTreeView.SelectedNodes[HashcodeID].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_01);
            bool wall12Selected = SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(HashcodeID) && SceneManager.SelectedTreeView.SelectedNodes[HashcodeID].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_12);
            bool wall23Selected = SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(HashcodeID) && SceneManager.SelectedTreeView.SelectedNodes[HashcodeID].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_23);
            bool wall30Selected = SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(HashcodeID) && SceneManager.SelectedTreeView.SelectedNodes[HashcodeID].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_30);
            bool topSelected = SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(HashcodeID) && SceneManager.SelectedTreeView.SelectedNodes[HashcodeID].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_TOP);
            bool floorSelected = SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(HashcodeID) && SceneManager.SelectedTreeView.SelectedNodes[HashcodeID].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_FLOOR);

            if (wall30Selected || wall01Selected || wall12Selected || wall23Selected || topSelected || floorSelected)
            {
                if (Globals.RenderTriggerZoneBases) // top and floor
                {
                    Vector4 topColor = topSelected ? Globals.GL_Color_Wall_Selected : mColor;
                    Vector4 floorColor = floorSelected ? Globals.GL_Color_Wall_Selected : mColor;
                    RenderAppModel.TriggerZoneBoxViewer__Top__Floor(tz, topColor, floorColor);
                }

                if (wall30Selected || wall01Selected || wall12Selected || wall23Selected)
                {
                    Vector4 wall30color = wall30Selected ? Globals.GL_Color_Wall_Selected : mColor;
                    Vector4 wall01color = wall01Selected ? Globals.GL_Color_Wall_Selected : mColor;
                    Vector4 wall12color = wall12Selected ? Globals.GL_Color_Wall_Selected : mColor;
                    Vector4 wall23color = wall23Selected ? Globals.GL_Color_Wall_Selected : mColor;

                    RenderAppModel.TriggerZoneBoxViewer_AnySides(tz, wall01color, wall12color, wall23color, wall30color);
                }
                else
                {
                    RenderAppModel.TriggerZoneBoxViewer_NoBase(tz, mColor);
                }
            }
            else
            {
                if (Globals.RenderTriggerZoneBases)
                {
                    RenderAppModel.TriggerZoneBoxViewer(tz, mColor);
                }
                else
                {
                    RenderAppModel.TriggerZoneBoxViewer_NoBase(tz, mColor);
                }
            }
        }

        private static void Render_Any_TriggerZone_BoxMode_Category02(ushort Internal_ID, int HashcodeID, GroupType groupType, BaseTriggerZoneMethodsForGL MethodsForGL, Vector4 mColor)
        {
            Matrix4 tz = MethodsForGL.GetTriggerZoneMatrix4(Internal_ID);

            if (Globals.RenderTriggerZoneBases)
            {
                bool topSelected = SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(HashcodeID) && SceneManager.SelectedTreeView.SelectedNodes[HashcodeID].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_TOP);
                bool floorSelected = SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(HashcodeID) && SceneManager.SelectedTreeView.SelectedNodes[HashcodeID].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_FLOOR);
                if (topSelected | floorSelected)
                {
                    Vector4 topColor = topSelected ? Globals.GL_Color_Wall_Selected : mColor;
                    Vector4 floorColor = floorSelected ? Globals.GL_Color_Wall_Selected : mColor;

                    RenderAppModel.TriggerZoneCylinderViewer__Top__Floor(tz, topColor, floorColor);
                    RenderAppModel.TriggerZoneCylinderViewer_NoBase(tz, mColor);
                }
                else
                {
                    RenderAppModel.TriggerZoneCylinderViewer(tz, mColor);
                }
            }
            else
            {
                RenderAppModel.TriggerZoneCylinderViewer_NoBase(tz, mColor);
            }
        }

        private static void Render_Any_TriggerZone_SelectMode_Category01(ushort Internal_ID, int HashcodeID, GroupType groupType, BaseTriggerZoneMethodsForGL MethodsForGL, Vector4 useColor)
        {
            Matrix4 tz = MethodsForGL.GetTriggerZoneMatrix4(Internal_ID);

            if (Globals.EnableTriggerZoneWallSelection)
            {
                float b0 = ((byte)Internal_ID) / 255f;
                float b1 = ((byte)(Internal_ID >> 8)) / 255f;

                if (Globals.RenderTriggerZoneBases)
                {
                    byte top = (byte)((((byte)groupType) & 0xF0) + (byte)SubObjType.__TRIGGERZONE_TOP);
                    byte floor = (byte)((((byte)groupType) & 0xF0) + (byte)SubObjType.__TRIGGERZONE_FLOOR);

                    Vector4 topColor = new Vector4(b0, b1, top / 255f, 1f);
                    Vector4 floorColor = new Vector4(b0, b1, floor / 255f, 1f);

                    RenderAppModel.TriggerZoneBoxSolid__Top__Floor(tz, topColor, floorColor);
                }

                byte wall01 = (byte)((((byte)groupType) & 0xF0) + (byte)SubObjType.__TRIGGERZONE_WALL_01);
                byte wall12 = (byte)((((byte)groupType) & 0xF0) + (byte)SubObjType.__TRIGGERZONE_WALL_12);
                byte wall23 = (byte)((((byte)groupType) & 0xF0) + (byte)SubObjType.__TRIGGERZONE_WALL_23);
                byte wall30 = (byte)((((byte)groupType) & 0xF0) + (byte)SubObjType.__TRIGGERZONE_WALL_30);

                Vector4 wall01color = new Vector4(b0, b1, wall01 / 255f, 1f);
                Vector4 wall12color = new Vector4(b0, b1, wall12 / 255f, 1f);
                Vector4 wall23color = new Vector4(b0, b1, wall23 / 255f, 1f);
                Vector4 wall30color = new Vector4(b0, b1, wall30 / 255f, 1f);

                RenderAppModel.TriggerZoneBoxSolid_AnySides(tz, wall01color, wall12color, wall23color, wall30color);
            }
            else
            {
                if (Globals.RenderTriggerZoneBases)
                {
                    RenderAppModel.TriggerZoneBoxSolid(tz, useColor);
                }
                else
                {
                    RenderAppModel.TriggerZoneBoxSolid_NoBase(tz, useColor);
                }
            }

        }

        private static void Render_Any_TriggerZone_SelectMode_Category02(ushort Internal_ID, int HashcodeID, GroupType groupType, BaseTriggerZoneMethodsForGL MethodsForGL, Vector4 useColor)
        {
            Matrix4 tz = MethodsForGL.GetTriggerZoneMatrix4(Internal_ID);

            if (Globals.RenderTriggerZoneBases)
            {
                if (Globals.EnableTriggerZoneWallSelection)
                {
                    byte top = (byte)((((byte)groupType) & 0xF0) + (byte)SubObjType.__TRIGGERZONE_TOP);
                    byte floor = (byte)((((byte)groupType) & 0xF0) + (byte)SubObjType.__TRIGGERZONE_FLOOR);
                    Vector4 topColor = new Vector4(((byte)Internal_ID) / 255f, ((byte)(Internal_ID >> 8)) / 255f, top / 255f, 1f);
                    Vector4 floorColor = new Vector4(((byte)Internal_ID) / 255f, ((byte)(Internal_ID >> 8)) / 255f, floor / 255f, 1f);
                    RenderAppModel.TriggerZoneCylinderSolid__Top__Floor(tz, topColor, floorColor);
                    RenderAppModel.TriggerZoneCylinderSolid_NoBase(tz, useColor);
                }
                else
                {
                    RenderAppModel.TriggerZoneCylinderSolid(tz, useColor);
                }
            }
            else
            {
                RenderAppModel.TriggerZoneCylinderSolid_NoBase(tz, useColor);
            }
        }


        private static void Render_Any_TriggerZone_With_Main_Select_Check(ushort Internal_ID, int HashcodeID, GroupType groupType, BaseTriggerZoneMethodsForGL MethodsForGL, RenderMode mode, Vector4 mColor) 
        {
            if (mode == RenderMode.BoxMode && SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(HashcodeID)
                    && SceneManager.SelectedTreeView.SelectedNodes[HashcodeID].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.MAIN_OBJ))
            {
                mColor = Globals.GL_ColorSelected;
            }
            else if (mode == RenderMode.BoxMode && SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(HashcodeID)
             && SceneManager.SelectedTreeView.SelectedNodes[HashcodeID].Obj.SubObjectType.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_POINT_PARTS))
            {
                mColor = Globals.GL_ColorSelectedAlt2;
            }

            Render_Any_TriggerZone(Internal_ID, HashcodeID, groupType, MethodsForGL, mode, mColor);
        }

        private static void Render_Any_TriggerZone(ushort Internal_ID, int HashcodeID, GroupType groupType, BaseTriggerZoneMethodsForGL MethodsForGL, RenderMode mode, Vector4 mColor)
        {
            Vector4 useColor = new Vector4(((byte)Internal_ID) / 255f, ((byte)(Internal_ID >> 8)) / 255f, (byte)groupType / 255f, 1f);

            TriggerZoneCategory currentTzCategory = MethodsForGL.GetZoneCategory(Internal_ID);

            if (mode == RenderMode.BoxMode)
            {
                if (currentTzCategory == TriggerZoneCategory.Category01)
                {
                    Render_Any_TriggerZone_BoxMode_Category01(Internal_ID, HashcodeID, groupType, MethodsForGL, mColor);
                }
                else if (currentTzCategory == TriggerZoneCategory.Category02)
                {
                    Render_Any_TriggerZone_BoxMode_Category02(Internal_ID, HashcodeID, groupType, MethodsForGL, mColor);
                }
            }
            else if (mode == RenderMode.SelectMode)
            {
                if (currentTzCategory == TriggerZoneCategory.Category01)
                {
                    Render_Any_TriggerZone_SelectMode_Category01(Internal_ID, HashcodeID, groupType, MethodsForGL, useColor);
                }
                else if (currentTzCategory == TriggerZoneCategory.Category02)
                {
                    Render_Any_TriggerZone_SelectMode_Category02(Internal_ID, HashcodeID, groupType, MethodsForGL, useColor);
                }
            }

        }

        private static void Render_Any_TriggerZone_Points(ushort Internal_ID, int Hashcode_ID, GroupType groupType, BaseTriggerZoneMethodsForGL MethodsForGL, RenderMode mode)
        {
            if (!Globals.RenderTriggerZonePoints) { return; }

            Matrix4 tz = MethodsForGL.GetTriggerZoneMatrix4(Internal_ID);

            Vector3 P0 = new Vector3(tz.Row0.X, tz.Row0.Y, tz.Row0.Z);
            Vector3 P1 = new Vector3(tz.Row1.X, tz.Row0.Y, tz.Row1.Z);
            Vector3 P2 = new Vector3(tz.Row2.X, tz.Row0.Y, tz.Row2.Z);
            Vector3 P3 = new Vector3(tz.Row3.X, tz.Row0.Y, tz.Row3.Z);

            var category = MethodsForGL.GetZoneCategory(Internal_ID);

            if (mode == RenderMode.SelectMode)
            {
                float b0 = ((byte)Internal_ID) / 255f;
                float b1 = ((byte)(Internal_ID >> 8)) / 255f;

                if (category == TriggerZoneCategory.Category02)
                {
                    byte groupTypeCylinder = (byte)((((byte)groupType) & 0xF0) + (byte)SubObjType.MAIN_OBJ);
                    Vector4 useColorCylinder = new Vector4(b0, b1, groupTypeCylinder / 255f, 1f);
                    RenderAppModel.RenderPointBoxSolid(P0, useColorCylinder);
                }

                // somente para trigger zone tipo box
                else if (category == TriggerZoneCategory.Category01)
                {
                    // P0
                    byte groupTypeP0 = (byte)((((byte)groupType) & 0xF0) + (byte)SubObjType.__TRIGGERZONE_CORNER_0);
                    Vector4 useColorP0 = new Vector4(b0, b1, groupTypeP0 / 255f, 1f);
                    RenderAppModel.RenderPointBoxSolid(P0, useColorP0);

                    //P1
                    byte groupTypeP1 = (byte)((((byte)groupType) & 0xF0) + (byte)SubObjType.__TRIGGERZONE_CORNER_1);
                    Vector4 useColorP1 = new Vector4(b0, b1, groupTypeP1 / 255f, 1f);
                    RenderAppModel.RenderPointBoxSolid(P1, useColorP1);

                    //P2
                    byte groupTypeP2 = (byte)((((byte)groupType) & 0xF0) + (byte)SubObjType.__TRIGGERZONE_CORNER_2);
                    Vector4 useColorP2 = new Vector4(b0, b1, groupTypeP2 / 255f, 1f);
                    RenderAppModel.RenderPointBoxSolid(P2, useColorP2);

                    //P3
                    byte groupTypeP3 = (byte)((((byte)groupType) & 0xF0) + (byte)SubObjType.__TRIGGERZONE_CORNER_3);
                    Vector4 useColorP3 = new Vector4(b0, b1, groupTypeP3 / 255f, 1f);
                    RenderAppModel.RenderPointBoxSolid(P3, useColorP3);
                }
            }
            else if (mode == RenderMode.BoxMode)
            {
                if (category == TriggerZoneCategory.Category02)
                {
                    Vector4 pColor = Globals.GL_Color_Point_Any;
                    Vector4 pColor2 = Globals.GL_Color_Point_Any2;

                    if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(Hashcode_ID)
                     && SceneManager.SelectedTreeView.SelectedNodes[Hashcode_ID].Obj.SubObjectType.HasAtLeastOneFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_0 | SelectedSubObjType.MAIN_OBJ))
                    {
                        pColor = Globals.GL_Color_Point_Selected;
                        pColor2 = Globals.GL_Color_Point_Selected2;
                    }

                    RenderAppModel.RenderPointBoxViewer(P0, pColor, pColor2);
                }

                else if (category == TriggerZoneCategory.Category01)
                {
                    // escopo P0
                    {
                        Vector4 pColor = Globals.GL_Color_Point_Any;
                        Vector4 pColor2 = Globals.GL_Color_Point_Any2;

                        if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(Hashcode_ID)
                         && SceneManager.SelectedTreeView.SelectedNodes[Hashcode_ID].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_0))
                        {
                            pColor = Globals.GL_Color_Point_Selected;
                            pColor2 = Globals.GL_Color_Point_Selected2;
                        }

                        RenderAppModel.RenderPointBoxViewer(P0, pColor, pColor2);
                    }

                    // escopo P1
                    {
                        Vector4 pColor = Globals.GL_Color_Point_Any;
                        Vector4 pColor2 = Globals.GL_Color_Point_Any2;

                        if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(Hashcode_ID)
                         && SceneManager.SelectedTreeView.SelectedNodes[Hashcode_ID].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_1))
                        {
                            pColor = Globals.GL_Color_Point_Selected;
                            pColor2 = Globals.GL_Color_Point_Selected2;
                        }

                        RenderAppModel.RenderPointBoxViewer(P1, pColor, pColor2);
                    }

                    // escopo P2
                    {
                        Vector4 pColor = Globals.GL_Color_Point_Any;
                        Vector4 pColor2 = Globals.GL_Color_Point_Any2;

                        if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(Hashcode_ID)
                         && SceneManager.SelectedTreeView.SelectedNodes[Hashcode_ID].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_2))
                        {
                            pColor = Globals.GL_Color_Point_Selected;
                            pColor2 = Globals.GL_Color_Point_Selected2;
                        }

                        RenderAppModel.RenderPointBoxViewer(P2, pColor, pColor2);
                    }

                    // escopo P3
                    {
                        Vector4 pColor = Globals.GL_Color_Point_Any;
                        Vector4 pColor2 = Globals.GL_Color_Point_Any2;

                        if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(Hashcode_ID)
                         && SceneManager.SelectedTreeView.SelectedNodes[Hashcode_ID].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_3))
                        {
                            pColor = Globals.GL_Color_Point_Selected;
                            pColor2 = Globals.GL_Color_Point_Selected2;
                        }

                        RenderAppModel.RenderPointBoxViewer(P3, pColor, pColor2);
                    }
                }
            }

        }

        private static void Render_Any_TriggerZoneBoxTransparentSolid(ushort Internal_ID, int HashcodeID, BaseTriggerZoneMethodsForGL MethodsForGL, Vector4 frontColor)
        {
            Matrix4 tz = MethodsForGL.GetTriggerZoneMatrix4(Internal_ID);

            Vector4 backColor = TriggerZoneGetBackColor(frontColor);

            bool wall01Selected = SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(HashcodeID) && SceneManager.SelectedTreeView.SelectedNodes[HashcodeID].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_01);
            bool wall12Selected = SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(HashcodeID) && SceneManager.SelectedTreeView.SelectedNodes[HashcodeID].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_12);
            bool wall23Selected = SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(HashcodeID) && SceneManager.SelectedTreeView.SelectedNodes[HashcodeID].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_23);
            bool wall30Selected = SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(HashcodeID) && SceneManager.SelectedTreeView.SelectedNodes[HashcodeID].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_30);
            bool topSelected = SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(HashcodeID) && SceneManager.SelectedTreeView.SelectedNodes[HashcodeID].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_TOP);
            bool floorSelected = SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(HashcodeID) && SceneManager.SelectedTreeView.SelectedNodes[HashcodeID].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_FLOOR);

            if (wall30Selected || wall01Selected || wall12Selected || wall23Selected || topSelected || floorSelected)
            {
                bool useSides = (wall30Selected || wall01Selected || wall12Selected || wall23Selected) == false;

                Vector4 topColor = topSelected ? Globals.GL_Color_Wall_Selected : frontColor;
                Vector4 floorColor = floorSelected ? Globals.GL_Color_Wall_Selected : frontColor;
                Vector4 wall01color = wall01Selected ? Globals.GL_Color_Wall_Selected : frontColor;
                Vector4 wall12color = wall12Selected ? Globals.GL_Color_Wall_Selected : frontColor;
                Vector4 wall23color = wall23Selected ? Globals.GL_Color_Wall_Selected : frontColor;
                Vector4 wall30color = wall30Selected ? Globals.GL_Color_Wall_Selected : frontColor;

                topColor.W = TriggerZoneTransparentLevel;
                floorColor.W = TriggerZoneTransparentLevel;
                wall30color.W = TriggerZoneTransparentLevel;
                wall01color.W = TriggerZoneTransparentLevel;
                wall12color.W = TriggerZoneTransparentLevel;
                wall23color.W = TriggerZoneTransparentLevel;

                Vector4 topColorBack = TriggerZoneGetBackColor(topColor);
                Vector4 floorColorBack = TriggerZoneGetBackColor(floorColor);
                Vector4 wall01colorBack = TriggerZoneGetBackColor(wall01color);
                Vector4 wall12colorBack = TriggerZoneGetBackColor(wall12color);
                Vector4 wall23colorBack = TriggerZoneGetBackColor(wall23color);
                Vector4 wall30colorBack = TriggerZoneGetBackColor(wall30color);

                RenderAppModel.TriggerZoneBoxTransparentSolid_Advanced(tz, Globals.RenderTriggerZoneBases, useSides
                    , frontColor, backColor
                    , topColor, topColorBack
                    , wall01color, wall01colorBack
                    , wall12color, wall12colorBack
                    , wall23color, wall23colorBack
                    , wall30color, wall30colorBack
                    , floorColor, floorColorBack);
            }
            else
            {
                if (Globals.RenderTriggerZoneBases)
                {
                    RenderAppModel.TriggerZoneBoxTransparentSolid(tz, frontColor, backColor);
                }
                else
                {
                    RenderAppModel.TriggerZoneBoxTransparentSolid_NoBase(tz, frontColor, backColor);
                }
            }
        }

        private static void Render_Any_TriggerZoneCylinderTransparentSolid(ushort Internal_ID, int HashcodeID, BaseTriggerZoneMethodsForGL MethodsForGL, Vector4 frontColor)
        {
            Matrix4 tz = MethodsForGL.GetTriggerZoneMatrix4(Internal_ID);

            Vector4 backColor = TriggerZoneGetBackColor(frontColor);
            if (Globals.RenderTriggerZoneBases)
            {
                bool topSelected = SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(HashcodeID) && SceneManager.SelectedTreeView.SelectedNodes[HashcodeID].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_TOP);
                bool floorSelected = SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(HashcodeID) && SceneManager.SelectedTreeView.SelectedNodes[HashcodeID].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_FLOOR);
                if (topSelected | floorSelected)
                {
                    Vector4 topColor = topSelected ? Globals.GL_Color_Wall_Selected : frontColor;
                    Vector4 floorColor = floorSelected ? Globals.GL_Color_Wall_Selected : frontColor;

                    topColor.W = TriggerZoneTransparentLevel;
                    floorColor.W = TriggerZoneTransparentLevel;
                    Vector4 topColorBack = TriggerZoneGetBackColor(topColor);
                    Vector4 floorColorBack = TriggerZoneGetBackColor(floorColor);

                    RenderAppModel.TriggerZoneCylinderTransparentSolid__Top__Floor(tz, frontColor, backColor, floorColor, floorColorBack, topColor, topColorBack);
                }
                else
                {
                    RenderAppModel.TriggerZoneCylinderTransparentSolid(tz, frontColor, backColor);
                }
            }
            else
            {
                RenderAppModel.TriggerZoneCylinderTransparentSolid_NoBase(tz, frontColor, backColor);
            }
        }

        private static Vector4 TriggerZoneGetBackColor(Vector4 frontColor)
        {
            Vector4 backColor = new Vector4(frontColor.X - 0.4f, frontColor.Y - 0.4f, frontColor.Z - 0.4f, 0.4f);
            backColor.X = backColor.X < 0 ? 0 : backColor.X;
            backColor.Y = backColor.Y < 0 ? 0 : backColor.Y;
            backColor.Z = backColor.Z < 0 ? 0 : backColor.Z;
            return backColor;
        }

        private const float TriggerZoneTransparentLevel = 0.2f;

        private enum RenderMode : byte
        {
            SelectMode,
            BoxMode,
            ModelMode
        }

        private static void RenderFileCAM_TriggerZone(RenderMode mode)
        {
            if (Globals.RenderFileCAM && Globals.RenderCamTriggerZone)
            {
                foreach (ItemNode item in SceneManager.SelectedProject.MyCAM.NodeCAM_Table2.Items)
                {
                    ushort ID = item.ObjLineRef;
                    ushort vecOnfsetID = SceneManager.SelectedProject.MyCAM.NodeCAM_Table2.MethodsForGL.GetVecOnfsetID(ID);

                    Vector4 mColor = Globals.GL_ColorCAM_TriggerZone;
                    if (mode == RenderMode.BoxMode && SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode()))
                    {
                        mColor = Globals.GL_ColorSelected;
                    }

                    for (int i = 0; i < SceneManager.SelectedProject.MyCAM.NodeCAM_Table2.MethodsForGL.VerticesCount(ID); i++)
                    {
                        // render wall

                        var wall = SceneManager.SelectedProject.MyCAM.NodeCAM_Table2.MethodsForGL.WallPositionGL(ID, i);

                        if (mode == RenderMode.SelectMode)
                        {
                            Vector4 useColor = new Vector4(((byte)ID) / 255f, ((byte)(ID >> 8)) / 255f, ((byte)GroupType.CAM_Table2) / 255f, 1f);

                            if (Globals.RenderCamZonePoints)
                            {
                                ushort PointID = SceneManager.SelectedProject.MyCAM.NodeCAM_TriggerZonePoints.MethodsForGL.GetPointInternalID(vecOnfsetID, i);
                                Vector4 usePColor = new Vector4(((byte)PointID) / 255f, ((byte)(PointID >> 8)) / 255f, ((byte)GroupType.CAM_TRIGGERZONE_WALL) / 255f, 1f);

                                var wallDown = SceneManager.SelectedProject.MyCAM.NodeCAM_Table2.MethodsForGL.WallDownPartGL(ID, i);
                                RenderAppModel.RenderFlatWallSolid(wallDown.max, wallDown.min, usePColor);

                                var wallUp = SceneManager.SelectedProject.MyCAM.NodeCAM_Table2.MethodsForGL.WallUpPartGL(ID, i);
                                RenderAppModel.RenderFlatWallSolid(wallUp.max, wallUp.min, useColor);
                            }
                            else
                            {
                                RenderAppModel.RenderFlatWallSolid(wall.max, wall.min, useColor);
                            }

                        }
                        else if (mode == RenderMode.BoxMode)
                        {
                            int PointNodeHashCodeID = SceneManager.SelectedProject.MyCAM.NodeCAM_TriggerZonePoints.MethodsForGL.GetPointNodeHashCodeID(vecOnfsetID, i);

                            Vector4 pColor = mColor;
                            if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(PointNodeHashCodeID)
                             && SceneManager.SelectedTreeView.SelectedNodes[PointNodeHashCodeID].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.__SECOND_OBJ))
                            {
                                pColor = Globals.GL_ColorCAM_Wall_Selected;
                            }
                            RenderAppModel.RenderFlatWallViewer(wall.max, wall.min, pColor);
                        }

                    }


                }
            }
        }

        private static void RenderFileCAM_TZ_Points(RenderMode mode) 
        {
            if (Globals.RenderFileCAM && Globals.RenderCamTriggerZone)
            {
                foreach (ItemNode item in SceneManager.SelectedProject.MyCAM.NodeCAM_TriggerZonePoints.Items)
                {
                    ushort PointID = item.ObjLineRef;

                    // render points
                    if (Globals.RenderCamZonePoints)
                    {
                        Vector3 pos = SceneManager.SelectedProject.MyCAM.NodeCAM_TriggerZonePoints.MethodsForGL.GetPointPositionGL(PointID);

                        if (mode == RenderMode.SelectMode)
                        {
                            Vector4 useColor = new Vector4(((byte)PointID) / 255f, ((byte)(PointID >> 8)) / 255f, ((byte)GroupType.CAM_TRIGGERZONE_POINT) / 255f, 1f);
                            RenderAppModel.RenderPointBoxSolid(pos, useColor);
                        }
                        else if (mode == RenderMode.BoxMode)
                        {
                            Vector4 pColor = Globals.GL_ColorCAM_Point;
                            Vector4 pColor2 = Globals.GL_ColorCAM_Point2;

                            if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode())
                             && SceneManager.SelectedTreeView.SelectedNodes[item.GetHashCode()].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.MAIN_OBJ))
                            {
                                pColor = Globals.GL_Color_Point_Selected;
                                pColor2 = Globals.GL_Color_Point_Selected2;
                            }

                            RenderAppModel.RenderPointBoxViewer(pos, pColor, pColor2);
                        }
                    }

                }

            }

        }

        private static void RenderFileCAM_PosTriggerZoneBox()
        {
            if (SceneManager.SelectedProject != null && Globals.RenderFileCAM && Globals.RenderCamTriggerZone)
            {
                foreach (ItemNode item in SceneManager.SelectedProject.MyCAM.NodeCAM_Table2.Items)
                {
                    ushort ID = item.ObjLineRef;
                    ushort vecOnfsetID = SceneManager.SelectedProject.MyCAM.NodeCAM_Table2.MethodsForGL.GetVecOnfsetID(ID);
                    Vector4 mColor = Globals.GL_ColorCAM_TriggerZone;
                    if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode()))
                    {
                        mColor = Globals.GL_ColorSelected;
                    }

                    for (int i = 0; i < SceneManager.SelectedProject.MyCAM.NodeCAM_Table2.MethodsForGL.VerticesCount(ID); i++)
                    {
                        int PointNodeHashCodeID = SceneManager.SelectedProject.MyCAM.NodeCAM_TriggerZonePoints.MethodsForGL.GetPointNodeHashCodeID(vecOnfsetID, i);

                        var wall = SceneManager.SelectedProject.MyCAM.NodeCAM_Table2.MethodsForGL.WallPositionGL(ID, i);

                        Vector4 frontColor = mColor;
                        if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(PointNodeHashCodeID)
                         && SceneManager.SelectedTreeView.SelectedNodes[PointNodeHashCodeID].Obj.SubObjectType.HasFlagFast(SelectedSubObjType.__SECOND_OBJ))
                        {
                            frontColor = Globals.GL_ColorCAM_Wall_Selected;
                        }

                        frontColor.W = TriggerZoneTransparentLevel;
                        Vector4 backColor = TriggerZoneGetBackColor(frontColor);

                        RenderAppModel.RenderFlatWallTransparentSolid(wall.max, wall.min, frontColor, backColor);
                    }
                }
            }
        }

        private static void RenderFileCAM_CAMERA_OBJ(RenderMode mode)
        {
            // OS OBJETOS DE CAMERA, PODEM SER RELATIVO AO PERSONAGEM OU ABSOLUTO AO CENARIO, DEPENDE DO TIPO

            if (Globals.RenderFileCAM && Globals.RenderCamCameraObj)
            {
                //CanRenderPyramid -> Pyramid
                foreach (var item in CAM_Camera_OBJ_Cache_List)
                {
                    ushort ID = item.InternalID;
                    if (CAM_CheckIfThisCameraCanBeRendered(ID) && item.Cont.CanRenderPyramid)
                    {
                        if (mode == RenderMode.BoxMode)
                        {
                            RenderAppModel.RenderCamPyiramid_Barry(item.Cont.Pyramid, item.mColorPyramidBase);
                        }
                        else if (mode == RenderMode.SelectMode)
                        {
                            Vector4 useColor = new Vector4(((byte)ID) / 255f, ((byte)(ID >> 8)) / 255f, ((byte)GroupType.CAM_CAMERA_OBJECT) / 255f, 1f);
                            RenderAppModel.RenderCamPyiramid_Solid(item.Cont.Pyramid, useColor);
                        }
                    }
                }

                //CanRenderPyramid -> Tritop
                foreach (var item in CAM_Camera_OBJ_Cache_List)
                {
                    ushort ID = item.InternalID;
                    if (CAM_CheckIfThisCameraCanBeRendered(ID) && item.Cont.CanRenderPyramid)
                    {
                        if (mode == RenderMode.BoxMode)
                        {
                            RenderAppModel.RenderCamTriangle_Barry(item.Cont.Tritop, item.mColorPyramidTop);
                        }
                        else if (mode == RenderMode.SelectMode)
                        {
                            Vector4 useColor = new Vector4(((byte)ID) / 255f, ((byte)(ID >> 8)) / 255f, ((byte)GroupType.CAM_CAMERA_OBJECT) / 255f, 1f);
                            RenderAppModel.RenderCamTriangle_Solid(item.Cont.Tritop, useColor);
                        }
                    }
                }

                //RenderPointBoxPlus
                foreach (var item in CAM_Camera_OBJ_Cache_List) 
                {
                    ushort ID = item.InternalID;
                    if (CAM_CheckIfThisCameraCanBeRendered(ID)) 
                    {
                        if (item.Cont.CanRenderPyramid)
                        {
                            if (mode == RenderMode.BoxMode)
                            {
                                Vector4 mColor_Point = Globals.GL_ColorCAM_Point;
                                Vector4 mColor_Point2 = Globals.GL_ColorCAM_Point2;
                                Vector4 mColor_PosBox = Globals.GL_ColorCAM_PosBox;

                                if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.Table3EntryHashtableID))
                                {
                                    mColor_Point = Globals.GL_Color_Point_Selected;
                                    mColor_Point2 = Globals.GL_Color_Point_Selected2;
                                    mColor_PosBox = Globals.GL_ColorSelectedAlt;
                                }

                                if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.NodeHashCode))
                                {
                                    mColor_Point = Globals.GL_Color_Point_Selected;
                                    mColor_Point2 = Globals.GL_Color_Point_Selected2;
                                    mColor_PosBox = Globals.GL_ColorSelectedAlt;
                                }

                                int PositionHashtableID = (int)(((uint)GroupType.CAM_SUB_OBJECT * 0x10000) + item.Cont.positionID);
                                if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(PositionHashtableID))
                                {
                                    mColor_Point = Globals.GL_Color_Point_Selected;
                                    mColor_Point2 = Globals.GL_Color_Point_Selected2;
                                    mColor_PosBox = Globals.GL_ColorSelected;
                                }

                                RenderAppModel.RenderPointBoxPlusViewer(item.Cont.PosPointMatrix, mColor_Point, mColor_Point2);
                                RenderAppModel.RenderPointBoxPlusViewer(item.Cont.PosBoxMatrix, Vector4.Zero, mColor_PosBox);
                            }
                            else if (mode == RenderMode.SelectMode)
                            {
                                Vector4 useColorPos = new Vector4(((byte)item.Cont.positionID) / 255f, ((byte)(item.Cont.positionID >> 8)) / 255f, (byte)GroupType.CAM_SUB_OBJECT / 255f, 1f);
                                RenderAppModel.RenderPointBoxPlusSolid(item.Cont.PosBoxMatrix, useColorPos);
                            }
                        }

                        if (item.Cont.targetID != 0)
                        {
                            if (mode == RenderMode.BoxMode)
                            {
                                Vector4 mColor_Point = Globals.GL_ColorCAM_Point;
                                Vector4 mColor_Point2 = Globals.GL_ColorCAM_Point2;
                                Vector4 mColor_TargetBox = Globals.GL_ColorCAM_TargetBox;

                                if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.Table3EntryHashtableID))
                                {
                                    mColor_Point = Globals.GL_Color_Point_Selected;
                                    mColor_Point2 = Globals.GL_Color_Point_Selected2;
                                    mColor_TargetBox = Globals.GL_ColorSelectedAlt;
                                }

                                int TargetHashtableID = (int)(((uint)GroupType.CAM_SUB_OBJECT * 0x10000) + item.Cont.targetID);
                                if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(TargetHashtableID))
                                {
                                    mColor_Point = Globals.GL_Color_Point_Selected;
                                    mColor_Point2 = Globals.GL_Color_Point_Selected2;
                                    mColor_TargetBox = Globals.GL_ColorSelected;
                                }

                                RenderAppModel.RenderPointBoxPlusViewer(item.Cont.TargetPointMatrix, mColor_Point, mColor_Point2);
                                RenderAppModel.RenderPointBoxPlusViewer(item.Cont.TargetBoxMatrix, Vector4.Zero, mColor_TargetBox);
                            }
                            else if (mode == RenderMode.SelectMode)
                            {
                                Vector4 useColorTarget = new Vector4(((byte)item.Cont.targetID) / 255f, ((byte)(item.Cont.targetID >> 8)) / 255f, (byte)GroupType.CAM_SUB_OBJECT / 255f, 1f);
                                RenderAppModel.RenderPointBoxPlusSolid(item.Cont.TargetBoxMatrix, useColorTarget);
                            }
                        }
                    }
                }

                //RenderCamPosToTargetRep
                if (mode == RenderMode.BoxMode && Globals.RenderCamPosToTargetRep)
                {
                    foreach (var item in CAM_Camera_OBJ_Cache_List)
                    {
                        ushort ID = item.InternalID;
                        if (CAM_CheckIfThisCameraCanBeRendered(ID) && item.Cont.CanRenderPyramid && item.Cont.CanRenderThinBoxLine && item.Cont.targetID != 0)
                        {
                            RenderAppModel.RenderThinBoxLine(item.Cont.ThinBoxLineP1, item.Cont.ThinBoxLineT2, Globals.GL_ColorCAM_Line);
                        }
                    }
                }

            }

        }

        private static readonly List<CAM_Camera_OBJ_Cache> CAM_Camera_OBJ_Cache_List = [];

        private static void Init_CAM_Camera_OBJ_Cache_To_Render() 
        {
            if (SceneManager.SelectedProject != null && Globals.RenderFileCAM && Globals.RenderCamCameraObj)
            {
                // arruma tamanho da listagem.
                if (CAM_Camera_OBJ_Cache_List.Count != SceneManager.SelectedProject.MyCAM.NodeCAM_Camera_Objects.Items.Count)
                {
                    if (CAM_Camera_OBJ_Cache_List.Count < SceneManager.SelectedProject.MyCAM.NodeCAM_Camera_Objects.Items.Count)
                    {
                        int dif = SceneManager.SelectedProject.MyCAM.NodeCAM_Camera_Objects.Items.Count - CAM_Camera_OBJ_Cache_List.Count;

                        for (int i = 0; i < dif; i++)
                        {
                            CAM_Camera_OBJ_Cache cache = new CAM_Camera_OBJ_Cache();
                            CAM_Camera_OBJ_Cache_List.Add(cache);
                        }
                    }
                    else if (CAM_Camera_OBJ_Cache_List.Count > SceneManager.SelectedProject.MyCAM.NodeCAM_Camera_Objects.Items.Count)
                    {
                        int dif = CAM_Camera_OBJ_Cache_List.Count - SceneManager.SelectedProject.MyCAM.NodeCAM_Camera_Objects.Items.Count;
                        CAM_Camera_OBJ_Cache_List.RemoveRange(0, dif);
                    }
                }

                // atualiza a lista
                for (int i = 0; i < SceneManager.SelectedProject.MyCAM.NodeCAM_Camera_Objects.Items.Count; i++)
                {
                    var InternalID = SceneManager.SelectedProject.MyCAM.NodeCAM_Camera_Objects.Items[i].ObjLineRef;
                    var NodeHashCode = SceneManager.SelectedProject.MyCAM.NodeCAM_Camera_Objects.Items[i].GetHashCode();

                    var Cam_Obj_Data_Rep = SceneManager.SelectedProject.MyCAM.NodeCAM_Camera_Objects.MethodsForGL.GetCameraFullRepToGL(InternalID);
                    int Table3EntryHashtableID = SceneManager.SelectedProject.MyCAM.NodeCAM_Camera_Objects.MethodsForGL.ReturnTable3EntryHashtableID(InternalID);

                    Vector4 mColorPyramidBase = Globals.GL_ColorCAM_PyramidBase;
                    Vector4 mColorPyramidTop = Globals.GL_ColorCAM_PyramidTop;

                    if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(Table3EntryHashtableID))
                    {
                        mColorPyramidBase = Globals.GL_ColorSelectedAlt;
                        mColorPyramidTop = Globals.GL_ColorSelectedAlt;
                    }

                    if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(NodeHashCode))
                    {
                        mColorPyramidBase = Globals.GL_ColorSelected;
                        mColorPyramidTop = Globals.GL_ColorSelected;
                    }

                    CAM_Camera_OBJ_Cache_List[i] = new CAM_Camera_OBJ_Cache(InternalID, NodeHashCode, Table3EntryHashtableID, Cam_Obj_Data_Rep, mColorPyramidBase, mColorPyramidTop);
                }

            }
        }

        private readonly struct CAM_Camera_OBJ_Cache(ushort internalID, int nodeHashCode, int table3EntryHashtableID, CAM_OBJ_DATA_REP cont, Vector4 mColorPyramidBase, Vector4 mColorPyramidTop)
        {
            public readonly ushort InternalID = internalID;
            public readonly int NodeHashCode = nodeHashCode;
            public readonly int Table3EntryHashtableID = table3EntryHashtableID;
            public readonly CAM_OBJ_DATA_REP Cont = cont;
            public readonly Vector4 mColorPyramidBase = mColorPyramidBase;
            public readonly Vector4 mColorPyramidTop = mColorPyramidTop;
        }


        private static bool CAM_CheckIfThisCameraCanBeRendered(ushort ID)
        {
            if (Globals.CAM_TABLE3_ShowOnlySelectedGroup == false
                      || (Globals.CAM_TABLE3_ShowOnlySelectedGroup && Globals.CAM_TABLE3_SelectedGroup_ByIndex
                      == SceneManager.SelectedProject.MyCAM.NodeCAM_Camera_Objects.MethodsForGL.ReturnTable3IndexID(ID)))
            {
                if (Globals.CAM_TABLE3_ShowOnlySelectedOrderID == false
                    || (Globals.CAM_TABLE3_ShowOnlySelectedOrderID && Globals.CAM_TABLE3_SelectedOrderID ==
                    SceneManager.SelectedProject.MyCAM.NodeCAM_Camera_Objects.MethodsForGL.ReturnCamObjectIndexOrderID(ID)))
                {
                    return true;
                }
            }

            return false;
        }

        private static void RenderFileCAM_CAMERA_OBJ_TRANSPARENTSOLID()
        {
            if (SceneManager.SelectedProject != null && Globals.RenderFileCAM && Globals.RenderCamCameraObj)
            {
                foreach (var item in CAM_Camera_OBJ_Cache_List)
                {
                    ushort ID = item.InternalID;
                    if (CAM_CheckIfThisCameraCanBeRendered(ID) && item.Cont.CanRenderPyramid)
                    {
                        Vector4 mColorPyramidBase = item.mColorPyramidBase;
                        mColorPyramidBase.W = TriggerZoneTransparentLevel;
                        RenderAppModel.RenderCamObjTransparentSolid_Step1(item.Cont.Pyramid, mColorPyramidBase);
                    }
                }

                foreach (var item in CAM_Camera_OBJ_Cache_List)
                {
                    ushort ID = item.InternalID;
                    if (CAM_CheckIfThisCameraCanBeRendered(ID) && item.Cont.CanRenderPyramid)
                    {
                        Vector4 mColorPyramidTop = item.mColorPyramidTop;
                        mColorPyramidTop.W = TriggerZoneTransparentLevel;
                        RenderAppModel.RenderCamObjTransparentSolid_Step2(item.Cont.Tritop, mColorPyramidTop);
                    }
                }
            }

        }

        private static void RenderFileCAM_CAMERA_SUB_PART(RenderMode mode)
        {
            if (Globals.RenderFileCAM && Globals.RenderCamCameraObj)
            {
                foreach (ItemNode item in SceneManager.SelectedProject.MyCAM.NodeCAM_Sub_Objects.Items)
                {
                    ushort ID = item.ObjLineRef;

                    if (SceneManager.SelectedProject.MyCAM.NodeCAM_Sub_Objects.MethodsForGL.GetHasPosToGL(ID))
                    {
                        var pos = SceneManager.SelectedProject.MyCAM.NodeCAM_Sub_Objects.MethodsForGL.GetSubObjPosToGL(ID);

                        OtkMatrix4 posMatrix4 = OtkMatrix4.CreateScale(0.06f) * OtkMatrix4.CreateTranslation(pos);

                        if (mode == RenderMode.BoxMode)
                        {
                            Vector4 innerColor = Globals.GL_Color_Point_Any;
                            Vector4 mColor = Globals.GL_Color_Point_Any;
                            CamSubPartOnfsetID camPartOnfsetType = SceneManager.SelectedProject.MyCAM.NodeCAM_Sub_Objects.MethodsForGL.GetCamSubPartOnfsetID(ID);
                            if (camPartOnfsetType == CamSubPartOnfsetID.CamPos)
                            {
                                innerColor = Globals.GL_ColorCAM_PosBox;
                            }
                            else if (camPartOnfsetType == CamSubPartOnfsetID.Target)
                            {
                                innerColor = Globals.GL_ColorCAM_TargetBox;
                            }

                            if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(item.GetHashCode()))
                            {
                                mColor = Globals.GL_Color_Point_Selected2;
                                innerColor = Globals.GL_Color_Point_Selected;
                            }

                            RenderAppModel.RenderPointBoxPlusViewer(posMatrix4, innerColor, mColor);
                        }
                        else if (mode == RenderMode.SelectMode)
                        {
                            Vector4 useColorTarget = new Vector4(((byte)ID) / 255f, ((byte)(ID >> 8)) / 255f, (byte)GroupType.CAM_SUB_OBJECT / 255f, 1f);

                            RenderAppModel.RenderPointBoxPlusSolid(posMatrix4, useColorTarget);
                        }
                    }

                }



            }
        
        }

    }
}

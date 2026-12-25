using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using Re4QuadShaders;
using System;

namespace NsTheRender
{
    public static class RenderAppModel
    {
        private static readonly Vector3 boundOff = new Vector3(1f, 1f, 1f);

        private static void Enable_Blend_And_Enable_CullFace_PolygonMode_Fill()
        {
            GL.Enable(EnableCap.Blend);
            GL.BlendFuncSeparate(
            BlendingFactorSrc.SrcAlpha,
            BlendingFactorDest.OneMinusSrcAlpha,
            BlendingFactorSrc.One,
            BlendingFactorDest.OneMinusSrcAlpha
            );

            GL.Enable(EnableCap.CullFace);
            GL.PolygonMode(TriangleFace.FrontAndBack, PolygonMode.Fill);
        }

        private static void Disable_CullFace_FrontAndBack_PolygonMode_Fill() 
        {
            GL.Disable(EnableCap.CullFace);
            GL.CullFace(TriangleFace.FrontAndBack);
            GL.PolygonMode(TriangleFace.FrontAndBack, PolygonMode.Fill);
        }

        private static void Enable_Blend_And_Disable_CullFace_PolygonMode_Fill()
        {
            GL.Enable(EnableCap.Blend);
            GL.BlendFuncSeparate(
            BlendingFactorSrc.SrcAlpha,
            BlendingFactorDest.OneMinusSrcAlpha,
            BlendingFactorSrc.One,
            BlendingFactorDest.OneMinusSrcAlpha
            );

            GL.Disable(EnableCap.CullFace);
            GL.CullFace(TriangleFace.FrontAndBack);
            GL.PolygonMode(TriangleFace.FrontAndBack, PolygonMode.Fill);
        }


        private static void BoundingBox_FULL(Vector3 max, Vector3 min, RspFix fix, Vector4 Color)
        {
            DataShader.Shader_BoundaryBox.Use();
            DataShader.Shader_BoundaryBox.SetMatrix4("RspFixRotation", fix.Rotation);
            DataShader.Shader_BoundaryBox.SetVector3("RspFixPosition", fix.Position);
            DataShader.Shader_BoundaryBox.SetVector4("mColor", Color);
            DataShader.Shader_BoundaryBox.SetVector3("MaxBoundary", max);
            DataShader.Shader_BoundaryBox.SetVector3("MinBoundary", min);
            DataShader.Model_CUBE_FULL.Render();
        }

        private static void BoundingBox_BARY(Vector3 max, Vector3 min, RspFix fix, Vector4 Color)
        {
            DataShader.Shader_BoundaryBox_BARY.Use();
            DataShader.Shader_BoundaryBox_BARY.SetMatrix4("RspFixRotation", fix.Rotation);
            DataShader.Shader_BoundaryBox_BARY.SetVector3("RspFixPosition", fix.Position);
            DataShader.Shader_BoundaryBox_BARY.SetVector4("mColor", Color);
            DataShader.Shader_BoundaryBox_BARY.SetVector3("MaxBoundary", max);
            DataShader.Shader_BoundaryBox_BARY.SetVector3("MinBoundary", min);
            DataShader.Model_CUBE_FULL_BARY.Render();
        }

        private static void BoundingBox_FULL(Vector3 max, Vector3 min, RspFix fixEntry, RspFix fixGroup, Vector4 Color)
        {
            DataShader.Shader_BoundaryBoxPlus.Use();
            DataShader.Shader_BoundaryBoxPlus.SetMatrix4("RspFix2Rotation", fixGroup.Rotation);
            DataShader.Shader_BoundaryBoxPlus.SetVector3("RspFix2Position", fixGroup.Position);
            DataShader.Shader_BoundaryBoxPlus.SetMatrix4("RspFixRotation", fixEntry.Rotation);
            DataShader.Shader_BoundaryBoxPlus.SetVector3("RspFixPosition", fixEntry.Position);
            DataShader.Shader_BoundaryBoxPlus.SetVector4("mColor", Color);
            DataShader.Shader_BoundaryBoxPlus.SetVector3("MaxBoundary", max);
            DataShader.Shader_BoundaryBoxPlus.SetVector3("MinBoundary", min);
            DataShader.Model_CUBE_FULL.Render();
        }

        private static void BoundingBox_BARY(Vector3 max, Vector3 min, RspFix fixEntry, RspFix fixGroup, Vector4 Color)
        {
            DataShader.Shader_BoundaryBoxPlus_BARY.Use();
            DataShader.Shader_BoundaryBoxPlus_BARY.SetMatrix4("RspFix2Rotation", fixGroup.Rotation);
            DataShader.Shader_BoundaryBoxPlus_BARY.SetVector3("RspFix2Position", fixGroup.Position);
            DataShader.Shader_BoundaryBoxPlus_BARY.SetMatrix4("RspFixRotation", fixEntry.Rotation);
            DataShader.Shader_BoundaryBoxPlus_BARY.SetVector3("RspFixPosition", fixEntry.Position);
            DataShader.Shader_BoundaryBoxPlus_BARY.SetVector4("mColor", Color);
            DataShader.Shader_BoundaryBoxPlus_BARY.SetVector3("MaxBoundary", max);
            DataShader.Shader_BoundaryBoxPlus_BARY.SetVector3("MinBoundary", min);
            DataShader.Model_CUBE_FULL_BARY.Render();
        }

        private static void BoundingBox(BoundingBoxLimit box, RspFix fix, Vector4 Color, Action<Vector3, Vector3, RspFix, Vector4> BoundingBox_Mode)
        {
            Vector3 boundOffFix = boundOff;
            Vector3 scale = fix.Scale;
            if (scale.X < 0) { boundOffFix.X *= -1; }
            if (scale.Y < 0) { boundOffFix.Y *= -1; }
            if (scale.Z < 0) { boundOffFix.Z *= -1; }

            Vector3 Max = box.UpperBoundary * scale + boundOffFix;
            Vector3 Min = box.LowerBoundary * scale - boundOffFix;

            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            BoundingBox_Mode(Max, Min, fix, Color);
        }

        private static void BoundingBox(BoundingBoxLimit box, RspFix fixEntry, RspFix fixGroup, Vector4 Color, Action<Vector3, Vector3, RspFix, RspFix, Vector4> BoundingBox_Mode)
        {
            Vector3 boundOffFix = boundOff;
            Vector3 scale = fixEntry.Scale * fixGroup.Scale;
            if (scale.X < 0) { boundOffFix.X *= -1; }
            if (scale.Y < 0) { boundOffFix.Y *= -1; }
            if (scale.Z < 0) { boundOffFix.Z *= -1; }

            Vector3 Max = box.UpperBoundary * scale + boundOffFix;
            Vector3 Min = box.LowerBoundary * scale - boundOffFix;

            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            BoundingBox_Mode(Max, Min, fixEntry, fixGroup, Color);
        }

        public static void BoundingBoxViewer(BoundingBoxLimit box, RspFix fix, Vector4 Color) 
        {
            BoundingBox(box, fix, Color, BoundingBox_BARY);
        }
        public static void BoundingBoxToSelect(BoundingBoxLimit box, RspFix fix, Vector4 Color)
        {
            BoundingBox(box, fix, Color, BoundingBox_FULL);
        }

        public static void BoundingBoxViewer(BoundingBoxLimit box, RspFix fixEntry, RspFix fixGroup, Vector4 Color)
        {
            BoundingBox(box, fixEntry, fixGroup, Color, BoundingBox_BARY);
        }
        public static void BoundingBoxToSelect(BoundingBoxLimit box, RspFix fixEntry, RspFix fixGroup, Vector4 Color)
        {
            BoundingBox(box, fixEntry, fixGroup, Color, BoundingBox_FULL);
        }

        private static void NoneBoundingBox(Vector3 max, Vector3 min, RspFix fix, Vector4 Color, Action<Vector3, Vector3, RspFix, Vector4> BoundingBox_Mode) 
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();
            BoundingBox_Mode(max, min, fix, Color);
        }
        public static void NoneBoundingBoxViewer(Vector3 max, Vector3 min, RspFix fix, Vector4 Color) 
        {
            NoneBoundingBox(max, min, fix, Color, BoundingBox_BARY);
        }
        public static void NoneBoundingBoxToSelect(Vector3 max, Vector3 min, RspFix fix, Vector4 Color)
        {
            NoneBoundingBox(max, min, fix, Color, BoundingBox_FULL);
        }
        private static void NoneBoundingBox(Vector3 max, Vector3 min, RspFix fixEntry, RspFix fixGroup, Vector4 Color, Action<Vector3, Vector3, RspFix, RspFix, Vector4> BoundingBox_Mode)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();
            BoundingBox_Mode(max, min, fixEntry, fixGroup, Color);
        }
        public static void NoneBoundingBoxViewer(Vector3 max, Vector3 min, RspFix fixEntry, RspFix fixGroup, Vector4 Color)
        {
            NoneBoundingBox(max, min, fixEntry, fixGroup, Color, BoundingBox_BARY);
        }
        public static void NoneBoundingBoxToSelect(Vector3 max, Vector3 min, RspFix fixEntry, RspFix fixGroup, Vector4 Color)
        {
            NoneBoundingBox(max, min, fixEntry, fixGroup, Color, BoundingBox_FULL);
        }



        public static void TriggerZoneBoxViewer(Matrix4 TriggerZone, Vector4 Color) 
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_TriggerZone_Box_BARY.Use();
            DataShader.Shader_TriggerZone_Box_BARY.SetVector4("mColor", Color);
            DataShader.Shader_TriggerZone_Box_BARY.SetMatrix4("TriggerZone", TriggerZone);
            DataShader.Model_CUBE_FULL_BARY.Render();
        }

        public static void TriggerZoneBoxViewer_NoBase(Matrix4 TriggerZone, Vector4 Color)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_TriggerZone_Box_BARY.Use();
            DataShader.Shader_TriggerZone_Box_BARY.SetVector4("mColor", Color);
            DataShader.Shader_TriggerZone_Box_BARY.SetMatrix4("TriggerZone", TriggerZone);
            DataShader.Model_CUBE_SIDES_BARY.Render();
        }

        public static void TriggerZoneBoxViewer__Top__Floor(Matrix4 TriggerZone, Vector4 topColor, Vector4 floorColor)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_TriggerZone_Box_BARY.Use();
            DataShader.Shader_TriggerZone_Box_BARY.SetMatrix4("TriggerZone", TriggerZone);

            DataShader.Shader_TriggerZone_Box_BARY.SetVector4("mColor", topColor);
            DataShader.Model_CUBE_TOP_Y2_BARY.Render();

            DataShader.Shader_TriggerZone_Box_BARY.SetVector4("mColor", floorColor);
            DataShader.Model_CUBE_FLOOR_Y0_BARY.Render();
        }

        public static void TriggerZoneBoxViewer_AnySides(Matrix4 TriggerZone, Vector4 wall01Color, Vector4 wall12Color, Vector4 wall23Color, Vector4 wall30Color)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_TriggerZone_Box_BARY.Use();
            DataShader.Shader_TriggerZone_Box_BARY.SetMatrix4("TriggerZone", TriggerZone);

            DataShader.Shader_TriggerZone_Box_BARY.SetVector4("mColor", wall12Color);
            DataShader.Model_CUBE_X_Minus_1_BARY.Render();

            DataShader.Shader_TriggerZone_Box_BARY.SetVector4("mColor", wall23Color);
            DataShader.Model_CUBE_Z_Minus_1_BARY.Render();

            DataShader.Shader_TriggerZone_Box_BARY.SetVector4("mColor", wall30Color);
            DataShader.Model_CUBE_X_Plus_1_BARY.Render();

            DataShader.Shader_TriggerZone_Box_BARY.SetVector4("mColor", wall01Color);
            DataShader.Model_CUBE_Z_Plus_1_BARY.Render();
        }

        public static void TriggerZoneBoxSolid(Matrix4 TriggerZone, Vector4 Color)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_TriggerZone_Box.Use();
            DataShader.Shader_TriggerZone_Box.SetVector4("mColor", Color);
            DataShader.Shader_TriggerZone_Box.SetMatrix4("TriggerZone", TriggerZone);
            DataShader.Model_CUBE_FULL.Render();
        }

        public static void TriggerZoneBoxSolid_NoBase(Matrix4 TriggerZone, Vector4 Color)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_TriggerZone_Box.Use();
            DataShader.Shader_TriggerZone_Box.SetVector4("mColor", Color);
            DataShader.Shader_TriggerZone_Box.SetMatrix4("TriggerZone", TriggerZone);
            DataShader.Model_CUBE_SIDES.Render();
        }

        public static void TriggerZoneBoxSolid__Top__Floor(Matrix4 TriggerZone, Vector4 topColor, Vector4 floorColor)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_TriggerZone_Box.Use();
            DataShader.Shader_TriggerZone_Box.SetMatrix4("TriggerZone", TriggerZone);

            DataShader.Shader_TriggerZone_Box.SetVector4("mColor", topColor);
            DataShader.Model_CUBE_TOP_Y2.Render();

            DataShader.Shader_TriggerZone_Box.SetVector4("mColor", floorColor);
            DataShader.Model_CUBE_FLOOR_Y0.Render();
        }

        public static void TriggerZoneBoxSolid_AnySides(Matrix4 TriggerZone, Vector4 wall01Color, Vector4 wall12Color, Vector4 wall23Color, Vector4 wall30Color)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_TriggerZone_Box.Use();
            DataShader.Shader_TriggerZone_Box.SetMatrix4("TriggerZone", TriggerZone);

            DataShader.Shader_TriggerZone_Box.SetVector4("mColor", wall12Color);
            DataShader.Model_CUBE_X_Minus_1.Render();

            DataShader.Shader_TriggerZone_Box.SetVector4("mColor", wall23Color);
            DataShader.Model_CUBE_Z_Minus_1.Render();

            DataShader.Shader_TriggerZone_Box.SetVector4("mColor", wall30Color);
            DataShader.Model_CUBE_X_Plus_1.Render();

            DataShader.Shader_TriggerZone_Box.SetVector4("mColor", wall01Color);
            DataShader.Model_CUBE_Z_Plus_1.Render();
        }

        public static void TriggerZoneBoxTransparentSolid(Matrix4 TriggerZone, Vector4 frontColor, Vector4 backColor)
        {
            Enable_Blend_And_Enable_CullFace_PolygonMode_Fill();

            DataShader.Shader_TriggerZone_Box.Use();
            DataShader.Shader_TriggerZone_Box.SetMatrix4("TriggerZone", TriggerZone);

            GL.CullFace(TriangleFace.Front);
            DataShader.Shader_TriggerZone_Box.SetVector4("mColor", frontColor);
            DataShader.Model_CUBE_FULL.Render();

            GL.CullFace(TriangleFace.Back);
            DataShader.Shader_TriggerZone_Box.SetVector4("mColor", backColor);
            DataShader.Model_CUBE_FULL.Render();

            GL.Disable(EnableCap.Blend);
        }

        public static void TriggerZoneBoxTransparentSolid_NoBase(Matrix4 TriggerZone, Vector4 frontColor, Vector4 backColor)
        {
            Enable_Blend_And_Enable_CullFace_PolygonMode_Fill();

            DataShader.Shader_TriggerZone_Box.Use();
            DataShader.Shader_TriggerZone_Box.SetMatrix4("TriggerZone", TriggerZone);

            GL.CullFace(TriangleFace.Front);
            DataShader.Shader_TriggerZone_Box.SetVector4("mColor", frontColor);
            DataShader.Model_CUBE_SIDES.Render();

            GL.CullFace(TriangleFace.Back);
            DataShader.Shader_TriggerZone_Box.SetVector4("mColor", backColor);
            DataShader.Model_CUBE_SIDES.Render();

            GL.Disable(EnableCap.Blend);
        }

        public static void TriggerZoneBoxTransparentSolid_Advanced(Matrix4 TriggerZone, bool useBases, bool useSides
            , Vector4 frontColor, Vector4 backColor
            , Vector4 frontColorTop, Vector4 backColorTop
            , Vector4 frontColorWall01, Vector4 backColorWall01
            , Vector4 frontColorWall12, Vector4 backColorWall12
            , Vector4 frontColorWall23, Vector4 backColorWall23
            , Vector4 frontColorWall30, Vector4 backColorWall30
            , Vector4 frontColorFloor, Vector4 backColorFloor
            )
        {
            Enable_Blend_And_Enable_CullFace_PolygonMode_Fill();

            DataShader.Shader_TriggerZone_Box.Use();
            DataShader.Shader_TriggerZone_Box.SetMatrix4("TriggerZone", TriggerZone);

            //----------------------------------------
            // front
            GL.CullFace(TriangleFace.Front);

            if (useBases) // floor
            {
                DataShader.Shader_TriggerZone_Box.SetVector4("mColor", frontColorFloor);
                DataShader.Model_CUBE_FLOOR_Y0.Render();
            }

            if (useSides)
            {
                DataShader.Shader_TriggerZone_Box.SetVector4("mColor", frontColor);
                DataShader.Model_CUBE_SIDES.Render();
            }
            else 
            {
                DataShader.Shader_TriggerZone_Box.SetVector4("mColor", frontColorWall12);
                DataShader.Model_CUBE_X_Minus_1.Render();

                DataShader.Shader_TriggerZone_Box.SetVector4("mColor", frontColorWall23);
                DataShader.Model_CUBE_Z_Minus_1.Render();

                DataShader.Shader_TriggerZone_Box.SetVector4("mColor", frontColorWall30);
                DataShader.Model_CUBE_X_Plus_1.Render();

                DataShader.Shader_TriggerZone_Box.SetVector4("mColor", frontColorWall01);
                DataShader.Model_CUBE_Z_Plus_1.Render();
            }

            if (useBases) // top
            {
                DataShader.Shader_TriggerZone_Box.SetVector4("mColor", frontColorTop);
                DataShader.Model_CUBE_TOP_Y2.Render();
            }


            //----------------------------------------
            // back
            GL.CullFace(TriangleFace.Back);

            if (useBases) // floor
            {
                DataShader.Shader_TriggerZone_Box.SetVector4("mColor", backColorFloor);
                DataShader.Model_CUBE_FLOOR_Y0.Render();
            }

            if (useSides)
            {
               
                DataShader.Shader_TriggerZone_Box.SetVector4("mColor", backColor);
                DataShader.Model_CUBE_SIDES.Render();
            }
            else 
            {
                DataShader.Shader_TriggerZone_Box.SetVector4("mColor", backColorWall12);
                DataShader.Model_CUBE_X_Minus_1.Render();

                DataShader.Shader_TriggerZone_Box.SetVector4("mColor", backColorWall23);
                DataShader.Model_CUBE_Z_Minus_1.Render();

                DataShader.Shader_TriggerZone_Box.SetVector4("mColor", backColorWall30);
                DataShader.Model_CUBE_X_Plus_1.Render();

                DataShader.Shader_TriggerZone_Box.SetVector4("mColor", backColorWall01);
                DataShader.Model_CUBE_Z_Plus_1.Render();
            }

            if (useBases) // top
            {
                DataShader.Shader_TriggerZone_Box.SetVector4("mColor", backColorTop);
                DataShader.Model_CUBE_TOP_Y2.Render();
            }

            GL.Disable(EnableCap.Blend);
        }



        public static void TriggerZoneCylinderViewer(Matrix4 TriggerZone, Vector4 Color)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_TriggerZone_Cylinder_BARY.Use();
            DataShader.Shader_TriggerZone_Cylinder_BARY.SetVector4("mColor", Color);
            DataShader.Shader_TriggerZone_Cylinder_BARY.SetMatrix4("TriggerZone", TriggerZone);
            DataShader.Model_CYLINDER15_BARY.Render();
        }

        public static void TriggerZoneCylinderViewer_NoBase(Matrix4 TriggerZone, Vector4 Color)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_TriggerZone_Cylinder_BARY.Use();
            DataShader.Shader_TriggerZone_Cylinder_BARY.SetVector4("mColor", Color);
            DataShader.Shader_TriggerZone_Cylinder_BARY.SetMatrix4("TriggerZone", TriggerZone);
            DataShader.Model_CYLINDER15_SIDES_BARY.Render();
        }

        public static void TriggerZoneCylinderViewer__Top__Floor(Matrix4 TriggerZone, Vector4 topColor, Vector4 floorColor) 
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_TriggerZone_Cylinder_BARY.Use();
            DataShader.Shader_TriggerZone_Cylinder_BARY.SetMatrix4("TriggerZone", TriggerZone);

            DataShader.Shader_TriggerZone_Cylinder_BARY.SetVector4("mColor", topColor);
            DataShader.Model_CYLINDER15__TOP_BARY.Render();

            DataShader.Shader_TriggerZone_Cylinder_BARY.SetVector4("mColor", floorColor);
            DataShader.Model_CYLINDER15__FLOOR_BARY.Render();
        }

        public static void TriggerZoneCylinderSolid(Matrix4 TriggerZone, Vector4 Color)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_TriggerZone_Cylinder.Use();
            DataShader.Shader_TriggerZone_Cylinder.SetVector4("mColor", Color);
            DataShader.Shader_TriggerZone_Cylinder.SetMatrix4("TriggerZone", TriggerZone);
            DataShader.Model_CYLINDER15_FULL.Render();
        }

        public static void TriggerZoneCylinderSolid_NoBase(Matrix4 TriggerZone, Vector4 Color)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_TriggerZone_Cylinder.Use();
            DataShader.Shader_TriggerZone_Cylinder.SetVector4("mColor", Color);
            DataShader.Shader_TriggerZone_Cylinder.SetMatrix4("TriggerZone", TriggerZone);
            DataShader.Model_CYLINDER15_SIDES.Render();
        }

        public static void TriggerZoneCylinderSolid__Top__Floor(Matrix4 TriggerZone, Vector4 topColor, Vector4 floorColor) 
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_TriggerZone_Cylinder.Use();
            DataShader.Shader_TriggerZone_Cylinder.SetMatrix4("TriggerZone", TriggerZone);

            DataShader.Shader_TriggerZone_Cylinder.SetVector4("mColor", topColor);
            DataShader.Model_CYLINDER15__TOP.Render();

            DataShader.Shader_TriggerZone_Cylinder.SetVector4("mColor", floorColor);
            DataShader.Model_CYLINDER15__FLOOR.Render();
        }

        public static void TriggerZoneCylinderTransparentSolid(Matrix4 TriggerZone, Vector4 frontColor, Vector4 backColor)
        {
            Enable_Blend_And_Enable_CullFace_PolygonMode_Fill();

            DataShader.Shader_TriggerZone_Cylinder.Use();
            DataShader.Shader_TriggerZone_Cylinder.SetMatrix4("TriggerZone", TriggerZone);

            if (TriggerZone[2,1] < 0) //invertido
            {
                GL.CullFace(TriangleFace.Back);
                DataShader.Shader_TriggerZone_Cylinder.SetVector4("mColor", frontColor);
                DataShader.Model_CYLINDER15_FULL.Render();

                GL.CullFace(TriangleFace.Front);
                DataShader.Shader_TriggerZone_Cylinder.SetVector4("mColor", backColor);
                DataShader.Model_CYLINDER15_FULL.Render();
            }
            else // renderização normal
            {
                GL.CullFace(TriangleFace.Front);
                DataShader.Shader_TriggerZone_Cylinder.SetVector4("mColor", frontColor);
                DataShader.Model_CYLINDER15_FULL.Render();

                GL.CullFace(TriangleFace.Back);
                DataShader.Shader_TriggerZone_Cylinder.SetVector4("mColor", backColor);
                DataShader.Model_CYLINDER15_FULL.Render();
            }
  
            GL.Disable(EnableCap.Blend);
        }

        public static void TriggerZoneCylinderTransparentSolid_NoBase(Matrix4 TriggerZone, Vector4 frontColor, Vector4 backColor)
        {
            Enable_Blend_And_Enable_CullFace_PolygonMode_Fill();

            DataShader.Shader_TriggerZone_Cylinder.Use();
            DataShader.Shader_TriggerZone_Cylinder.SetMatrix4("TriggerZone", TriggerZone);

            if (TriggerZone[2, 1] < 0) //invertido
            {
                GL.CullFace(TriangleFace.Back);
                DataShader.Shader_TriggerZone_Cylinder.SetVector4("mColor", frontColor);
                DataShader.Model_CYLINDER15_SIDES.Render();

                GL.CullFace(TriangleFace.Front);
                DataShader.Shader_TriggerZone_Cylinder.SetVector4("mColor", backColor);
                DataShader.Model_CYLINDER15_SIDES.Render();
            }
            else // renderização normal
            {
                GL.CullFace(TriangleFace.Front);
                DataShader.Shader_TriggerZone_Cylinder.SetVector4("mColor", frontColor);
                DataShader.Model_CYLINDER15_SIDES.Render();

                GL.CullFace(TriangleFace.Back);
                DataShader.Shader_TriggerZone_Cylinder.SetVector4("mColor", backColor);
                DataShader.Model_CYLINDER15_SIDES.Render();
            }

            GL.Disable(EnableCap.Blend);
        }

        public static void TriggerZoneCylinderTransparentSolid__Top__Floor(Matrix4 TriggerZone, 
            Vector4 frontColor, Vector4 backColor, 
            Vector4 frontColorFloor, Vector4 backColorFloor,
            Vector4 frontColorTop, Vector4 backColorTop
            ) 
        {
            Enable_Blend_And_Enable_CullFace_PolygonMode_Fill();

            DataShader.Shader_TriggerZone_Cylinder.Use();
            DataShader.Shader_TriggerZone_Cylinder.SetMatrix4("TriggerZone", TriggerZone);

            if (TriggerZone[2, 1] < 0) //invertido
            {
                GL.CullFace(TriangleFace.Back);
            }
            else // renderização normal
            {
                GL.CullFace(TriangleFace.Front);
            }

            DataShader.Shader_TriggerZone_Cylinder.SetVector4("mColor", frontColorFloor);
            DataShader.Model_CYLINDER15__FLOOR.Render();
            DataShader.Shader_TriggerZone_Cylinder.SetVector4("mColor", frontColor);
            DataShader.Model_CYLINDER15_SIDES.Render();
            DataShader.Shader_TriggerZone_Cylinder.SetVector4("mColor", frontColorTop);
            DataShader.Model_CYLINDER15__TOP.Render();

            if (TriggerZone[2, 1] < 0) //invertido
            {
                GL.CullFace(TriangleFace.Front);
            }
            else // renderização normal
            {
                GL.CullFace(TriangleFace.Back);
            }

            DataShader.Shader_TriggerZone_Cylinder.SetVector4("mColor", backColorFloor);
            DataShader.Model_CYLINDER15__FLOOR.Render();
            DataShader.Shader_TriggerZone_Cylinder.SetVector4("mColor", backColor);
            DataShader.Model_CYLINDER15_SIDES.Render();
            DataShader.Shader_TriggerZone_Cylinder.SetVector4("mColor", backColorTop);
            DataShader.Model_CYLINDER15__TOP.Render();

            GL.Disable(EnableCap.Blend);
        }


        public static void PlaneZoneViewer(Matrix4 PlaneZone, Vector4 Color)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_PlaneZone_BARY.Use();
            DataShader.Shader_PlaneZone_BARY.SetVector4("mColor", Color);
            DataShader.Shader_PlaneZone_BARY.SetMatrix4("PlaneZone", PlaneZone);
            DataShader.Model_PLANE_FLOOR_BARY.Render();
        }

        public static void PlaneZoneSolid(Matrix4 PlaneZone, Vector4 Color)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_PlaneZone.Use();
            DataShader.Shader_PlaneZone.SetVector4("mColor", Color);
            DataShader.Shader_PlaneZone.SetMatrix4("PlaneZone", PlaneZone);
            DataShader.Model_PLANE_FLOOR.Render();
        }


        public static void CircleRadiusViewer(Vector4 PosPlusRadius, Vector4 Color) 
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_CircleRadius_BARY.Use();
            DataShader.Shader_CircleRadius_BARY.SetVector4("mColor", Color);
            DataShader.Shader_CircleRadius_BARY.SetVector4("PosPlusRadius", PosPlusRadius);
            DataShader.Model_CIRCLE_FLOOR_BARY.Render();
        }

        public static void CircleRadiusWithRotViewer(Vector4 PosPlusRadius, Matrix4 mRotation, Vector4 Color)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_CircleRadiusWithRot_BARY.Use();
            DataShader.Shader_CircleRadiusWithRot_BARY.SetVector4("mColor", Color);
            DataShader.Shader_CircleRadiusWithRot_BARY.SetVector4("PosPlusRadius", PosPlusRadius);
            DataShader.Shader_CircleRadiusWithRot_BARY.SetMatrix4("mRotation", mRotation);
            DataShader.Model_CIRCLE_FLOOR_BARY.Render();
        }


        public static void RenderLitPointColor(Vector3 Position, Vector4 Color)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_LitPoint.Use();
            DataShader.Shader_LitPoint.SetVector4("mColor", Color);
            DataShader.Shader_LitPoint.SetVector3("Position", Position);
            DataShader.Model_LIT_POINT_COLOR.Render();
        }

        public static void RenderLitPointBorder(Vector3 Position, Vector4 Color)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_LitPoint_BARY.Use();
            DataShader.Shader_LitPoint_BARY.SetVector4("mColor", Color);
            DataShader.Shader_LitPoint_BARY.SetVector3("Position", Position);
            DataShader.Model_LIT_POINT_BARY.Render();
        }

        public static void RenderFlatWallViewer(Vector3 max, Vector3 min, Vector4 Color) 
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_FlatWall_BARY.Use();
            DataShader.Shader_FlatWall_BARY.SetVector4("mColor", Color);
            DataShader.Shader_FlatWall_BARY.SetVector3("MinPoint1", min);
            DataShader.Shader_FlatWall_BARY.SetVector3("MaxPoint2", max);
            DataShader.Model_FLAT_WALL_BARY.Render();
        }

        public static void RenderFlatWallSolid(Vector3 max, Vector3 min, Vector4 Color)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_FlatWall.Use();
            DataShader.Shader_FlatWall.SetVector4("mColor", Color);
            DataShader.Shader_FlatWall.SetVector3("MinPoint1", min);
            DataShader.Shader_FlatWall.SetVector3("MaxPoint2", max);
            DataShader.Model_FLAT_WALL.Render();
        }

        public static void RenderFlatWallTransparentSolid(Vector3 max, Vector3 min, Vector4 frontColor, Vector4 backColor)
        {
            Enable_Blend_And_Enable_CullFace_PolygonMode_Fill();

            DataShader.Shader_FlatWall.Use();
            DataShader.Shader_FlatWall.SetVector3("MinPoint1", min);
            DataShader.Shader_FlatWall.SetVector3("MaxPoint2", max);

            GL.CullFace(TriangleFace.Front);
            DataShader.Shader_FlatWall.SetVector4("mColor", frontColor);
            DataShader.Model_FLAT_WALL.Render();

            GL.CullFace(TriangleFace.Back);
            DataShader.Shader_FlatWall.SetVector4("mColor", backColor);
            DataShader.Model_FLAT_WALL.Render();

            GL.Disable(EnableCap.Blend);
        }

        public static void RenderPointBoxViewer(Vector3 mPosition, Vector4 mColor, Vector4 borderColor)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_PointBox_BARYFULL.Use();
            DataShader.Shader_PointBox_BARYFULL.SetVector4("mColor", mColor);
            DataShader.Shader_PointBox_BARYFULL.SetVector4("borderColor", borderColor);
            DataShader.Shader_PointBox_BARYFULL.SetVector3("mPosition", mPosition);
            DataShader.Model_CUBE_FULL_BARY.Render();
        }

        public static void RenderPointBoxSolid(Vector3 mPosition, Vector4 mColor) 
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_PointBox.Use();
            DataShader.Shader_PointBox.SetVector4("mColor", mColor);
            DataShader.Shader_PointBox.SetVector3("mPosition", mPosition);
            DataShader.Model_CUBE_FULL.Render();
        }

        public static void RenderPointBoxPlusViewer(Matrix4 mModel, Vector4 mColor, Vector4 borderColor)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_PointBoxPlus_BARYFULL.Use();
            DataShader.Shader_PointBoxPlus_BARYFULL.SetVector4("mColor", mColor);
            DataShader.Shader_PointBoxPlus_BARYFULL.SetVector4("borderColor", borderColor);
            DataShader.Shader_PointBoxPlus_BARYFULL.SetMatrix4("mModel", mModel);
            DataShader.Model_CUBE_FULL_BARY.Render();
        }

        public static void RenderPointBoxPlusSolid(Matrix4 mModel, Vector4 mColor)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_PointBoxPlus.Use();
            DataShader.Shader_PointBoxPlus.SetVector4("mColor", mColor);
            DataShader.Shader_PointBoxPlus.SetMatrix4("mModel", mModel);
            DataShader.Model_CUBE_FULL.Render();
        }



        public static void RenderCamPyiramid_Barry(OtkMatrix4 pyramid, Vector4 mColor) 
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_CamPyramid_BARY.Use();
            DataShader.Shader_CamPyramid_BARY.SetMatrix4("Pyramid", pyramid);
            DataShader.Shader_CamPyramid_BARY.SetVector4("mColor", mColor);
            DataShader.Model_CAM_PYRAMID_BARY.Render();
        }

        public static void RenderCamTriangle_Barry(OtkMatrix3 triangle, Vector4 mColor)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_CamTriangle_BARY.Use();
            DataShader.Shader_CamTriangle_BARY.SetMatrix3("Triangle", triangle);
            DataShader.Shader_CamTriangle_BARY.SetVector4("mColor", mColor);
            DataShader.Model_TRIANGLE_BARY.Render();
        }

        public static void RenderCamPyiramid_Solid(OtkMatrix4 pyramid, Vector4 mColor)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_CamPyramid.Use();
            DataShader.Shader_CamPyramid.SetMatrix4("Pyramid", pyramid);
            DataShader.Shader_CamPyramid.SetVector4("mColor", mColor);
            DataShader.Model_CAM_PYRAMID.Render();
        }

        public static void RenderCamTriangle_Solid(OtkMatrix3 triangle, Vector4 mColor)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_CamTriangle.Use();
            DataShader.Shader_CamTriangle.SetMatrix3("Triangle", triangle);
            DataShader.Shader_CamTriangle.SetVector4("mColor", mColor);
            DataShader.Model_TRIANGLE_BARY.Render();
        }

        public static void RenderCamObjTransparentSolid_Step1(OtkMatrix4 pyramid, Vector4 mColorP)
        {
            Enable_Blend_And_Enable_CullFace_PolygonMode_Fill();

            DataShader.Shader_CamPyramid.Use();
            DataShader.Shader_CamPyramid.SetMatrix4("Pyramid", pyramid);
            DataShader.Shader_CamPyramid.SetVector4("mColor", mColorP);
            GL.CullFace(TriangleFace.Front);
            DataShader.Model_CAM_PYRAMID.Render();
            GL.CullFace(TriangleFace.Back);
            DataShader.Model_CAM_PYRAMID.Render();

            GL.Disable(EnableCap.Blend);
        }

        public static void RenderCamObjTransparentSolid_Step2(OtkMatrix3 triangle, Vector4 mColorT)
        {
            Enable_Blend_And_Enable_CullFace_PolygonMode_Fill();

            GL.Disable(EnableCap.CullFace);
            DataShader.Shader_CamTriangle.Use();
            DataShader.Shader_CamTriangle.SetMatrix3("Triangle", triangle);
            DataShader.Shader_CamTriangle.SetVector4("mColor", mColorT);
            DataShader.Model_TRIANGLE_BARY.Render();

            GL.Disable(EnableCap.Blend);
        }


        public static void RenderThinBoxLine(OtkMatrix4 P1, OtkMatrix4 T2, Vector4 mColor) 
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader_ThinBoxLine.Use();
            DataShader.Shader_ThinBoxLine.SetMatrix4("P1", P1);
            DataShader.Shader_ThinBoxLine.SetMatrix4("T2", T2);
            DataShader.Shader_ThinBoxLine.SetVector4("mColor", mColor);
            DataShader.Model_CUBE_FULL.Render();
        }


        // AURA

        public static void Render_Aura_None_Solid(OtkVector3 mPosition, OtkVector4 mColor) 
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader__Aura_None.Use();
            DataShader.Shader__Aura_None.SetVector3("mPosition", mPosition);
            DataShader.Shader__Aura_None.SetVector4("mColor", mColor);
            DataShader.Model__AURA_NONE_BARY.Render();
        }

        public static void Render_Aura_None_BARY(OtkVector3 mPosition, OtkVector4 mColor, OtkVector4 borderColor)
        {
            Enable_Blend_And_Enable_CullFace_PolygonMode_Fill();

            DataShader.Shader__Aura_None_BARY.Use();
            DataShader.Shader__Aura_None_BARY.SetVector3("mPosition", mPosition);
            DataShader.Shader__Aura_None_BARY.SetVector4("mColor", mColor);
            DataShader.Shader__Aura_None_BARY.SetVector4("borderColor", borderColor);

            GL.CullFace(TriangleFace.Front);
            DataShader.Model__AURA_NONE_BARY.Render();

            GL.CullFace(TriangleFace.Back);
            DataShader.Model__AURA_NONE_BARY.Render();


            GL.Disable(EnableCap.Blend);
        }

        public static void Render_Aura_Sparkle_Solid(OtkVector3 mPosition, OtkVector4 mColor) 
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader__Aura_Sparkle.Use();
            DataShader.Shader__Aura_Sparkle.SetVector3("mPosition", mPosition);
            DataShader.Shader__Aura_Sparkle.SetVector4("mColor", mColor);
            DataShader.Model__AURA_SPARKLE_BARY.Render();

        }

        public static void Render_Aura_Sparkle_BARY(OtkVector3 mPosition, OtkVector4 mColor, OtkVector4 borderColor) 
        {
            Enable_Blend_And_Enable_CullFace_PolygonMode_Fill();

            DataShader.Shader__Aura_Sparkle_BARY.Use();
            DataShader.Shader__Aura_Sparkle_BARY.SetVector3("mPosition", mPosition);
            DataShader.Shader__Aura_Sparkle_BARY.SetVector4("mColor", mColor);
            DataShader.Shader__Aura_Sparkle_BARY.SetVector4("borderColor", borderColor);

            GL.CullFace(TriangleFace.Back);
            DataShader.Model__AURA_SPARKLE_BARY.Render();

            GL.Disable(EnableCap.Blend);
        }

        public static void Render_Aura_Solid(OtkVector3 mPosition, OtkVector4 mColor)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader__Aura_Solid.Use();
            DataShader.Shader__Aura_Solid.SetVector3("mPosition", mPosition);
            DataShader.Shader__Aura_Solid.SetVector3("mScale", new Vector3(1.5f, 0.8f, 1.5f));
            DataShader.Shader__Aura_Solid.SetVector4("mColor", mColor);
            DataShader.Model__AURA.Render();
        }

        public static void Render_Aura_Base(OtkVector3 mPosition, OtkVector4 mColor)
        {
            Enable_Blend_And_Enable_CullFace_PolygonMode_Fill();

            DataShader.Shader__Aura_Base.Use();
            DataShader.Shader__Aura_Base.SetVector3("mPosition", mPosition);
            DataShader.Shader__Aura_Base.SetVector3("mScale", new Vector3(1.5f,0.8f, 1.5f));
            DataShader.Shader__Aura_Base.SetVector4("mColor", mColor);

            DataShader.AuraTexture.Use(TextureUnit.Texture0);

            GL.CullFace(TriangleFace.Back);
            DataShader.Model__AURA.Render();

            GL.CullFace(TriangleFace.Front);
            DataShader.Model__AURA.Render();

            GL.Disable(EnableCap.Blend);
        }

        public static void Render_Aura_AutoColored(OtkVector3 mPosition)
        {
            Enable_Blend_And_Enable_CullFace_PolygonMode_Fill();

            DataShader.Shader__Aura_AutoColored.Use();
            DataShader.Shader__Aura_AutoColored.SetVector3("mPosition", mPosition);
            DataShader.Shader__Aura_AutoColored.SetVector3("mScale", new Vector3(1.5f, 0.8f, 1.5f));

            DataShader.AuraTexture.Use(TextureUnit.Texture0);

            GL.CullFace(TriangleFace.Back);
            DataShader.Model__AURA.Render();

            GL.CullFace(TriangleFace.Front);
            DataShader.Model__AURA.Render();

            GL.Disable(EnableCap.Blend);
        }

        public static void Render_Aura_Type7_Viewer(OtkVector3 mPosition, OtkVector4 mColor)
        {
            Enable_Blend_And_Enable_CullFace_PolygonMode_Fill();

            DataShader.Shader__Aura_Base.Use();
            DataShader.Shader__Aura_Base.SetVector3("mPosition", mPosition);
            DataShader.Shader__Aura_Base.SetVector4("mColor", mColor);

            DataShader.AuraTexture.Use(TextureUnit.Texture0);

            DataShader.Shader__Aura_Base.SetVector3("mScale", new Vector3(2f, 2.1f, 2f));

            GL.CullFace(TriangleFace.Back);
            DataShader.Model__AURA.Render();

            GL.CullFace(TriangleFace.Front);
            DataShader.Model__AURA.Render();

            DataShader.Shader__Aura_Base.SetVector3("mScale", new Vector3(4f, 2.7f, 4f));

            GL.CullFace(TriangleFace.Back);
            DataShader.Model__AURA.Render();

            GL.CullFace(TriangleFace.Front);
            DataShader.Model__AURA.Render();

            GL.Disable(EnableCap.Blend);

        }

        public static void Render_Aura_Type7_Solid(OtkVector3 mPosition, OtkVector4 mColor)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader__Aura_Solid.Use();
            DataShader.Shader__Aura_Solid.SetVector3("mPosition", mPosition);
            DataShader.Shader__Aura_Solid.SetVector4("mColor", mColor);
            DataShader.Shader__Aura_Solid.SetVector3("mScale", new Vector3(4f, 2.7f, 4f));
            DataShader.Model__AURA.Render();
        }

        public static void Render_Aura_Type8_Viewer(OtkVector3 mPosition, OtkVector4 mColor)
        {
            Vector3 pos = new Vector3(mPosition.X, mPosition.Y - 9, mPosition.Z);

            Enable_Blend_And_Enable_CullFace_PolygonMode_Fill();

            DataShader.Shader__Aura_Base.Use();
            DataShader.Shader__Aura_Base.SetVector3("mPosition", pos);
            DataShader.Shader__Aura_Base.SetVector3("mScale", new Vector3(1.5f, 0.7f, 1.5f));
            DataShader.Shader__Aura_Base.SetVector4("mColor", mColor);

            DataShader.AuraTexture.Use(TextureUnit.Texture0);

            GL.CullFace(TriangleFace.Back);
            DataShader.Model__AURA.Render();

            GL.CullFace(TriangleFace.Front);
            DataShader.Model__AURA.Render();

            GL.Disable(EnableCap.Blend);

        }

        public static void Render_Aura_Type8_Solid(OtkVector3 mPosition, OtkVector4 mColor) 
        {
            Vector3 pos = new Vector3(mPosition.X, mPosition.Y - 9, mPosition.Z);

            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader__Aura_Solid.Use();
            DataShader.Shader__Aura_Solid.SetVector3("mPosition", pos);
            DataShader.Shader__Aura_Solid.SetVector3("mScale", new Vector3(1.5f, 0.7f, 1.5f));
            DataShader.Shader__Aura_Solid.SetVector4("mColor", mColor);
            DataShader.Model__AURA.Render();
        }

        public static void Render_Aura_Type9_Viewer(OtkVector3 mPosition, OtkVector4 mColor)
        {
            Enable_Blend_And_Enable_CullFace_PolygonMode_Fill();

            DataShader.Shader__Aura_Base.Use();
            DataShader.Shader__Aura_Base.SetVector3("mPosition", mPosition);
            DataShader.Shader__Aura_Base.SetVector4("mColor", mColor);

            DataShader.AuraTexture.Use(TextureUnit.Texture0);

            DataShader.Shader__Aura_Base.SetVector3("mScale", new Vector3(1.5f, 1.1f, 1.5f));

            GL.CullFace(TriangleFace.Back);
            DataShader.Model__AURA.Render();

            GL.CullFace(TriangleFace.Front);
            DataShader.Model__AURA.Render();

            DataShader.Shader__Aura_Base.SetVector3("mScale", new Vector3(2.6f, 1.5f, 2.6f));

            GL.CullFace(TriangleFace.Back);
            DataShader.Model__AURA.Render();

            GL.CullFace(TriangleFace.Front);
            DataShader.Model__AURA.Render();

            GL.Disable(EnableCap.Blend);

        }

        public static void Render_Aura_Type9_Solid(OtkVector3 mPosition, OtkVector4 mColor)
        {
            Disable_CullFace_FrontAndBack_PolygonMode_Fill();

            DataShader.Shader__Aura_Solid.Use();
            DataShader.Shader__Aura_Solid.SetVector3("mPosition", mPosition);
            DataShader.Shader__Aura_Solid.SetVector4("mColor", mColor);
            DataShader.Shader__Aura_Solid.SetVector3("mScale", new Vector3(2.6f, 1.5f, 2.6f));
            DataShader.Model__AURA.Render();
        }

    }
}

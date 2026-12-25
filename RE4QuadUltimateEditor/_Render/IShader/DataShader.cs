using NsTheRender;

namespace Re4QuadShaders
{
    public static class DataShader
    {
        public static CameraDataShader CameraData = null;

        //shaders
        public static IShader Shader_ObjModel = null;
        public static IShader Shader_ObjModelPlus = null;
        public static IShader Shader_Room = null;
        public static IShader Shader_RoomSelectMode = null;

        public static IShader ShaderSkiaSharp = null;
        public static IShader ShaderGrid = null;


        public static IShader Shader_BoundaryBox = null;
        public static IShader Shader_BoundaryBox_BARY = null;
        public static IShader Shader_BoundaryBoxPlus = null;
        public static IShader Shader_BoundaryBoxPlus_BARY = null;
        public static IShader Shader_TriggerZone_Box = null;
        public static IShader Shader_TriggerZone_Box_BARY = null;
        public static IShader Shader_TriggerZone_Cylinder = null;
        public static IShader Shader_TriggerZone_Cylinder_BARY = null;
        public static IShader Shader_PlaneZone = null;
        public static IShader Shader_PlaneZone_BARY = null;
        public static IShader Shader_FlatWall = null;
        public static IShader Shader_FlatWall_BARY = null;
        public static IShader Shader_PointBox = null;
        public static IShader Shader_PointBox_BARYFULL = null;
        public static IShader Shader_PointBoxPlus = null;
        public static IShader Shader_PointBoxPlus_BARYFULL = null;
        public static IShader Shader_CircleRadius_BARY = null;
        public static IShader Shader_CircleRadiusWithRot_BARY = null;
        public static IShader Shader_LitPoint = null;
        public static IShader Shader_LitPoint_BARY = null;

        public static IShader Shader_CamPyramid = null;
        public static IShader Shader_CamPyramid_BARY = null;
        public static IShader Shader_CamTriangle = null;
        public static IShader Shader_CamTriangle_BARY = null;

        public static IShader Shader_ThinBoxLine = null;

        // models 3d do programa
        public static AppModel3D Model_CUBE_FULL = null;
        public static AppModel3D Model_CUBE_FULL_BARY = null;
        public static AppModel3D Model_CUBE_FLOOR_Y0 = null;
        public static AppModel3D Model_CUBE_FLOOR_Y0_BARY = null;
        public static AppModel3D Model_CUBE_TOP_Y2 = null;
        public static AppModel3D Model_CUBE_TOP_Y2_BARY = null;
        public static AppModel3D Model_CUBE_X_Plus_1 = null;
        public static AppModel3D Model_CUBE_X_Plus_1_BARY = null;
        public static AppModel3D Model_CUBE_X_Minus_1 = null;
        public static AppModel3D Model_CUBE_X_Minus_1_BARY = null;
        public static AppModel3D Model_CUBE_Z_Plus_1 = null;
        public static AppModel3D Model_CUBE_Z_Plus_1_BARY = null;
        public static AppModel3D Model_CUBE_Z_Minus_1 = null;
        public static AppModel3D Model_CUBE_Z_Minus_1_BARY = null;

        public static AppModel3D Model_CUBE_SIDES = null;
        public static AppModel3D Model_CUBE_SIDES_BARY = null;
        public static AppModel3D Model_CUBE_BASES = null;
        public static AppModel3D Model_CUBE_BASES_BARY = null;

        public static AppModel3D Model_CYLINDER15_FULL = null;
        public static AppModel3D Model_CYLINDER15_BARY = null;

        public static AppModel3D Model_CYLINDER15_SIDES = null;
        public static AppModel3D Model_CYLINDER15_SIDES_BARY = null;

        public static AppModel3D Model_CYLINDER15__FLOOR = null;
        public static AppModel3D Model_CYLINDER15__FLOOR_BARY = null;
        public static AppModel3D Model_CYLINDER15__TOP = null;
        public static AppModel3D Model_CYLINDER15__TOP_BARY = null;

        public static AppModel3D Model_FLAT_WALL = null;
        public static AppModel3D Model_FLAT_WALL_BARY = null;

        public static AppModel3D Model_FLAT_WALL_INV = null;
        public static AppModel3D Model_FLAT_WALL_INV_BARY = null;

        public static AppModel3D Model_PLANE_FLOOR = null;
        public static AppModel3D Model_PLANE_FLOOR_BARY = null;
        public static AppModel3D Model_CIRCLE_FLOOR_BARY = null;

        public static AppModel3D Model_LIT_POINT_COLOR = null;
        public static AppModel3D Model_LIT_POINT_BARY = null;

        public static AppModel3D Model_CAM_PYRAMID = null;
        public static AppModel3D Model_CAM_PYRAMID_BARY = null;
        public static AppModel3D Model_TRIANGLE_BARY = null;

        public static Grid GridLine_Model = null;

        public static AppModel3D SkiaSharp_Model = null;
   
        // texturas padrões
        public static Texture_White WhiteTexture = null;

        // AURA
        public static IShader Shader__Aura_None = null;
        public static IShader Shader__Aura_None_BARY = null;
        public static IShader Shader__Aura_Sparkle = null;
        public static IShader Shader__Aura_Sparkle_BARY = null;
        public static IShader Shader__Aura_Solid = null;
        public static IShader Shader__Aura_Base = null;
        public static IShader Shader__Aura_AutoColored = null;
        public static AppModel3D Model__AURA_NONE_BARY = null;
        public static AppModel3D Model__AURA_SPARKLE_BARY = null;
        public static AppModel3D Model__AURA = null;
        public static Texture_Aura AuraTexture = null;

        public static void InitForSkiaSharp() 
        {
            SkiaSharp_Model = new AppModel3D(RE4Quad.Resources.Hex3D.SkiaSharpPlane);
            ShaderSkiaSharp = new Shader(RE4Quad.Resources.Shader.Skia_ShaderVert, RE4Quad.Resources.Shader.Skia_ShaderFrag);
        }


        /// <summary>
        /// carrega os shader ao iniciar o programa
        /// </summary>
        public static void StartLoad()
        {
            CameraData = new CameraDataShader();

            WhiteTexture = new Texture_White();

            Model_CUBE_FULL = new AppModel3D(RE4Quad.Resources.Hex3D._CUBE_FULL);
            Model_CUBE_FULL_BARY = new AppModel3D(RE4Quad.Resources.Hex3D._CUBE_FULL_BARY);
            Model_CUBE_FLOOR_Y0 = new AppModel3D(RE4Quad.Resources.Hex3D._CUBE_FLOOR_Y0);
            Model_CUBE_FLOOR_Y0_BARY = new AppModel3D(RE4Quad.Resources.Hex3D._CUBE_FLOOR_Y0_BARY);
            Model_CUBE_TOP_Y2 = new AppModel3D(RE4Quad.Resources.Hex3D._CUBE_TOP_Y2);
            Model_CUBE_TOP_Y2_BARY = new AppModel3D(RE4Quad.Resources.Hex3D._CUBE_TOP_Y2_BARY);
            Model_CUBE_X_Plus_1 = new AppModel3D(RE4Quad.Resources.Hex3D._CUBE_X_Plus_1);
            Model_CUBE_X_Plus_1_BARY = new AppModel3D(RE4Quad.Resources.Hex3D._CUBE_X_Plus_1_BARY);
            Model_CUBE_X_Minus_1 = new AppModel3D(RE4Quad.Resources.Hex3D._CUBE_X_Minus_1);
            Model_CUBE_X_Minus_1_BARY = new AppModel3D(RE4Quad.Resources.Hex3D._CUBE_X_Minus_1_BARY);
            Model_CUBE_Z_Plus_1 = new AppModel3D(RE4Quad.Resources.Hex3D._CUBE_Z_Plus_1);
            Model_CUBE_Z_Plus_1_BARY = new AppModel3D(RE4Quad.Resources.Hex3D._CUBE_Z_Plus_1_BARY);
            Model_CUBE_Z_Minus_1 = new AppModel3D(RE4Quad.Resources.Hex3D._CUBE_Z_Minus_1);
            Model_CUBE_Z_Minus_1_BARY = new AppModel3D(RE4Quad.Resources.Hex3D._CUBE_Z_Minus_1_BARY);

            Model_CUBE_SIDES = new AppModel3D(RE4Quad.Resources.Hex3D._CUBE_SIDES);
            Model_CUBE_SIDES_BARY = new AppModel3D(RE4Quad.Resources.Hex3D._CUBE_SIDES_BARY);
            Model_CUBE_BASES = new AppModel3D(RE4Quad.Resources.Hex3D._CUBE_BASES);
            Model_CUBE_BASES_BARY = new AppModel3D(RE4Quad.Resources.Hex3D._CUBE_BASES_BARY);

            Model_CYLINDER15_FULL = new AppModel3D(RE4Quad.Resources.Hex3D._CYLINDER15_FULL);
            Model_CYLINDER15_BARY = new AppModel3D(RE4Quad.Resources.Hex3D._CYLINDER15_BARY);

            Model_CYLINDER15_SIDES = new AppModel3D(RE4Quad.Resources.Hex3D._CYLINDER15_SIDES);
            Model_CYLINDER15_SIDES_BARY = new AppModel3D(RE4Quad.Resources.Hex3D._CYLINDER15_SIDES_BARY);

            Model_CYLINDER15__FLOOR = new AppModel3D(RE4Quad.Resources.Hex3D._CYLINDER15__FLOOR);
            Model_CYLINDER15__FLOOR_BARY = new AppModel3D(RE4Quad.Resources.Hex3D._CYLINDER15__FLOOR_BARY);
            Model_CYLINDER15__TOP = new AppModel3D(RE4Quad.Resources.Hex3D._CYLINDER15__TOP);
            Model_CYLINDER15__TOP_BARY = new AppModel3D(RE4Quad.Resources.Hex3D._CYLINDER15__TOP_BARY);

            Model_FLAT_WALL = new AppModel3D(RE4Quad.Resources.Hex3D._FLAT_WALL);
            Model_FLAT_WALL_BARY = new AppModel3D(RE4Quad.Resources.Hex3D._FLAT_WALL_BARY);

            Model_FLAT_WALL_INV = new AppModel3D(RE4Quad.Resources.Hex3D._FLAT_WALL_INV);
            Model_FLAT_WALL_INV_BARY = new AppModel3D(RE4Quad.Resources.Hex3D._FLAT_WALL_INV_BARY);

            Model_PLANE_FLOOR = new AppModel3D(RE4Quad.Resources.Hex3D._PLANE_FLOOR);
            Model_PLANE_FLOOR_BARY = new AppModel3D(RE4Quad.Resources.Hex3D._PLANE_FLOOR_BARY);
            Model_CIRCLE_FLOOR_BARY = new AppModel3D(RE4Quad.Resources.Hex3D._CIRCLE_FLOOR_BARY);

            Model_LIT_POINT_COLOR = new AppModel3D(RE4Quad.Resources.Hex3D._LIT_POINT_COLOR);
            Model_LIT_POINT_BARY = new AppModel3D(RE4Quad.Resources.Hex3D._LIT_POINT_BARY);

            Model_CAM_PYRAMID = new AppModel3D(RE4Quad.Resources.Hex3D._PYRAMID);
            Model_CAM_PYRAMID_BARY = new AppModel3D(RE4Quad.Resources.Hex3D._PYRAMID_BARY);
            Model_TRIANGLE_BARY = new AppModel3D(RE4Quad.Resources.Hex3D._TRIANGLE_BARY);

            GridLine_Model = new Grid();

            ShaderGrid = new Shader(RE4Quad.Resources.Shader.Grid_ShaderVert, RE4Quad.Resources.Shader.Grid_ShaderFrag);
            ShaderGrid.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);

            Shader_Room = new Shader(RE4Quad.Resources.Shader.Shader_Room_Vert, RE4Quad.Resources.Shader.Shader_Room_Frag);
            Shader_Room.Use();
            Shader_Room.SetInt("texture0", 0);
            Shader_Room.SetInt("texture1", 1);
            Shader_Room.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);

            Shader_ObjModel = new Shader(RE4Quad.Resources.Shader.Shader_ObjModel_Vert, RE4Quad.Resources.Shader.Shader_ObjModel_Frag);
            Shader_ObjModel.Use();
            Shader_ObjModel.SetInt("texture0", 0);
            Shader_ObjModel.SetInt("texture1", 1);
            Shader_ObjModel.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);

            Shader_ObjModelPlus = new Shader(RE4Quad.Resources.Shader.Shader_ObjModelPlus_Vert, RE4Quad.Resources.Shader.Shader_ObjModel_Frag);
            Shader_ObjModelPlus.Use();
            Shader_ObjModelPlus.SetInt("texture0", 0);
            Shader_ObjModelPlus.SetInt("texture1", 1);
            Shader_ObjModelPlus.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);

            Shader_RoomSelectMode = new Shader(RE4Quad.Resources.Shader.Shader_RoomSelectMode_Vert, RE4Quad.Resources.Shader._ShaderFrag_mColor);
            Shader_RoomSelectMode.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);

            Shader_BoundaryBox = new Shader(RE4Quad.Resources.Shader.Shader_BoundaryBox_Vert, RE4Quad.Resources.Shader._ShaderFrag_mColor);
            Shader_BoundaryBox.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);
            Shader_BoundaryBox_BARY = new Shader(RE4Quad.Resources.Shader.Shader_BoundaryBox_Vert, RE4Quad.Resources.Shader._ShaderFrag_Barycentric);
            Shader_BoundaryBox_BARY.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);

            Shader_BoundaryBoxPlus = new Shader(RE4Quad.Resources.Shader.Shader_BoundaryBoxPlus_Vert, RE4Quad.Resources.Shader._ShaderFrag_mColor);
            Shader_BoundaryBoxPlus.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);
            Shader_BoundaryBoxPlus_BARY = new Shader(RE4Quad.Resources.Shader.Shader_BoundaryBoxPlus_Vert, RE4Quad.Resources.Shader._ShaderFrag_Barycentric);
            Shader_BoundaryBoxPlus_BARY.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);

            Shader_TriggerZone_Box = new Shader(RE4Quad.Resources.Shader.Shader_TriggerZone_Vert, RE4Quad.Resources.Shader._ShaderFrag_mColor);
            Shader_TriggerZone_Box.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);
            Shader_TriggerZone_Box_BARY = new Shader(RE4Quad.Resources.Shader.Shader_TriggerZone_Vert, RE4Quad.Resources.Shader._ShaderFrag_Barycentric);
            Shader_TriggerZone_Box_BARY.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);

            Shader_TriggerZone_Cylinder = new Shader(RE4Quad.Resources.Shader.Shader_TriggerZone_Cylinder_Vert, RE4Quad.Resources.Shader._ShaderFrag_mColor);
            Shader_TriggerZone_Cylinder.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);
            Shader_TriggerZone_Cylinder_BARY = new Shader(RE4Quad.Resources.Shader.Shader_TriggerZone_Cylinder_Vert, RE4Quad.Resources.Shader._ShaderFrag_Barycentric);
            Shader_TriggerZone_Cylinder_BARY.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);

            Shader_PlaneZone = new Shader(RE4Quad.Resources.Shader.Shader_PlaneZone_Vert, RE4Quad.Resources.Shader._ShaderFrag_mColor);
            Shader_PlaneZone.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);
            Shader_PlaneZone_BARY = new Shader(RE4Quad.Resources.Shader.Shader_PlaneZone_Vert, RE4Quad.Resources.Shader._ShaderFrag_Barycentric);
            Shader_PlaneZone_BARY.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);

            Shader_FlatWall = new Shader(RE4Quad.Resources.Shader.Shader_FlatWall_Vert, RE4Quad.Resources.Shader._ShaderFrag_mColor);
            Shader_FlatWall.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);
            Shader_FlatWall_BARY = new Shader(RE4Quad.Resources.Shader.Shader_FlatWall_Vert, RE4Quad.Resources.Shader._ShaderFrag_Barycentric);
            Shader_FlatWall_BARY.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);

            Shader_LitPoint = new Shader(RE4Quad.Resources.Shader.Shader_LitPoint_Vert, RE4Quad.Resources.Shader._ShaderFrag_mColor);
            Shader_LitPoint.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);
            Shader_LitPoint_BARY = new Shader(RE4Quad.Resources.Shader.Shader_LitPoint_Vert, RE4Quad.Resources.Shader._ShaderFrag_Barycentric);
            Shader_LitPoint_BARY.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);

            Shader_CircleRadius_BARY = new Shader(RE4Quad.Resources.Shader.Shader_CircleRadius_Vert, RE4Quad.Resources.Shader._ShaderFrag_Barycentric);
            Shader_CircleRadius_BARY.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);

            Shader_CircleRadiusWithRot_BARY = new Shader(RE4Quad.Resources.Shader.Shader_CircleRadiusWithRot_Vert, RE4Quad.Resources.Shader._ShaderFrag_Barycentric);
            Shader_CircleRadiusWithRot_BARY.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);

            Shader_PointBox = new Shader(RE4Quad.Resources.Shader.Shader_PointBox_Vert, RE4Quad.Resources.Shader._ShaderFrag_mColor);
            Shader_PointBox.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);
            Shader_PointBox_BARYFULL = new Shader(RE4Quad.Resources.Shader.Shader_PointBox_Vert, RE4Quad.Resources.Shader._ShaderFrag_Barycentric_Double_Colors);
            Shader_PointBox_BARYFULL.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);

            Shader_PointBoxPlus = new Shader(RE4Quad.Resources.Shader.Shader_PointBoxPlus_Vert, RE4Quad.Resources.Shader._ShaderFrag_mColor);
            Shader_PointBoxPlus.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);
            Shader_PointBoxPlus_BARYFULL = new Shader(RE4Quad.Resources.Shader.Shader_PointBoxPlus_Vert, RE4Quad.Resources.Shader._ShaderFrag_Barycentric_Double_Colors);
            Shader_PointBoxPlus_BARYFULL.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);

            Shader_CamPyramid = new Shader(RE4Quad.Resources.Shader.Shader_CamPyramid_Vert, RE4Quad.Resources.Shader._ShaderFrag_mColor);
            Shader_CamPyramid.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);
            Shader_CamPyramid_BARY = new Shader(RE4Quad.Resources.Shader.Shader_CamPyramid_Vert, RE4Quad.Resources.Shader._ShaderFrag_Barycentric);
            Shader_CamPyramid_BARY.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);

            Shader_CamTriangle = new Shader(RE4Quad.Resources.Shader.Shader_CamTriangle_Vert, RE4Quad.Resources.Shader._ShaderFrag_mColor);
            Shader_CamTriangle.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);
            Shader_CamTriangle_BARY = new Shader(RE4Quad.Resources.Shader.Shader_CamTriangle_Vert, RE4Quad.Resources.Shader._ShaderFrag_Barycentric);
            Shader_CamTriangle_BARY.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);

            Shader_ThinBoxLine = new Shader(RE4Quad.Resources.Shader.Shader_ThinBoxLine_Vert, RE4Quad.Resources.Shader._ShaderFrag_mColor);
            Shader_ThinBoxLine.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);

            //AURA
            Model__AURA_NONE_BARY = new AppModel3D(RE4Quad.Resources.Hex3D._AURA_NONE_BARY);
            Model__AURA_SPARKLE_BARY = new AppModel3D(RE4Quad.Resources.Hex3D._AURA_SPARKLE_BARY);
            Model__AURA = new AppModel3D(RE4Quad.Resources.Hex3D._AURA);

            AuraTexture = new Texture_Aura();

            Shader__Aura_None = new Shader(RE4Quad.Resources.Shader.Shader_Aura_None_Vert, RE4Quad.Resources.Shader._ShaderFrag_mColor);
            Shader__Aura_None.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);

            Shader__Aura_None_BARY = new Shader(RE4Quad.Resources.Shader.Shader_Aura_None_Vert, RE4Quad.Resources.Shader._ShaderFrag_Barycentric_Double_Colors);
            Shader__Aura_None_BARY.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);

            Shader__Aura_Sparkle = new Shader(RE4Quad.Resources.Shader.Shader_Aura_Sparkle_Vert, RE4Quad.Resources.Shader._ShaderFrag_mColor);
            Shader__Aura_Sparkle.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);

            Shader__Aura_Sparkle_BARY = new Shader(RE4Quad.Resources.Shader.Shader_Aura_Sparkle_Vert, RE4Quad.Resources.Shader._ShaderFrag_Barycentric_Double_Colors);
            Shader__Aura_Sparkle_BARY.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);

            Shader__Aura_Solid = new Shader(RE4Quad.Resources.Shader.Shader_Aura_Base_Vert, RE4Quad.Resources.Shader._ShaderFrag_mColor);
            Shader__Aura_Solid.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);

            Shader__Aura_Base = new Shader(RE4Quad.Resources.Shader.Shader_Aura_Base_Vert, RE4Quad.Resources.Shader.Shader_Aura_Color_Frag);
            Shader__Aura_Base.Use();
            Shader__Aura_Base.SetInt("texture0", 0);
            Shader__Aura_Base.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);

            Shader__Aura_AutoColored = new Shader(RE4Quad.Resources.Shader.Shader_Aura_Base_Vert, RE4Quad.Resources.Shader.Shader_Aura_AutoColored_Frag);
            Shader__Aura_AutoColored.Use();
            Shader__Aura_AutoColored.SetInt("texture0", 0);
            Shader__Aura_AutoColored.BindUniformBuffer(SHUN.CameraData, CameraData.UBO, SHUN.CameraBindingPoint);
        }

        public static void EndUnload()
        {
            WhiteTexture?.Unload();
            AuraTexture?.Unload();

            Model_CUBE_FULL?.Unload();
            Model_CUBE_FULL_BARY?.Unload();
            Model_CUBE_FLOOR_Y0?.Unload();
            Model_CUBE_FLOOR_Y0_BARY?.Unload();
            Model_CUBE_TOP_Y2?.Unload();
            Model_CUBE_TOP_Y2_BARY?.Unload();
            Model_CUBE_X_Plus_1?.Unload();
            Model_CUBE_X_Plus_1_BARY?.Unload();
            Model_CUBE_X_Minus_1?.Unload();
            Model_CUBE_X_Minus_1_BARY?.Unload();
            Model_CUBE_Z_Plus_1?.Unload();
            Model_CUBE_Z_Plus_1_BARY?.Unload();
            Model_CUBE_Z_Minus_1?.Unload();
            Model_CUBE_Z_Minus_1_BARY?.Unload();

            Model_CUBE_SIDES?.Unload();
            Model_CUBE_SIDES_BARY?.Unload();
            Model_CUBE_BASES?.Unload();
            Model_CUBE_BASES_BARY?.Unload();

            Model_CYLINDER15_FULL?.Unload();
            Model_CYLINDER15_BARY?.Unload();

            Model_CYLINDER15_SIDES?.Unload();
            Model_CYLINDER15_SIDES_BARY?.Unload();

            Model_CYLINDER15__FLOOR?.Unload();
            Model_CYLINDER15__FLOOR_BARY?.Unload();
            Model_CYLINDER15__TOP?.Unload();
            Model_CYLINDER15__TOP_BARY?.Unload();

            Model_FLAT_WALL?.Unload();
            Model_FLAT_WALL_BARY?.Unload();

            Model_FLAT_WALL_INV?.Unload();
            Model_FLAT_WALL_INV_BARY?.Unload();

            Model_PLANE_FLOOR?.Unload();
            Model_PLANE_FLOOR_BARY?.Unload();
            Model_CIRCLE_FLOOR_BARY?.Unload();

            Model_LIT_POINT_COLOR?.Unload();
            Model_LIT_POINT_BARY?.Unload();

            Model_CAM_PYRAMID?.Unload();
            Model_CAM_PYRAMID_BARY?.Unload();
            Model_TRIANGLE_BARY?.Unload();

            Model__AURA_NONE_BARY?.Unload();
            Model__AURA_SPARKLE_BARY?.Unload();
            Model__AURA?.Unload();

            GridLine_Model?.Unload();
            SkiaSharp_Model?.Unload();

            CameraData?.Unload();
        }

    }
}

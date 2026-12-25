using Archives.ZFiles;
using OpenTK.Mathematics;
using SimpleEndianTypes;
using System;

namespace Archives.ZMethodsForGL
{
    public class My_CAM_Camera_Objects_MethodsForGL
    {
        public Func<ushort, CAM_OBJ_DATA_REP> GetCameraFullRepToGL;
        public Func<ushort, int> ReturnTable3EntryHashtableID;
        public Func<ushort, INDEX> ReturnTable3IndexID;
        public Func<ushort, INDEX> ReturnCamObjectIndexOrderID;
    }

    public class My_CAM_Sub_Parts_MethodsForGL 
    {
        public Func<ushort, OtkVector3> GetSubObjPosToGL;
        public Func<ushort, bool> GetHasPosToGL;
        public Func<ushort, CamSubPartOnfsetID> GetCamSubPartOnfsetID;
    }

    public struct CAM_SUB_DATA_REP 
    {
        public ushort Could_Table3_InternalID;
        public INDEX IndexCameraObject;
        public INDEX IndexTable3;

        public ushort positionID;
        public ushort targetID;
        public ushort fovyID;
        public ushort rollID;

        public bool positionExist;
        public bool targetExist;

        public OtkVector3 vPos;
        public OtkVector3 vTarget;
        public float fovy;
        public float roll;

    }

    public struct CAM_OBJ_DATA_REP
    {
        public OtkMatrix4 Pyramid;
        public OtkMatrix3 Tritop;

        public Matrix4 ThinBoxLineP1;
        public Matrix4 ThinBoxLineT2;

        public Matrix4 PosPointMatrix;
        public Matrix4 PosBoxMatrix;
        public Matrix4 TargetPointMatrix;
        public Matrix4 TargetBoxMatrix;

        public ushort positionID;
        public ushort targetID;

        public ushort Could_Table3_InternalID;
        public INDEX IndexCameraObject;
        public INDEX IndexTable3;
        public bool CanRenderPyramid;
        public bool CanRenderThinBoxLine;
    }

    public struct CAM_OBJ_DATA_REP_PYRAMID_ONLY
    {
        public OtkMatrix4 Pyramid;
        public OtkMatrix3 Tritop;

        public ushort Could_Table3_InternalID;
        public INDEX IndexCameraObject;
        public INDEX IndexTable3;
        public bool CanRenderPyramid;
    }

}

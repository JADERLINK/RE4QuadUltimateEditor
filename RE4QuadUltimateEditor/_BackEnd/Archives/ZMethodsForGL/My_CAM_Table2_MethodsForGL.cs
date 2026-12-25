using OpenTK.Mathematics;
using SimpleEndianTypes;
using System;

namespace Archives.ZMethodsForGL
{
    public class My_CAM_Table2_MethodsForGL
    {
        public Func<ushort, int> VerticesCount;
        public Func<ushort, int, Vector3> PointPositionGL;
        public Func<ushort, int, (Vector3 max, Vector3 min)> WallPositionGL;
        public Func<ushort, int, (Vector3 max, Vector3 min)> WallDownPartGL;
        public Func<ushort, int, (Vector3 max, Vector3 min)> WallUpPartGL;
        public Func<ushort, ONFSETID> GetVecOnfsetID;
    }

    public class My_CAM_TriggerZone_Points_MethodsForGL 
    {
        public Func<ONFSETID, int, ushort> GetPointInternalID;
        public Func<ONFSETID, int, int> GetPointNodeHashCodeID;
        public Func<ushort, OtkVector3> GetPointPositionGL;
    }
}

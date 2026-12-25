using Archives.AProject;
using Archives.ZFiles;
using Archives.ZNodes;

namespace Archives.ZContainer
{
    public class My_CAM_Container
    {
        public ProjectContainer CProject { get; private init; }

        public My_CAM_Container(ProjectContainer cProject)
        {
            CProject = cProject;
            NodeCAM_Table1 = new My_CAM_Table1_NodeGroup(this);
            NodeCAM_Table2 = new My_CAM_Table2_NodeGroup(this);
            NodeCAM_Table3 = new My_CAM_Table3_NodeGroup(this);
            NodeCAM_Table4 = new My_CAM_Table4_NodeGroup(this);
            NodeCAM_TriggerZonePoints = new My_CAM_TriggerZonePoints_NodeGroup(this);
            NodeCAM_Camera_Objects = new My_CAM_Camera_Objects_NodeGroup(this);
            NodeCAM_Sub_Objects = new My_CAM_Sub_Objects_NodeGroup(this);
        }

        public My_CAM_Table1_NodeGroup NodeCAM_Table1 { get; private init; }
        public My_CAM_Table2_NodeGroup NodeCAM_Table2 { get; private init; }
        public My_CAM_Table3_NodeGroup NodeCAM_Table3 { get; private init; }
        public My_CAM_Table4_NodeGroup NodeCAM_Table4 { get; private init; }
        public My_CAM_TriggerZonePoints_NodeGroup NodeCAM_TriggerZonePoints { get; private init; }
        public My_CAM_Camera_Objects_NodeGroup NodeCAM_Camera_Objects { get; private init; }
        public My_CAM_Sub_Objects_NodeGroup NodeCAM_Sub_Objects { get; private init; }
        public ZFile_CAM_Archive FileCAM { get; set; }
    }
}

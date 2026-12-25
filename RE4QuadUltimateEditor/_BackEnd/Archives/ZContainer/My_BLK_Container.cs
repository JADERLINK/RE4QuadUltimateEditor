using Archives.AProject;
using Archives.ZFiles;
using Archives.ZNodes;

namespace Archives.ZContainer
{
    public class My_BLK_Container
    {
        public ProjectContainer CProject { get; private init; }

        public My_BLK_Container(ProjectContainer cProject)
        {
            CProject = cProject;
            NodeBLK_Table1 = new My_BLK_Table1_NodeGroup(this);
            NodeBLK_Table2 = new My_BLK_Table2_NodeGroup(this);
            NodeBLK_Table3 = new My_BLK_Table3_NodeGroup(this);
        }

        public My_BLK_Table1_NodeGroup NodeBLK_Table1 { get; private init; }
        public My_BLK_Table2_NodeGroup NodeBLK_Table2 { get; private init; }
        public My_BLK_Table3_NodeGroup NodeBLK_Table3 { get; private init; }
        public ZFile_BLK_Archive FileBLK { get; set; }
    }
}

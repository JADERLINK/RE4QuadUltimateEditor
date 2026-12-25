using Archives.AProject;
using Archives.ZFiles;
using Archives.ZNodes;

namespace Archives.ZContainer
{
    public class My_SAR_Container
    {
        public ProjectContainer CProject { get; private init; }

        public My_SAR_Container(ProjectContainer cProject)
        {
            CProject = cProject;
            NodeSAR = new My_SAR_NodeGroup(this);
        }

        public My_SAR_NodeGroup NodeSAR { get; private init; }
        public ZFile_SAR_Archive FileSAR { get; set; }
    }
}

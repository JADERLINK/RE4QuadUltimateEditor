using Archives.AProject;
using Archives.ZFiles;
using Archives.ZNodes;

namespace Archives.ZContainer
{
    public class My_DSE_Container
    {
        public ProjectContainer CProject { get; private init; }

        public My_DSE_Container(ProjectContainer cProject)
        {
            CProject = cProject;
            NodeDSE = new My_DSE_NodeGroup(this);
        }

        public My_DSE_NodeGroup NodeDSE { get; private init; }
        public ZFile_DSE_Archive FileDSE { get; set; }
    }
}

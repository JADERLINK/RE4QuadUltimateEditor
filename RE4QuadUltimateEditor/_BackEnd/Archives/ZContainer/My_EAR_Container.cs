using Archives.AProject;
using Archives.ZFiles;
using Archives.ZNodes;

namespace Archives.ZContainer
{
    public class My_EAR_Container
    {
        public ProjectContainer CProject { get; private init; }

        public My_EAR_Container(ProjectContainer cProject)
        {
            CProject = cProject;
            NodeEAR = new My_EAR_NodeGroup(this);
        }

        public My_EAR_NodeGroup NodeEAR { get; private init; }
        public ZFile_EAR_Group FileEAR { get; set; }
    }
}

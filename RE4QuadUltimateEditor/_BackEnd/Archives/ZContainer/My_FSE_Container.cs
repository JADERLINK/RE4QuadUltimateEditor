using Archives.AProject;
using Archives.ZFiles;
using Archives.ZNodes;

namespace Archives.ZContainer
{
    public class My_FSE_Container
    {
        public ProjectContainer CProject { get; private init; }

        public My_FSE_Container(ProjectContainer cProject)
        {
            CProject = cProject;
            NodeFSE = new My_FSE_NodeGroup(this);
        }

        public My_FSE_NodeGroup NodeFSE { get; private init; }
        public ZFile_FSE_Archive FileFSE { get; set; }

    }
}

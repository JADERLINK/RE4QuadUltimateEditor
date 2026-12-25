using Archives.AProject;
using Archives.ZFiles;
using Archives.ZNodes;

namespace Archives.ZContainer
{
    public class My_ESE_Container
    {
        public ProjectContainer CProject { get; private init; }

        public My_ESE_Container(ProjectContainer cProject)
        {
            CProject = cProject;
            NodeESE = new My_ESE_NodeGroup(this);
        }

        public My_ESE_NodeGroup NodeESE { get; private init; }
        public ZFile_ESE_Archive FileESE { get; set; }

    }
}

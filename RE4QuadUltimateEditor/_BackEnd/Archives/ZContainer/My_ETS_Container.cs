using Archives.AProject;
using Archives.ZFiles;
using Archives.ZNodes;

namespace Archives.ZContainer
{
    public class My_ETS_Container
    {
        public ProjectContainer CProject { get; private init; }

        public My_ETS_Container(ProjectContainer cProject)
        {
            CProject = cProject;
            NodeETS = new My_ETS_NodeGroup(this);
        }

        public My_ETS_NodeGroup NodeETS { get; private init; }
        public ZFile_ETS_Archive FileETS { get; set; }

    }
}

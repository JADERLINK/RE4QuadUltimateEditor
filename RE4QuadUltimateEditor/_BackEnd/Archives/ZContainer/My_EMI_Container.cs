using Archives.AProject;
using Archives.ZFiles;
using Archives.ZNodes;

namespace Archives.ZContainer
{
    public class My_EMI_Container
    {
        public ProjectContainer CProject { get; private init; }

        public My_EMI_Container(ProjectContainer cProject)
        {
            CProject = cProject;
            NodeEMI = new My_EMI_NodeGroup(this);
        }

        public My_EMI_NodeGroup NodeEMI { get; private init; }
        public ZFile_EMI_Archive FileEMI { get; set; }


    }
}

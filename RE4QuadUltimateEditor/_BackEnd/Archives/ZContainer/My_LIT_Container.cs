using Archives.AProject;
using Archives.ZFiles;
using Archives.ZNodes;

namespace Archives.ZContainer
{
    public class My_LIT_Container
    {
        public ProjectContainer CProject { get; private init; }

        public My_LIT_Container(ProjectContainer cProject)
        {
            CProject = cProject;
            NodeLIT_Groups = new My_LIT_Groups_NodeGroup(this);
            NodeLIT_Entrys = new My_LIT_Entrys_NodeGroup(this);
        }

        public ZFile_LIT_Archive FileLIT { get; set; }
        public My_LIT_Groups_NodeGroup NodeLIT_Groups { get; private init; }
        public My_LIT_Entrys_NodeGroup NodeLIT_Entrys { get; private init; }
    }
}

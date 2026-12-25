using Archives.AProject;
using Archives.ZFiles;
using Archives.ZNodes;

namespace Archives.ZContainer
{
    public class My_Special_Container
    {
        public ProjectContainer CProject { get; private init; }

        public My_Special_Container(ProjectContainer cProject)
        {
            CProject = cProject;
            NodeITA = new My_ITA_NodeGroup(this);
            NodeAEV = new My_AEV_NodeGroup(this);
            NodeEXTRAS = new My_Extra_NodeGroup(this);
            Extras = new ExtraGroup(cProject);
        }

        public My_AEV_NodeGroup NodeAEV { get; private init; }
        public My_ITA_NodeGroup NodeITA { get; private init; }
        public My_Extra_NodeGroup NodeEXTRAS { get; private init; }

        public ZFile_Special_Archive FileAEV { get; set; }
        public ZFile_Special_Archive FileITA { get; set; }
        public ExtraGroup Extras { get; private init; }

    }
}

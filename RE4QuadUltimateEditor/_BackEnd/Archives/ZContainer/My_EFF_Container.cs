using Archives.AProject;
using Archives.ZFiles;
using Archives.ZNodes;

namespace Archives.ZContainer
{
    public class My_EFF_Container
    {
        public ProjectContainer CProject { get; private init; }

        public My_EFF_Container(ProjectContainer cProject)
        {
            CProject = cProject;
            NodeEFF_Table0 = new My_EFF_Table0_NodeGroup(this);
            NodeEFF_Table1 = new My_EFF_Table1_NodeGroup(this);
            NodeEFF_Table2 = new My_EFF_Table2_NodeGroup(this);
            NodeEFF_Table3 = new My_EFF_Table3_NodeGroup(this);
            NodeEFF_Table4 = new My_EFF_Table4_NodeGroup(this);
            NodeEFF_Table6 = new My_EFF_Table6_NodeGroup(this);
            NodeEFF_Table7_Effect_0 = new My_EFF_EffectGroup7_NodeGroup(this);
            NodeEFF_Table8_Effect_1 = new My_EFF_EffectGroup8_NodeGroup(this);
            NodeEFF_EffectEntry = new My_EFF_EffectEntry_NodeGroup(this);
            NodeEFF_Table9 = new My_EFF_Table9Entry_NodeGroup(this);
        }


        public ZFile_EFFBLOB_Archive FileEFF { get; set; }
        public My_EFF_Table0_NodeGroup NodeEFF_Table0 { get; private init; }
        public My_EFF_Table1_NodeGroup NodeEFF_Table1 { get; private init; }
        public My_EFF_Table2_NodeGroup NodeEFF_Table2 { get; private init; }
        public My_EFF_Table3_NodeGroup NodeEFF_Table3 { get; private init; }
        public My_EFF_Table4_NodeGroup NodeEFF_Table4 { get; private init; }
        public My_EFF_Table6_NodeGroup NodeEFF_Table6 { get; private init; }
        public My_EFF_EffectGroup7_NodeGroup NodeEFF_Table7_Effect_0 { get; private init; }
        public My_EFF_EffectGroup8_NodeGroup NodeEFF_Table8_Effect_1 { get; private init; }
        public My_EFF_EffectEntry_NodeGroup NodeEFF_EffectEntry { get; private init; }
        public My_EFF_Table9Entry_NodeGroup NodeEFF_Table9 { get; private init; }
    }
}

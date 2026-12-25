using Archives.ZContainer;

namespace Archives.AProject
{
    public class ProjectContainer
    {
        private static uint ProjectCount = 0;

        public readonly (ProjectOrigin Origin, ProjectVersion Version) ProjectType;

        public uint ProjectID { get; }
        public string ProjectName { get; set; }
        public TreeView MyTreeView { get; }

        public int RoomSelectedINDEX { get; set; } = 0;

        public ProjectContainer((ProjectOrigin Origin, ProjectVersion Version) ProjectType)
        {
            ProjectID = ProjectCount;
            unchecked { ProjectCount++; }

            this.ProjectType = ProjectType;

            ProjectName = "Project " + ProjectID;

            switch (ProjectType.Version)
            {
                case ProjectVersion.BIG_ENDIAN:
                    ProjectName += " (BigEndian)";
                    break;
                case ProjectVersion.V2007_PS2:
                    ProjectName += " (2007/PS2)";
                    break;
                case ProjectVersion.UHD_VR:
                    ProjectName += " (UHD/VR)";
                    break;
                case ProjectVersion.PS4_NS:
                    ProjectName += " (PS4/NS)";
                    break;
            }

            MySpecial = new My_Special_Container(this);
            MyETS = new My_ETS_Container(this);
            MyDSE = new My_DSE_Container(this);
            MyEMI = new My_EMI_Container(this);
            MyESE = new My_ESE_Container(this);
            MyFSE = new My_FSE_Container(this);
            MyEAR = new My_EAR_Container(this);
            MySAR = new My_SAR_Container(this);
            MyLIT = new My_LIT_Container(this);
            MyEFF = new My_EFF_Container(this);
            MyCAM = new My_CAM_Container(this);
            MyBLK = new My_BLK_Container(this);

            MyTreeView = new TreeView();
            MyTreeView.Root.Add(SceneManager.MyESL.NodeESL);
            MyTreeView.Root.Add(MyETS.NodeETS);
            MyTreeView.Root.Add(MySpecial.NodeITA);
            MyTreeView.Root.Add(MySpecial.NodeAEV);
            MyTreeView.Root.Add(MySpecial.NodeEXTRAS);
            MyTreeView.Root.Add(MyDSE.NodeDSE);
            MyTreeView.Root.Add(MyFSE.NodeFSE);
            MyTreeView.Root.Add(MyEAR.NodeEAR);
            MyTreeView.Root.Add(MySAR.NodeSAR);
            MyTreeView.Root.Add(MyEMI.NodeEMI);
            MyTreeView.Root.Add(MyESE.NodeESE);
            MyTreeView.Root.Add(SceneManager.MyQuadCustom.NodeQuadCustom);
            MyTreeView.Root.Add(MyLIT.NodeLIT_Groups);
            MyTreeView.Root.Add(MyLIT.NodeLIT_Entrys);
            MyTreeView.Root.Add(MyCAM.NodeCAM_Table1);
            MyTreeView.Root.Add(MyCAM.NodeCAM_Table2);
            MyTreeView.Root.Add(MyCAM.NodeCAM_TriggerZonePoints);
            MyTreeView.Root.Add(MyCAM.NodeCAM_Table3);
            MyTreeView.Root.Add(MyCAM.NodeCAM_Camera_Objects);
            MyTreeView.Root.Add(MyCAM.NodeCAM_Sub_Objects);
            MyTreeView.Root.Add(MyCAM.NodeCAM_Table4);
            MyTreeView.Root.Add(MyEFF.NodeEFF_Table0);
            MyTreeView.Root.Add(MyEFF.NodeEFF_Table1);
            MyTreeView.Root.Add(MyEFF.NodeEFF_Table2);
            MyTreeView.Root.Add(MyEFF.NodeEFF_Table3);
            MyTreeView.Root.Add(MyEFF.NodeEFF_Table4);
            MyTreeView.Root.Add(MyEFF.NodeEFF_Table6);
            MyTreeView.Root.Add(MyEFF.NodeEFF_Table7_Effect_0);
            MyTreeView.Root.Add(MyEFF.NodeEFF_Table8_Effect_1);
            MyTreeView.Root.Add(MyEFF.NodeEFF_EffectEntry);
            MyTreeView.Root.Add(MyEFF.NodeEFF_Table9);
            MyTreeView.Root.Add(MyBLK.NodeBLK_Table1);
            MyTreeView.Root.Add(MyBLK.NodeBLK_Table2);
            MyTreeView.Root.Add(MyBLK.NodeBLK_Table3);
        }

        #region Conteiner de Arquivos mais os nodes
        public My_Special_Container MySpecial { get; }
        public My_ETS_Container MyETS { get; }
        public My_DSE_Container MyDSE { get; }
        public My_EMI_Container MyEMI { get; }
        public My_ESE_Container MyESE { get; }
        public My_FSE_Container MyFSE { get; }
        public My_EAR_Container MyEAR { get; }
        public My_SAR_Container MySAR { get; }
        public My_LIT_Container MyLIT { get; }
        public My_EFF_Container MyEFF { get; }
        public My_CAM_Container MyCAM { get; }
        public My_BLK_Container MyBLK { get; }

        #endregion

        #region Path Files, Diretorios dos arquivos
        public string FilePathETS = null;
        public string FilePathITA = null;
        public string FilePathAEV = null;
        public string FilePathDSE = null;
        public string FilePathFSE = null;
        public string FilePathSAR = null;
        public string FilePathEAR = null;
        public string FilePathEMI = null;
        public string FilePathESE = null;
        public string FilePathEFFBLOB = null;
        public string FilePathLIT = null;
        public string FilePathCAM = null;
        public string FilePathBLK = null;

        public string FilePathIDX = null;
        #endregion
    }

    public enum ProjectOrigin
    {
        NewEmptyProject,
        OpenWithSource,
    }

    public enum ProjectVersion
    {
        ALL_VERSION,
        BIG_ENDIAN,
        V2007_PS2,
        UHD_VR,
        PS4_NS,
    }
}

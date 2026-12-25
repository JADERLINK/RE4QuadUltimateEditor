using System;
using System.Collections.Generic;
using System.Linq;
using ViewerBase;
using System.IO;
using RE4_SMX_TOOL;
using JADERLINK_MODEL_VIEWER.src.Nodes;
using SimpleEndianBinaryIO;
using OpenTK.Mathematics;

namespace JADERLINK_MODEL_VIEWER.src
{
    class LoadSMX
    {
        private ModelGroup modelGroup;
        private ScenarioNodeGroup sng;
        private Endianness _endianness;
        private bool _isPs2;

        public LoadSMX(ModelGroup modelGroup, ScenarioNodeGroup sng, Endianness endianness, bool isPs2)
        {
            this.modelGroup = modelGroup;
            this.sng = sng;
            _endianness = endianness;
            _isPs2 = isPs2;
        }

        public void LoadSmx(string SmxPath)
        {
            List<SMX> smxList = new List<SMX>();
            FileInfo fileInfo = new FileInfo(SmxPath);

            FileStream smxStream = null;

            try
            {
                smxStream = fileInfo.OpenRead();
                var lines = SMXextract.Extract(smxStream);
                smxList = SMXextract.ToSmx(lines, _endianness, _isPs2);
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                smxStream?.Close(); 
            }

            if (smxList.Count != 0)
            {
                string Nodekey = "SMXFILE";

                var node = sng.Nodes.Find(Nodekey, false).FirstOrDefault();
                ((NodeItem)node)?.Responsibility.ReleaseResponsibilities();
                node?.Remove();

                string smxName = fileInfo.Name.ToUpperInvariant();
                SmxGroup smxGroup = new SmxGroup(smxName);

                foreach (var smx in smxList)
                {
                    SmxEntry entry = new SmxEntry();
                    entry.SMX_ID = smx.UseSMXID;
                    entry.OpacityHierarchy = smx.OpacityHierarchy;
                    entry.AlphaHierarchy = smx.AlphaHierarchy;
                    entry.SmxColor = new Vector4(smx.ColorRGB[0] / 255f, smx.ColorRGB[1] / 255f, smx.ColorRGB[2] / 255f, 1f);
                    if (entry.SmxColor.X == 0 && entry.SmxColor.Y == 0 && entry.SmxColor.Z == 0)
                    {
                        entry.SmxColor = new Vector4(1f, 1f, 1f, 1f);
                    }

                    entry.FaceCulling = SmxFaceCulling.OnlyFront;
                    if (smx.FaceCulling == 0x01)
                    {
                        entry.FaceCulling = SmxFaceCulling.OnlyBack;
                    }
                    else if (smx.FaceCulling == 0x02)
                    {
                        entry.FaceCulling = SmxFaceCulling.FrontAndBack;
                    }

                    if (!smxGroup.SmxEntries.ContainsKey(smx.UseSMXID))
                    {
                        smxGroup.SmxEntries.Add(smx.UseSMXID, entry);
                    }
                }

                modelGroup.AddSmxGroup(smxGroup);

                ResponsibilityContainer RContainer = new ResponsibilityContainer();
                SMX_Representation smx_representation = new SMX_Representation(smxName);
                SmxResponsibility smxResponsibility = new SmxResponsibility(modelGroup, smx_representation);
                RContainer.Add(smxResponsibility);

                NodeScenario nodeScenario = new NodeScenario();
                nodeScenario.Name = Nodekey;
                nodeScenario.Text = smxName;
                nodeScenario.Responsibility = RContainer;
                sng.Nodes.Add(nodeScenario);
            }


        }
    }
}

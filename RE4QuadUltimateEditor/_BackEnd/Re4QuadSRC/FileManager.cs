using Archives.AProject;
using Archives.Others;
using Archives.ZFiles;
using Archives.ZFiles.EFF;
using Archives.ZNodes;
using Archives.ZStructs;
using Re4QuadSRC.Enums;
using SimpleEndianBinaryIO;
using SimpleEndianTypes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Re4QuadSRC
{
    /// <summary>
    /// Classe responsavel por toda a manipulação de carregar e salvar arquivos
    /// </summary>
    public static class FileManager
    {
        #region loadFile
        public static void LoadFileESL(Stream file, Endianness endianness)
        {
            SceneManager.MyESL.NodeESL.Items.Clear();
            SceneManager.MyESL.FileESL = null;

            // carrega o arquivo
            ZFile_ESL_Archive esl = new ZFile_ESL_Archive(endianness);
            ushort i = 0;
            while (i < 256)
            {
                byte[] res = new byte[32];
                int readedAmount = file.Read(res, 0, 32);
                esl.Lines.Add(i, new My_ESL_LineEntry(i, endianness, res));
                i++;

                if (readedAmount < 32)
                {
                    break;
                }
            }

            if (i < 256)
            {
                while (i < 256)
                {
                    esl.Lines.Add(i, new My_ESL_LineEntry(i, endianness, new byte[32]));
                    i++;
                }
            }

            if (file.Length > 8192)
            {
                esl.EndFile = new byte[file.Length - 8192];
                file.Read(esl.EndFile, 0, (int)file.Length - 8192);
            }

            SceneManager.MyESL.FileESL = esl;

            // carregou novo arquivo
            // atualiza node

            List<ObjectNode> Items = new List<ObjectNode>();
            for (ushort iN = 0; iN < 256; iN++)
            {
                ObjectNode o = ObjectNode.CreateNewInstance(GroupType.ESL, iN, SceneManager.MyESL.NodeESL);
                Items.Add(o);
            }
            SceneManager.MyESL.NodeESL.Items.AddRange(Items);
            GC.Collect();
        }

        public static void LoadFileETS(ProjectContainer proj, Stream file, IsRe4Version3 version)
        {
            switch (version)
            {
                case IsRe4Version3.BIG_ENDIAN:
                    LoadFileETS_ALL(proj, file, IsRe4Version3.BIG_ENDIAN, Endianness.BigEndian, 40);
                    break;
                case IsRe4Version3.UHD_PS4NS:
                    LoadFileETS_ALL(proj, file, IsRe4Version3.UHD_PS4NS, Endianness.LittleEndian, 40);
                    break;
                case IsRe4Version3.V2007PS2:
                    LoadFileETS_ALL(proj, file, IsRe4Version3.V2007PS2, Endianness.LittleEndian, 64);
                    break;
            }
        }

        private static void LoadFileETS_ALL(ProjectContainer proj, Stream file, IsRe4Version3 version, Endianness endianness, int LineLength)
        {
            proj.MyETS.NodeETS.Items.Clear();
            proj.MyETS.FileETS = null;

            // carrega o arquivo
            ZFile_ETS_Archive ets = new ZFile_ETS_Archive(proj, version, endianness);
            byte[] header = new byte[16];
            file.Read(header, 0, 16);
            ushort Amount = EndianBitConverter.ToUInt16(header, 0x00, endianness);
            ets.StartFile = header;

            if (Amount > ZFileConsts.AmountLimit_ETS)
            {
                Amount = ZFileConsts.AmountLimit_ETS;
                byte[] b = EndianBitConverter.GetBytes(Amount, endianness);
                ets.StartFile[0x00] = b[0];
                ets.StartFile[0x01] = b[1];
            }

            ushort i = 0;
            while (i < Amount)
            {
                byte[] res = new byte[LineLength];
                int readedAmount = file.Read(res, 0, LineLength);
                ets.Lines.Add(i, new My_ETS_LineEntry(i, version, endianness, res));
                i++;

                if (readedAmount < LineLength)
                {
                    break;
                }
            }

            if (i < Amount)
            {
                while (i < Amount)
                {
                    ets.Lines.Add(i, new My_ETS_LineEntry(i, version, endianness, new byte[LineLength]));
                    i++;
                }
            }

            ets.IdForNewLine = i;
            ets.CreateNewETS_ID_List();
            proj.MyETS.FileETS = ets;

            // carregou novo arquivo
            // atualiza node

            List<ObjectNode> Items = new List<ObjectNode>();
            for (ushort iN = 0; iN < Amount; iN++)
            {
                ObjectNode o = ObjectNode.CreateNewInstance(GroupType.ETS, iN, proj.MyETS.NodeETS);
                Items.Add(o);
            }
            proj.MyETS.NodeETS.Items.AddRange(Items);
            GC.Collect();
        }

        public static void LoadFileITA(ProjectContainer proj, Stream file, IsRe4Version4 version)
        {
            switch (version)
            {
                case IsRe4Version4.BIG_ENDIAN:
                    LoadFileITA_ALL(proj, file, IsRe4Version4.BIG_ENDIAN, Endianness.BigEndian, 156);
                    break;
                case IsRe4Version4.UHD:
                    LoadFileITA_ALL(proj, file, IsRe4Version4.UHD, Endianness.LittleEndian, 156);
                    break;
                case IsRe4Version4.PS4NS:
                    LoadFileITA_ALL(proj, file, IsRe4Version4.PS4NS, Endianness.LittleEndian, 184);
                    break;
                case IsRe4Version4.V2007PS2:
                    LoadFileITA_ALL(proj, file, IsRe4Version4.V2007PS2, Endianness.LittleEndian, 176);
                    break;
            }
        }

        private static void LoadFileITA_ALL(ProjectContainer proj, Stream file, IsRe4Version4 version, Endianness endianness, int LineLength)
        {
            proj.MySpecial.NodeITA.Items.Clear();
            proj.MySpecial.FileITA = null;
            proj.MySpecial.Extras.ClearITAs();

            ZFile_Special_Archive ita = new ZFile_Special_Archive(proj, version, SpecialFileFormat.ITA, endianness);

            byte[] header = new byte[16];
            file.Read(header, 0, 16);
            ushort Amount = EndianBitConverter.ToUInt16(header, 0x06, endianness);
            ita.StartFile = header;

            if (Amount > ZFileConsts.AmountLimit_ITA)
            {
                Amount = ZFileConsts.AmountLimit_ITA;
                byte[] b = EndianBitConverter.GetBytes(Amount, endianness);
                ita.StartFile[0x06] = b[0];
                ita.StartFile[0x07] = b[1];
            }

            ushort i = 0;
            while (i < Amount)
            {
                byte[] res = new byte[LineLength];
                int readedAmount = file.Read(res, 0, LineLength);
                ita.Lines.Add(i, new My_Special_LineEntry(i, endianness, SpecialFileFormat.ITA, version, res));
                i++;

                if (readedAmount < LineLength)
                {
                    break;
                }
            }

            if (i < Amount)
            {
                while (i < Amount)
                {
                    ita.Lines.Add(i, new My_Special_LineEntry(i, endianness, SpecialFileFormat.ITA, version, new byte[LineLength]));
                    i++;
                }
            }

            ita.IdForNewLine = i;
            ita.SetStartIdexContent();

            proj.MySpecial.FileITA = ita;
            proj.MySpecial.Extras.SetStartRefInteractionTypeContent();

            List<ObjectNode> Items = new List<ObjectNode>();
            for (ushort iN = 0; iN < Amount; iN++)
            {
                ObjectNode o = ObjectNode.CreateNewInstance(GroupType.ITA, iN, proj.MySpecial.NodeITA);
                Items.Add(o);
            }
            proj.MySpecial.NodeITA.Items.AddRange(Items);
            proj.MySpecial.Extras.AddITAs();
            GC.Collect();
        }

        public static void LoadFileAEV(ProjectContainer proj, Stream file, IsRe4Version4 version)
        {
            switch (version)
            {
                case IsRe4Version4.BIG_ENDIAN:
                    LoadFileAEV_ALL(proj, file, IsRe4Version4.BIG_ENDIAN, Endianness.BigEndian, 156);
                    break;
                case IsRe4Version4.UHD:
                    LoadFileAEV_ALL(proj, file, IsRe4Version4.UHD, Endianness.LittleEndian, 156);
                    break;
                case IsRe4Version4.PS4NS:
                    LoadFileAEV_ALL(proj, file, IsRe4Version4.PS4NS, Endianness.LittleEndian, 240);
                    break;
                case IsRe4Version4.V2007PS2:
                    LoadFileAEV_ALL(proj, file, IsRe4Version4.V2007PS2, Endianness.LittleEndian, 160);
                    break;
            }
        }

        private static void LoadFileAEV_ALL(ProjectContainer proj, Stream file, IsRe4Version4 version, Endianness endianness, int LineLength)
        {
            proj.MySpecial.NodeAEV.Items.Clear();
            proj.MySpecial.FileAEV = null;
            proj.MySpecial.Extras.ClearAll();

            ZFile_Special_Archive aev = new ZFile_Special_Archive(proj, version, SpecialFileFormat.AEV, endianness);

            byte[] header = new byte[16];
            file.Read(header, 0, 16);
            ushort Amount = EndianBitConverter.ToUInt16(header, 0x06, endianness);
            aev.StartFile = header;

            if (Amount > ZFileConsts.AmountLimit_AEV)
            {
                Amount = ZFileConsts.AmountLimit_AEV;
                byte[] b = EndianBitConverter.GetBytes(Amount, endianness);
                aev.StartFile[0x06] = b[0];
                aev.StartFile[0x07] = b[1];
            }

            ushort i = 0;
            while (i < Amount)
            {
                byte[] res = new byte[LineLength];
                int readedAmount = file.Read(res, 0, LineLength);
                aev.Lines.Add(i, new My_Special_LineEntry(i, endianness, SpecialFileFormat.AEV, version, res));
                i++;

                if (readedAmount < LineLength)
                {
                    break;
                }
            }

            if (i < Amount)
            {
                while (i < Amount)
                {
                    aev.Lines.Add(i, new My_Special_LineEntry(i, endianness, SpecialFileFormat.AEV, version, new byte[LineLength]));
                    i++;
                }
            }

            aev.IdForNewLine = i;
            aev.SetStartIdexContent();

            proj.MySpecial.FileAEV = aev;
            proj.MySpecial.Extras.SetStartRefInteractionTypeContent();

            List<ObjectNode> Items = new List<ObjectNode>();
            for (ushort iN = 0; iN < Amount; iN++)
            {
                ObjectNode o = ObjectNode.CreateNewInstance(GroupType.AEV, iN, proj.MySpecial.NodeAEV);
                Items.Add(o);
            }
            proj.MySpecial.NodeAEV.Items.AddRange(Items);
            proj.MySpecial.Extras.AddAll();
            GC.Collect();
        }

        public static void LoadFileDSE(ProjectContainer proj, Stream file, Endianness endianness)
        {
            proj.MyDSE.FileDSE = null;
            proj.MyDSE.NodeDSE.Items.Clear();

            EndianBinaryReader br = new EndianBinaryReader(file, endianness);

            ZFile_DSE_Archive dse = new ZFile_DSE_Archive(endianness);
            uint Amount = br.ReadUInt32();

            if (Amount > ZFileConsts.AmountLimit_DSE)
            {
                Amount = ZFileConsts.AmountLimit_DSE;
            }

            ushort i = 0;
            while (i < Amount)
            {
                byte[] res = new byte[12];
                int readedAmount = file.Read(res, 0, 12);
                dse.Lines.Add(i, new My_DSE_LineEntry(i, endianness, res));
                i++;

                if (readedAmount < 12)
                {
                    break;
                }
            }

            if (i < Amount)
            {
                while (i < Amount)
                {
                    dse.Lines.Add(i, new My_DSE_LineEntry(i, endianness, new byte[12]));
                    i++;
                }
            }

            dse.IdForNewLine = i;
            proj.MyDSE.FileDSE = dse;

            List<ObjectNode> Items = new List<ObjectNode>();
            for (ushort iN = 0; iN < Amount; iN++)
            {
                ObjectNode o = ObjectNode.CreateNewInstance(GroupType.DSE, iN, proj.MyDSE.NodeDSE);
                Items.Add(o);
            }
            proj.MyDSE.NodeDSE.Items.AddRange(Items);
            GC.Collect();
        }

        public static void LoadFileFSE(ProjectContainer proj, Stream file, Endianness endianness)
        {
            proj.MyFSE.NodeFSE.Items.Clear();
            proj.MyFSE.FileFSE = null;

            ZFile_FSE_Archive fse = new ZFile_FSE_Archive(endianness);

            byte[] header = new byte[16];
            file.Read(header, 0, 16);
            ushort Amount = EndianBitConverter.ToUInt16(header, 0x06, endianness);
            fse.StartFile = header;

            if (Amount > ZFileConsts.AmountLimit_FSE)
            {
                Amount = ZFileConsts.AmountLimit_FSE;
                byte[] b = EndianBitConverter.GetBytes(Amount, endianness);
                fse.StartFile[0x06] = b[0];
                fse.StartFile[0x07] = b[1];
            }

            ushort i = 0;
            while (i < Amount)
            {
                byte[] res = new byte[132];
                int readedAmount = file.Read(res, 0, 132);
                fse.Lines.Add(i, new My_FSE_LineEntry(i, endianness, res));
                i++;

                if (readedAmount < 132)
                {
                    break;
                }
            }

            if (i < Amount)
            {
                while (i < Amount)
                {
                    fse.Lines.Add(i, new My_FSE_LineEntry(i, endianness, new byte[132]));
                    i++;
                }
            }

            fse.IdForNewLine = i;

            proj.MyFSE.FileFSE = fse;

            List<ObjectNode> Items = new List<ObjectNode>();
            for (ushort iN = 0; iN < Amount; iN++)
            {
                ObjectNode o = ObjectNode.CreateNewInstance(GroupType.FSE, iN, proj.MyFSE.NodeFSE);
                Items.Add(o);
            }
            proj.MyFSE.NodeFSE.Items.AddRange(Items);
            GC.Collect();
        }

        public static void LoadFileSAR(ProjectContainer proj, Stream file, Endianness endianness)
        {
            proj.MySAR.NodeSAR.Items.Clear();
            proj.MySAR.FileSAR = null;

            ZFile_SAR_Archive sar = new ZFile_SAR_Archive(endianness);

            byte[] header = new byte[16];
            file.Read(header, 0, 16);
            ushort Amount = (ushort)EndianBitConverter.ToUInt32(header, 0x00, endianness);
            sar.StartFile = header;

            if (Amount > ZFileConsts.AmountLimit_SAR)
            {
                Amount = ZFileConsts.AmountLimit_SAR;
                byte[] b = EndianBitConverter.GetBytes((uint)Amount, endianness);
                sar.StartFile[0x00] = b[0];
                sar.StartFile[0x01] = b[1];
                sar.StartFile[0x02] = b[2];
                sar.StartFile[0x03] = b[3];
            }


            ushort i = 0;
            while (i < Amount)
            {
                byte[] res = new byte[216];
                int readedAmount = file.Read(res, 0, 216);
                sar.Lines.Add(i, new My_SAR_LineEntry(i, endianness, res));
                i++;

                if (readedAmount < 216)
                {
                    break;
                }
            }

            if (i < Amount)
            {
                while (i < Amount)
                {
                    sar.Lines.Add(i, new My_SAR_LineEntry(i, endianness, new byte[216]));
                    i++;
                }
            }

            sar.IdForNewLine = i;

            proj.MySAR.FileSAR = sar;
            List<ObjectNode> Items = new List<ObjectNode>();
            for (ushort iN = 0; iN < Amount; iN++)
            {
                ObjectNode o = ObjectNode.CreateNewInstance(GroupType.SAR, iN, proj.MySAR.NodeSAR);
                Items.Add(o);
            }
            proj.MySAR.NodeSAR.Items.AddRange(Items);
            GC.Collect();
        }

        public static void LoadFileEAR(ProjectContainer proj, Stream file, Endianness endianness)
        {
            proj.MyEAR.NodeEAR.Items.Clear();
            proj.MyEAR.FileEAR = null;

            ZFile_EAR_Group ear = new ZFile_EAR_Group(endianness);

            byte[] header = new byte[16];
            file.Read(header, 0, 16);
            ushort Amount = (ushort)EndianBitConverter.ToUInt32(header, 0x00, endianness);
            ear.StartFile = header;

            if (Amount > ZFileConsts.AmountLimit_EAR)
            {
                Amount = ZFileConsts.AmountLimit_EAR;
                byte[] b = EndianBitConverter.GetBytes((uint)Amount, endianness);
                ear.StartFile[0x00] = b[0];
                ear.StartFile[0x01] = b[1];
                ear.StartFile[0x02] = b[2];
                ear.StartFile[0x03] = b[3];
            }

            ushort i = 0;
            while (i < Amount)
            {
                byte[] res = new byte[152];
                int readedAmount = file.Read(res, 0, 152);
                ear.Lines.Add(i, new My_EAR_LineEntry(i, endianness, res));
                i++;

                if (readedAmount < 152)
                {
                    break;
                }
            }

            if (i < Amount)
            {
                while (i < Amount)
                {
                    ear.Lines.Add(i, new My_EAR_LineEntry(i, endianness, new byte[152]));
                    i++;
                }
            }

            ear.IdForNewLine = i;


            proj.MyEAR.FileEAR = ear;
            List<ObjectNode> Items = new List<ObjectNode>();
            for (ushort iN = 0; iN < Amount; iN++)
            {
                ObjectNode o = ObjectNode.CreateNewInstance(GroupType.EAR, iN, proj.MyEAR.NodeEAR);
                Items.Add(o);
            }
            proj.MyEAR.NodeEAR.Items.AddRange(Items);
            GC.Collect();
        }

        public static void LoadFileEMI(ProjectContainer proj, Stream file, IsRe4Version3 version)
        {
            proj.MyEMI.NodeEMI.Items.Clear();
            proj.MyEMI.FileEMI = null;

            Endianness endianness = version == IsRe4Version3.BIG_ENDIAN ? Endianness.BigEndian : Endianness.LittleEndian;

            ZFile_EMI_Archive emi = new ZFile_EMI_Archive(version, endianness);

            byte[] header = new byte[0];
            if (version == IsRe4Version3.V2007PS2)
            {
                header = new byte[16];
            }
            else
            {
                header = new byte[8];
            }

            file.Read(header, 0, header.Length);
            ushort Amount = (ushort)EndianBitConverter.ToUInt32(header, 0x00, endianness);
            emi.StartFile = header;

            if (Amount > ZFileConsts.AmountLimit_EMI)
            {
                Amount = ZFileConsts.AmountLimit_EMI;
                byte[] b = EndianBitConverter.GetBytes((uint)Amount, endianness);
                emi.StartFile[0x00] = b[0];
                emi.StartFile[0x01] = b[1];
                emi.StartFile[0x02] = b[2];
                emi.StartFile[0x03] = b[3];
            }

            ushort i = 0;
            while (i < Amount)
            {
                byte[] res = new byte[64];
                int readedAmount = file.Read(res, 0, 64);
                emi.Lines.Add(i, new My_EMI_LineEntry(i, version, endianness, res));
                i++;

                if (readedAmount < 64)
                {
                    break;
                }
            }

            if (i < Amount)
            {
                while (i < Amount)
                {
                    emi.Lines.Add(i, new My_EMI_LineEntry(i, version, endianness, new byte[64]));
                    i++;
                }
            }

            emi.IdForNewLine = i;

            proj.MyEMI.FileEMI = emi;
            List<ObjectNode> Items = new List<ObjectNode>();
            for (ushort iN = 0; iN < Amount; iN++)
            {
                ObjectNode o = ObjectNode.CreateNewInstance(GroupType.EMI, iN, proj.MyEMI.NodeEMI);
                Items.Add(o);
            }
            proj.MyEMI.NodeEMI.Items.AddRange(Items);
            GC.Collect();
        }

        public static void LoadFileESE(ProjectContainer proj, Stream file, IsRe4Version3 version)
        {
            switch (version)
            {
                case IsRe4Version3.BIG_ENDIAN:
                    LoadFileESE_ALL(proj, file, IsRe4Version3.BIG_ENDIAN, Endianness.BigEndian, 44);
                    break;
                case IsRe4Version3.V2007PS2:
                    LoadFileESE_ALL(proj, file, IsRe4Version3.V2007PS2, Endianness.LittleEndian, 48);
                    break;
                case IsRe4Version3.UHD_PS4NS:
                    LoadFileESE_ALL(proj, file, IsRe4Version3.UHD_PS4NS, Endianness.LittleEndian, 44);
                    break;
            }
        }

        private static void LoadFileESE_ALL(ProjectContainer proj, Stream file, IsRe4Version3 version, Endianness endianness, int LineLength)
        {
            proj.MyESE.NodeESE.Items.Clear();
            proj.MyESE.FileESE = null;

            ZFile_ESE_Archive ese = new ZFile_ESE_Archive(version, endianness);

            byte[] header = new byte[16];
            file.Read(header, 0, 16);
            ushort Amount = EndianBitConverter.ToUInt16(header, 0x06, endianness);
            ese.StartFile = header;

            if (Amount > ZFileConsts.AmountLimit_ESE)
            {
                Amount = ZFileConsts.AmountLimit_ESE;
                byte[] b = EndianBitConverter.GetBytes(Amount, endianness);
                ese.StartFile[0x06] = b[0];
                ese.StartFile[0x07] = b[1];
            }

            ushort i = 0;
            while (i < Amount)
            {
                byte[] res = new byte[LineLength];
                int readedAmount = file.Read(res, 0, LineLength);
                ese.Lines.Add(i, new My_ESE_LineEntry(i, version, endianness, res));
                i++;

                if (readedAmount < LineLength)
                {
                    break;
                }
            }

            if (i < Amount)
            {
                while (i < Amount)
                {
                    ese.Lines.Add(i, new My_ESE_LineEntry(i, version, endianness, new byte[LineLength]));
                    i++;
                }
            }

            ese.IdForNewLine = i;


            proj.MyESE.FileESE = ese;

            List<ObjectNode> Items = new List<ObjectNode>();
            for (ushort iN = 0; iN < Amount; iN++)
            {
                ObjectNode o = ObjectNode.CreateNewInstance(GroupType.ESE, iN, proj.MyESE.NodeESE);
                Items.Add(o);
            }
            proj.MyESE.NodeESE.Items.AddRange(Items);
            GC.Collect();
        }

        public static void LoadFileQuadCustom(Stream file)
        {
            SceneManager.MyQuadCustom.NodeQuadCustom.Items.Clear();
            SceneManager.MyQuadCustom.FileQuadCustom = null;

            byte[] header = new byte[32];
            file.Read(header, 0, 32);
            string sHeader = Encoding.UTF8.GetString(header.Take(16).ToArray());
            string sVersion = Encoding.UTF8.GetString(header.Skip(16).Take(4).ToArray());
            if (!sHeader.Contains("QUADCUSTOM BIN"))
            {
                return;
            }
            if (!sVersion.Contains("V001"))
            {
                return;
            }

            File_QuadCustom quad = new File_QuadCustom();
            ushort Amount = BitConverter.ToUInt16(header, 0x1E);
            ushort LineArrayLength = BitConverter.ToUInt16(header, 0x1C);

            if (Amount > ZFileConsts.AmountLimit_QuadCustom)
            {
                Amount = ZFileConsts.AmountLimit_QuadCustom;
            }

            ushort i = 0;
            while (i < Amount)
            {
                byte[] res = new byte[LineArrayLength];
                file.Read(res, 0, LineArrayLength);
                if (res.Length > ZFileConsts.QuadCustomLineArrayLength)
                {
                    res = res.Take(ZFileConsts.QuadCustomLineArrayLength).ToArray();
                }
                else if (res.Length < ZFileConsts.QuadCustomLineArrayLength)
                {
                    byte[] nres = new byte[ZFileConsts.QuadCustomLineArrayLength];
                    res.CopyTo(nres, 0);
                    res = nres;
                }
                quad.Lines.Add(i, new QuadCustom_LineEntry(i, res));
                i++;

                if (file.Position >= file.Length)
                {
                    break;
                }
            }

            if (i < Amount)
            {
                while (i < Amount)
                {
                    quad.Lines.Add(i, new QuadCustom_LineEntry(i, new byte[ZFileConsts.QuadCustomLineArrayLength]));
                    i++;
                }
            }


            ushort j = 0;
            while (j < Amount)
            {
                byte[] bLength = new byte[2];
                file.Read(bLength, 0, 2);
                ushort uLength = BitConverter.ToUInt16(bLength, 0);

                byte[] bText = new byte[uLength];
                file.Read(bText, 0, uLength);

                if (bText.Length > ZFileConsts.QuadCustomTextLength)
                {
                    bText = bText.Take(ZFileConsts.QuadCustomTextLength).ToArray();
                }

                Utf8ToWrite utf8 = new Utf8ToWrite(ZFileConsts.QuadCustomTextLength + 1);
                utf8.WriteText(bText);
                quad.Texts.Add(j, utf8);
                j++;

                if (file.Position >= file.Length)
                {
                    break;
                }
            }

            if (j < Amount)
            {
                while (j < Amount)
                {
                    Utf8ToWrite utf8 = new Utf8ToWrite(ZFileConsts.QuadCustomTextLength + 1);
                    utf8.WriteText("Unnamed Object ").WriteDec(j);
                    quad.Texts.Add(j, utf8);
                    j++;
                }
            }

            quad.IdForNewLine = i;


            SceneManager.MyQuadCustom.FileQuadCustom = quad;

            List<ObjectNode> Items = new List<ObjectNode>();
            for (ushort iN = 0; iN < Amount; iN++)
            {
                ObjectNode o = ObjectNode.CreateNewInstance(GroupType.QUAD_CUSTOM, iN, SceneManager.MyQuadCustom.NodeQuadCustom);
                Items.Add(o);
            }
            SceneManager.MyQuadCustom.NodeQuadCustom.Items.AddRange(Items);
            GC.Collect();
        }

        public static void LoadFileEFFBLOB(ProjectContainer proj, Stream file, Endianness endianness)
        {
            proj.MyEFF.NodeEFF_Table0.Items.Clear();
            proj.MyEFF.NodeEFF_Table1.Items.Clear();
            proj.MyEFF.NodeEFF_Table2.Items.Clear();
            proj.MyEFF.NodeEFF_Table3.Items.Clear();
            proj.MyEFF.NodeEFF_Table4.Items.Clear();
            proj.MyEFF.NodeEFF_Table6.Items.Clear();
            proj.MyEFF.NodeEFF_Table7_Effect_0.Items.Clear();
            proj.MyEFF.NodeEFF_Table8_Effect_1.Items.Clear();
            proj.MyEFF.NodeEFF_EffectEntry.Items.Clear();
            proj.MyEFF.NodeEFF_Table9.Items.Clear();
            proj.MyEFF.FileEFF = null;

            var br = new EndianBinaryReader(file, endianness);
            var tables = EFF_SPLIT.Extract.ExtractFile(br, endianness);

            ZFile_EFFBLOB_Archive eff = new ZFile_EFFBLOB_Archive(endianness, proj.MyEFF);

            // table 0
            ushort it0 = 0;
            for (int i = 0; i < tables.Table00.Entries.Length && i < ZFileConsts.AmountLimit_EFF_Table0; i++)
            {
                eff._Table0.TableLines.Add(it0, (new EffTable0_LineEntry(it0, endianness, tables.Table00.Entries[i].Value), (ushort)i));
                it0++;
            }
            eff._Table0.IdForNewLine = it0;

            // table 1
            ushort it1 = 0;
            for (int i = 0; i < tables.Table01.Entries.Length && i < ZFileConsts.AmountLimit_EFF_Table1; i++)
            {
                eff._Table1.TableLines.Add(it1, (new EffTable1_LineEntry(it1, endianness, tables.Table01.Entries[i].Value), (ushort)i));
                it1++;
            }
            eff._Table1.IdForNewLine = it1;

            // table 2
            ushort it2 = 0;
            for (int i = 0; i < tables.Table02.Entries.Length && i < ZFileConsts.AmountLimit_EFF_Table2; i++)
            {
                eff._Table2.TableLines.Add(it2, (new EffTable2_LineEntry(it2, endianness, tables.Table02.Entries[i].Value), (ushort)i));
                it2++;
            }
            eff._Table2.IdForNewLine = it2;

            // table 3
            ushort it3 = 0;
            for (int i = 0; i < tables.Table03.Entries.Length && i < ZFileConsts.AmountLimit_EFF_Table3; i++)
            {
                eff._Table3.TableLines.Add(it3, (new EffTable3_LineEntry(it3, endianness, tables.Table03.Entries[i].Value), (ushort)i));
                it3++;
            }
            eff._Table3.IdForNewLine = it3;

            // table 4
            ushort it4 = 0;
            for (int i = 0; i < tables.Table04.Entries.Length && i < ZFileConsts.AmountLimit_EFF_Table4; i++)
            {
                eff._Table4.TableLines.Add(it4, (new EffTable4_LineEntry(it4, endianness, tables.Table04.Entries[i].Value), (ushort)i));
                it4++;
            }
            eff._Table4.IdForNewLine = it4;

            // table 6
            ushort it6 = 0;
            for (int i = 0; i < tables.Table06.Entries.Length && i < ZFileConsts.AmountLimit_EFF_Table6; i++)
            {
                eff._Table6.TableLines.Add(it6, (new EffTable6_LineEntry(it6, endianness, tables.Table06.Entries[i].Value), (ushort)i));
                it6++;
            }
            eff._Table6.IdForNewLine = it6;

            //Effect entry e Effect Groups, table 7 e table 8
            ushort iEffectEntry = 0;
            ushort it7 = 0;
            ushort it8 = 0;

            for (int i = 0; i < tables.Table07_Effect_0_Type.Groups.Length && i < ZFileConsts.AmountLimit_EFF_Table7and8; i++)
            {
                eff._Table7_Effect0_Group.Table_Effect_Group.Add(it7, (new EffTableEffectGroup_LineEntry(it7, endianness, tables.Table07_Effect_0_Type.Groups[i].Header.Skip(2).ToArray()), (ushort)i));
                it7++;

                for (int j = 0; j < tables.Table07_Effect_0_Type.Groups[i].Entries.Length; j++)
                {
                    if (iEffectEntry > ZFileConsts.AmountLimit_EFF_EffectEntry)
                    {
                        break;
                    }

                    eff._TableEffectEntry.EffectEntry.Add(iEffectEntry, (new EffTableEffectEntry_LineEntry(iEffectEntry, endianness, tables.Table07_Effect_0_Type.Groups[i].Entries[j].Value), (ushort)j, (ushort)i, EffectEntryTableID.Table7));
                    iEffectEntry++;
                }
            }

            for (int i = 0; i < tables.Table08_Effect_1_Type.Groups.Length && i < ZFileConsts.AmountLimit_EFF_Table7and8; i++)
            {
                eff._Table8_Effect1_Group.Table_Effect_Group.Add(it8, (new EffTableEffectGroup_LineEntry(it8, endianness, tables.Table08_Effect_1_Type.Groups[i].Header.Skip(2).ToArray()), (ushort)i));
                it8++;

                for (int j = 0; j < tables.Table08_Effect_1_Type.Groups[i].Entries.Length; j++)
                {
                    if (iEffectEntry > ZFileConsts.AmountLimit_EFF_EffectEntry)
                    {
                        break;
                    }

                    eff._TableEffectEntry.EffectEntry.Add(iEffectEntry, (new EffTableEffectEntry_LineEntry(iEffectEntry, endianness, tables.Table08_Effect_1_Type.Groups[i].Entries[j].Value), (ushort)j, (ushort)i, EffectEntryTableID.Table8));
                    iEffectEntry++;
                }
            }

            eff._Table7_Effect0_Group.IdForNewLine = it7;
            eff._Table8_Effect1_Group.IdForNewLine = it8;
            eff._TableEffectEntry.IdForNewLine = iEffectEntry;

            //table 9
            ushort it9 = 0;
            for (int i = 0; i < tables.Table09.Entries.Length && i < ZFileConsts.AmountLimit_EFF_Table9_Group; i++)
            {
                for (int j = 0; j < tables.Table09.Entries[i].Entries.Length; j++)
                {
                    if (it9 > ZFileConsts.AmountLimit_EFF_Table9_entry)
                    {
                        break;
                    }

                    eff._Table9.Table9Lines.Add(it9, (new EffTable9_LineEntry(it9, endianness, tables.Table09.Entries[i].Entries[j].Value), (ushort)j, (ushort)i));
                    it9++;
                }
            }
            eff._Table9.IdForNewLine = it9;

            // etapa 2

            proj.MyEFF.FileEFF = eff;

            {
                List<ObjectNode> Items = new List<ObjectNode>();
                for (ushort iN = 0; iN < it0; iN++)
                {
                    ObjectNode o = ObjectNode.CreateNewInstance(GroupType.EFF_Table0, iN, proj.MyEFF.NodeEFF_Table0);
                    Items.Add(o);
                }
                proj.MyEFF.NodeEFF_Table0.Items.AddRange(Items);
            }

            {
                List<ObjectNode> Items = new List<ObjectNode>();
                for (ushort iN = 0; iN < it1; iN++)
                {
                    ObjectNode o = ObjectNode.CreateNewInstance(GroupType.EFF_Table1, iN, proj.MyEFF.NodeEFF_Table1);
                    Items.Add(o);
                }
                proj.MyEFF.NodeEFF_Table1.Items.AddRange(Items);
            }

            {
                List<ObjectNode> Items = new List<ObjectNode>();
                for (ushort iN = 0; iN < it2; iN++)
                {
                    ObjectNode o = ObjectNode.CreateNewInstance(GroupType.EFF_Table2, iN, proj.MyEFF.NodeEFF_Table2);
                    Items.Add(o);
                }
                proj.MyEFF.NodeEFF_Table2.Items.AddRange(Items);
            }

            {
                List<ObjectNode> Items = new List<ObjectNode>();
                for (ushort iN = 0; iN < it3; iN++)
                {
                    ObjectNode o = ObjectNode.CreateNewInstance(GroupType.EFF_Table3, iN, proj.MyEFF.NodeEFF_Table3);
                    Items.Add(o);
                }
                proj.MyEFF.NodeEFF_Table3.Items.AddRange(Items);
            }

            {
                List<ObjectNode> Items = new List<ObjectNode>();
                for (ushort iN = 0; iN < it4; iN++)
                {
                    ObjectNode o = ObjectNode.CreateNewInstance(GroupType.EFF_Table4, iN, proj.MyEFF.NodeEFF_Table4);
                    Items.Add(o);
                }
                proj.MyEFF.NodeEFF_Table4.Items.AddRange(Items);
            }

            {
                List<ObjectNode> Items = new List<ObjectNode>();
                for (ushort iN = 0; iN < it6; iN++)
                {
                    ObjectNode o = ObjectNode.CreateNewInstance(GroupType.EFF_Table6, iN, proj.MyEFF.NodeEFF_Table6);
                    Items.Add(o);
                }
                proj.MyEFF.NodeEFF_Table6.Items.AddRange(Items);
            }

            {
                List<ObjectNode> Items = new List<ObjectNode>();
                for (ushort iN = 0; iN < it7; iN++)
                {
                    ObjectNode o = ObjectNode.CreateNewInstance(GroupType.EFF_Table7_Effect_0, iN, proj.MyEFF.NodeEFF_Table7_Effect_0);
                    Items.Add(o);
                }
                proj.MyEFF.NodeEFF_Table7_Effect_0.Items.AddRange(Items);
            }

            {
                List<ObjectNode> Items = new List<ObjectNode>();
                for (ushort iN = 0; iN < it8; iN++)
                {
                    ObjectNode o = ObjectNode.CreateNewInstance(GroupType.EFF_Table8_Effect_1, iN, proj.MyEFF.NodeEFF_Table8_Effect_1);
                    Items.Add(o);
                }
                proj.MyEFF.NodeEFF_Table8_Effect_1.Items.AddRange(Items);
            }

            {
                List<ObjectNode> Items = new List<ObjectNode>();
                for (ushort iN = 0; iN < iEffectEntry; iN++)
                {
                    ObjectNode o = ObjectNode.CreateNewInstance(GroupType.EFF_EffectEntry, iN, proj.MyEFF.NodeEFF_EffectEntry);
                    Items.Add(o);
                }
                proj.MyEFF.NodeEFF_EffectEntry.Items.AddRange(Items);
            }

            {
                List<ObjectNode> Items = new List<ObjectNode>();
                for (ushort iN = 0; iN < it9; iN++)
                {
                    ObjectNode o = ObjectNode.CreateNewInstance(GroupType.EFF_Table9, iN, proj.MyEFF.NodeEFF_Table9);
                    Items.Add(o);
                }
                proj.MyEFF.NodeEFF_Table9.Items.AddRange(Items);
            }

            GC.Collect();
        }

        public static void LoadFileLIT(ProjectContainer proj, Stream file, IsRe4Version3 version)
        {
            switch (version)
            {
                case IsRe4Version3.BIG_ENDIAN:
                    LoadFileLIT_ALL(proj, file, IsRe4Version3.BIG_ENDIAN, Endianness.BigEndian, 260, 300);
                    break;
                case IsRe4Version3.V2007PS2:
                    LoadFileLIT_ALL(proj, file, IsRe4Version3.V2007PS2, Endianness.LittleEndian, 100, 112);
                    break;
                case IsRe4Version3.UHD_PS4NS:
                    LoadFileLIT_ALL(proj, file, IsRe4Version3.UHD_PS4NS, Endianness.LittleEndian, 260, 300);
                    break;
            }

        }

        private static void LoadFileLIT_ALL(ProjectContainer proj, Stream file, IsRe4Version3 version, Endianness endianness, int GroupLength, int EntryLength)
        {
            proj.MyLIT.NodeLIT_Groups.Items.Clear();
            proj.MyLIT.NodeLIT_Entrys.Items.Clear();
            proj.MyLIT.FileLIT = null;

            ZFile_LIT_Archive lit = new ZFile_LIT_Archive(proj.MyLIT, version, endianness);

            byte[] groupsAmount = new byte[2];
            byte[] header = new byte[2];
            file.ReadExactly(groupsAmount, 0, 2);
            file.ReadExactly(header, 0, 2);
            ushort Amount = EndianBitConverter.ToUInt16(groupsAmount, 0x00, endianness);
            lit.HeaderFile = header;

            if (Amount > ZFileConsts.AmountLimit_LIT_Groups)
            {
                Amount = ZFileConsts.AmountLimit_LIT_Groups;
            }

            uint[] groupOffsets = new uint[Amount];

            {//offset list

                ushort i = 0;
                for (; i < Amount; i++)
                {
                    byte[] res = new byte[4];
                    file.ReadExactly(res, 0, 4);
                    groupOffsets[i] = EndianBitConverter.ToUInt32(res, 0, endianness);

                    if (file.Position >= file.Length)
                    {
                        break;
                    }
                }

                if (i < Amount)
                {
                    for (; i < Amount; i++)
                    {
                        groupOffsets[i] = 0;
                    }
                }
            }

            //Groups/entrys
            ushort internalID_Groups = 0;
            ushort internalID_Entrys = 0;

            {
                ushort i = 0;
                for (; i < Amount; i++)
                {
                    if (groupOffsets[i] != 0)
                    {
                        file.Position = groupOffsets[i];

                        byte[] Group = new byte[GroupLength];
                        file.ReadExactly(Group, 0, GroupLength);
                        lit.LightGroups.Lines.Add(internalID_Groups, new My_LIT_LightGroups_LineEntry(internalID_Groups, endianness, version, Group));
                        lit.LightGroups.InternalID_GroupOrderID.Add(internalID_Groups, i);
                        internalID_Groups++;

                        if (file.Position >= file.Length)
                        {
                            Group[4] = 0;
                            Group[5] = 0;
                            Group[6] = 0;
                            Group[7] = 0;
                            break;
                        }

                        ushort LigthtEntryCount = (ushort)EndianBitConverter.ToUInt32(Group, 4, endianness);

                        //esse campo na edição fica sempre zero
                        Group[4] = 0;
                        Group[5] = 0;
                        Group[6] = 0;
                        Group[7] = 0;

                        ushort j = 0;
                        for (; j < LigthtEntryCount; j++)
                        {
                            if (internalID_Entrys > ZFileConsts.AmountLimit_LIT_Entrys)
                            {
                                break;
                            }

                            byte[] Entry = new byte[EntryLength];
                            file.ReadExactly(Entry, 0, EntryLength);
                            lit.LightEntrys.Lines.Add(internalID_Entrys, new My_LIT_LightEntrys_LineEntry(internalID_Entrys, endianness, version, Entry));
                            lit.LightEntrys.GroupConnection.Add(internalID_Entrys, (j, i));
                            internalID_Entrys++;

                            if (file.Position >= file.Length)
                            {
                                break;
                            }
                        }

                        if (j < LigthtEntryCount)
                        {
                            for (; j < LigthtEntryCount; j++)
                            {
                                if (internalID_Entrys > ZFileConsts.AmountLimit_LIT_Entrys)
                                {
                                    break;
                                }

                                lit.LightEntrys.Lines.Add(internalID_Entrys, new My_LIT_LightEntrys_LineEntry(internalID_Entrys, endianness, version, new byte[EntryLength]));
                                lit.LightEntrys.GroupConnection.Add(internalID_Entrys, (j, i));
                                internalID_Entrys++;
                            }
                        }


                    }
                }

                lit.LightGroups.IdForNewLine = internalID_Groups;
                lit.LightEntrys.IdForNewLine = internalID_Entrys;
            }


            proj.MyLIT.FileLIT = lit;


            {
                List<ObjectNode> Items = new List<ObjectNode>();
                for (ushort iN = 0; iN < internalID_Groups; iN++)
                {
                    ObjectNode o = ObjectNode.CreateNewInstance(GroupType.LIT_GROUPS, iN, proj.MyLIT.NodeLIT_Groups);
                    Items.Add(o);
                }
                proj.MyLIT.NodeLIT_Groups.Items.AddRange(Items);
            }

            {
                List<ObjectNode> Items = new List<ObjectNode>();
                for (ushort iN = 0; iN < internalID_Entrys; iN++)
                {
                    ObjectNode o = ObjectNode.CreateNewInstance(GroupType.LIT_ENTRYS, iN, proj.MyLIT.NodeLIT_Entrys);
                    Items.Add(o);
                }
                proj.MyLIT.NodeLIT_Entrys.Items.AddRange(Items);
            }

            GC.Collect();
        }

        public static void LoadFileCAM(ProjectContainer proj, Stream file, long startOffset, IsRe4Version4 version)
        { 
            proj.MyCAM.NodeCAM_Table1.Items.Clear();
            proj.MyCAM.NodeCAM_Table2.Items.Clear();
            proj.MyCAM.NodeCAM_Table3.Items.Clear();
            proj.MyCAM.NodeCAM_Table4.Items.Clear();
            proj.MyCAM.NodeCAM_TriggerZonePoints.Items.Clear();
            proj.MyCAM.NodeCAM_Camera_Objects.Items.Clear();
            proj.MyCAM.NodeCAM_Sub_Objects.Items.Clear();
            proj.MyCAM.FileCAM = null;

            Endianness endianness = version == IsRe4Version4.BIG_ENDIAN ? Endianness.BigEndian : Endianness.LittleEndian;

            ZFile_CAM_Archive cam = new ZFile_CAM_Archive(proj.MyCAM, version, endianness);

            EndianBinaryReader br = new EndianBinaryReader(file, endianness);
            br.Position = startOffset;

            byte[] header = br.ReadBytes(16);

            byte nCdat = header[4]; // table 3
            byte nAdat = header[5]; // table 1 and 2
            byte nLdat = header[6]; // table 4

            header[4] = header[5] = header[6] = 0; // remove a informação pois é reenserida ao salvar
            cam.StartFile.SetValue(header);

            //----------------------- TABLE 1
            ushort Table1_IdForNewLine = 10;
            (uint pAdat, uint pCdat)[] Table1Offsets = new (uint pAdat, uint pCdat)[nAdat];
            for (ushort i = 0; i < nAdat; i++)
            {
                byte[] line = br.ReadBytes(8);
                
                uint pAdat = br.ReadUInt32();
                if (version == IsRe4Version4.PS4NS)
                {
                    _ = br.ReadUInt32(); // offset part2
                }
                
                uint pCdat = br.ReadUInt32();
                if (version == IsRe4Version4.PS4NS)
                {
                    _ = br.ReadUInt32(); // offset part2
                }

                var LineEntry = new My_CAM_Table1_LineEntry(Table1_IdForNewLine, endianness, version, line);
                LineEntry.AreaDataLineID = (ushort)pAdat;
                LineEntry.CameraDataLineID = (ushort)pCdat;
                cam.CAM_Table1.Lines.Add(Table1_IdForNewLine, (LineEntry, i));
                Table1Offsets[i] = new(pAdat, pCdat);
                Table1_IdForNewLine++;
            }
            cam.CAM_Table1.IdForNewLine = Table1_IdForNewLine;

            //----------------------- TABLE 2
            ushort Points_IdForNewLine = 1;
            for (ushort i = 0; i < nAdat; i++)
            {
                ushort InternalID = (ushort)(br.Position - startOffset);

                byte[] line = br.ReadBytes(40);

                uint number_vertices = br.ReadUInt32();
                if (number_vertices > byte.MaxValue)
                {
                    number_vertices = byte.MaxValue;
                }

                if (version == IsRe4Version4.PS4NS)
                {
                    _ = br.ReadUInt32(); // padding alinhamento para o offset de 64 bits
                }

                uint verticiesOffset = br.ReadUInt32();
                if (version == IsRe4Version4.PS4NS)
                {
                    _ = br.ReadUInt32(); // offset part2
                }

                long lastPosition = br.Position;
                br.Position = verticiesOffset;

                ushort OnfsetID = (ushort)verticiesOffset;

                List<ushort> Vertices = [];
                for (int j = 0; j < number_vertices; j++)
                {
                    unchecked { Points_IdForNewLine = (ushort)(OnfsetID + j); }

                    float X = br.ReadSingle();
                    float Y = br.ReadSingle();
                    float Z = br.ReadSingle();
                    cam.CAM_TriggerZone_Points.Vertices[Points_IdForNewLine] = (X, Y, Z);
                    cam.CAM_TriggerZone_Points.Entry[Points_IdForNewLine] = (OnfsetID, j);
                    Vertices.Add(Points_IdForNewLine);

                    unchecked { Points_IdForNewLine++; }
                }

                if (cam.CAM_TriggerZone_Points.InvDic.ContainsKey(OnfsetID))
                {
                    if (cam.CAM_TriggerZone_Points.InvDic[OnfsetID].Count < Vertices.Count)
                    {
                        cam.CAM_TriggerZone_Points.InvDic[OnfsetID] = Vertices;
                    }
                }
                else
                {
                    cam.CAM_TriggerZone_Points.InvDic[OnfsetID] = Vertices;
                }

                br.Position = lastPosition;

                var LineEntry = new My_CAM_Table2_LineEntry(InternalID, endianness, version, line);
                LineEntry.Vertices_OnfsetID = OnfsetID;
                cam.CAM_Table2.Lines.Add(InternalID, (LineEntry, i));
                cam.CAM_Table2.IdForNewLine = unchecked((ushort)(InternalID + 1));

                if (cam.CAM_Table2.InvDic.ContainsKey(OnfsetID))
                {
                    cam.CAM_Table2.InvDic[OnfsetID].Add(InternalID);
                }
                else
                {
                    cam.CAM_Table2.InvDic[OnfsetID] = [InternalID];
                }

            }
            cam.CAM_TriggerZone_Points.IdForNewLine = Points_IdForNewLine;

            //----------------------- TABLE 3

            Dictionary<ushort /*SharedInID*/, (CamSubPartOnfsetID OnfsetType, ushort OnfsetID, INDEX Index)> FullListToNodes = [];
            Dictionary<ushort /*OnfsetID*/, (CamSubPartOnfsetID OnfsetType, List<ushort> SharedInID_Arr)> OnfsetID_Arr = [];

            Dictionary<ushort /*SharedInID*/, short /*Frame*/> Frame_Arr = [];
            Dictionary<ushort /*SharedInID*/, (float x, float y, float z, uint w)> CameraPosition_Arr  = [];
            Dictionary<ushort /*SharedInID*/, (float x, float y, float z, uint w)> Target_Arr = [];
            Dictionary<ushort /*SharedInID*/, float /*Roll*/> Roll_Arr = [];
            Dictionary<ushort /*SharedInID*/, float /*Fov*/> Fov_Arr = [];

            ushort CameraObjects_IdForNewLine = 10;
            for (ushort i = 0; i < nCdat; i++) 
            {
                ushort InternalID = (ushort)(br.Position - startOffset);
                byte[] line = br.ReadBytes(16);
                byte CameraType = line[2];

                uint frame_offset = 0;
                My_CAM_Table3_Frame frame_Value = new My_CAM_Table3_Frame();
                if (version == IsRe4Version4.PS4NS)
                {
                    byte[] b = br.ReadBytes(8);
                    frame_Value.Garbage_Data__PS4NS.SetValue(b);
                }
                else 
                {
                    byte[] b = br.ReadBytes(4);
                    frame_Value.Garbage_Data__UHD.SetValue(b);
                }

                if (CameraType == 6 || CameraType == 7)
                {
                    frame_offset = frame_Value.Frame_Offset__UHD.GetValue(endianness);
                }

                My_CAM_Table3_Union union = new My_CAM_Table3_Union();
                byte[] unionArr = br.ReadBytes(12);
                for (int u = 0; u < 12; u++)
                {
                    unsafe { union.Arr[u] = unionArr[u]; }
                }

                uint number_points = br.ReadUInt32();
                if (number_points > ushort.MaxValue) { number_points = ushort.MaxValue - 1; }

                uint camera_positions_offset = br.ReadUInt32();
                if (version == IsRe4Version4.PS4NS)
                {
                    _ = br.ReadUInt32(); // offset part2
                }

                uint target_positions_offset = br.ReadUInt32();
                if (version == IsRe4Version4.PS4NS)
                {
                    _ = br.ReadUInt32(); // offset part2
                }

                uint roll_offset = br.ReadUInt32();
                if (version == IsRe4Version4.PS4NS)
                {
                    _ = br.ReadUInt32(); // offset part2
                }

                uint fov_offset = br.ReadUInt32();
                if (version == IsRe4Version4.PS4NS)
                {
                    _ = br.ReadUInt32(); // offset part2
                }

                long lastPosition = br.Position;

                void CheckOnfsetID_Arr(ushort OnfsetID, List<ushort> SharedInID_Arr, CamSubPartOnfsetID type) 
                {
                    if (OnfsetID_Arr.ContainsKey(OnfsetID))
                    {
                        if (OnfsetID_Arr[OnfsetID].SharedInID_Arr.Count < SharedInID_Arr.Count)
                        {
                            OnfsetID_Arr[OnfsetID].SharedInID_Arr.Clear();
                            OnfsetID_Arr[OnfsetID].SharedInID_Arr.AddRange(SharedInID_Arr);
                        }
                    }
                    else
                    {
                        OnfsetID_Arr.Add(OnfsetID, (type, SharedInID_Arr));
                    }
                }

                ushort OnfsetID_Frame = (ushort)frame_offset;

                if (frame_offset != 0)
                {
                    List<ushort> SharedInID_Arr = [];

                    br.Position = frame_offset + startOffset;
                    for (int k = 0; k < number_points; k++)
                    {
                        ushort SharedInID = (ushort)br.Position;
                        short v = br.ReadInt16();

                        Frame_Arr[SharedInID] = v;
                        FullListToNodes[SharedInID] = (CamSubPartOnfsetID.Frame, OnfsetID_Frame, (ushort)k);
                        SharedInID_Arr.Add(SharedInID);
                    }

                    CheckOnfsetID_Arr(OnfsetID_Frame, SharedInID_Arr, CamSubPartOnfsetID.Frame);
                }


                ushort OnfsetID_CamPos = (ushort)camera_positions_offset;

                if (camera_positions_offset != 0)
                {
                    List<ushort> SharedInID_Arr = [];

                    br.Position = camera_positions_offset + startOffset;
                    for (int k = 0; k < number_points; k++)
                    {
                        ushort SharedInID = (ushort)br.Position;

                        float x = br.ReadSingle();
                        float y = br.ReadSingle();
                        float z = br.ReadSingle();
                        uint w = 0x0000803F;
                        if (version == IsRe4Version4.V2007PS2)
                        {
                            w = br.ReadUInt32();
                        }

                        CameraPosition_Arr[SharedInID] = (x, y, z, w);
                        FullListToNodes[SharedInID] = (CamSubPartOnfsetID.CamPos, OnfsetID_CamPos, (ushort)k);
                        SharedInID_Arr.Add(SharedInID);
                    }

                    CheckOnfsetID_Arr(OnfsetID_CamPos, SharedInID_Arr, CamSubPartOnfsetID.CamPos);
                }


                ushort OnfsetID_Target = (ushort)target_positions_offset;

                if (target_positions_offset != 0)
                {
                    List<ushort> SharedInID_Arr = [];

                    br.Position = target_positions_offset + startOffset;
                    for (int k = 0; k < number_points; k++)
                    {
                        ushort SharedInID = (ushort)br.Position;

                        float x = br.ReadSingle();
                        float y = br.ReadSingle();
                        float z = br.ReadSingle();
                        uint w = 0x0000803F;
                        if (version == IsRe4Version4.V2007PS2)
                        {
                            w = br.ReadUInt32();
                        }

                        Target_Arr[SharedInID] = (x, y, z, w);
                        FullListToNodes[SharedInID] = (CamSubPartOnfsetID.Target, OnfsetID_Target, (ushort)k);
                        SharedInID_Arr.Add(SharedInID);
                    }

                    CheckOnfsetID_Arr(OnfsetID_Target, SharedInID_Arr, CamSubPartOnfsetID.Target);
                }

                ushort OnfsetID_Roll = (ushort)roll_offset;

                if (roll_offset != 0)
                {
                    List<ushort> SharedInID_Arr = [];

                    br.Position = roll_offset + startOffset;
                    for (int k = 0; k < number_points; k++)
                    {
                        ushort SharedInID = (ushort)br.Position;

                        float f = br.ReadSingle();

                        Roll_Arr[SharedInID] = f;
                        FullListToNodes[SharedInID] = (CamSubPartOnfsetID.Roll, OnfsetID_Roll, (ushort)k);
                        SharedInID_Arr.Add(SharedInID);
                    }

                    CheckOnfsetID_Arr(OnfsetID_Roll, SharedInID_Arr, CamSubPartOnfsetID.Roll);
                }

                ushort OnfsetID_Fov = (ushort)fov_offset;

                if (fov_offset != 0)
                {
                    List<ushort> SharedInID_Arr = [];

                    br.Position = fov_offset + startOffset;
                    for (int k = 0; k < number_points; k++)
                    {
                        ushort SharedInID = (ushort)br.Position;

                        float f = br.ReadSingle();

                        Fov_Arr[SharedInID] = f;
                        FullListToNodes[SharedInID] = (CamSubPartOnfsetID.Fov, OnfsetID_Fov, (ushort)k);
                        SharedInID_Arr.Add(SharedInID);
                    }

                    CheckOnfsetID_Arr(OnfsetID_Fov, SharedInID_Arr, CamSubPartOnfsetID.Fov);
                }

                br.Position = lastPosition;

                //------------------

                var LineEntry = new My_CAM_Table3_LineEntry(InternalID, endianness, version, line);
                LineEntry.Frame_Offset_Garbage_Data.Value = frame_Value;
                LineEntry.FloorRatio_Or_Target.Value = union;
                LineEntry.Frame_Arr_OnfsetID = OnfsetID_Frame;
                LineEntry.CamPos_Arr_OnfsetID = OnfsetID_CamPos;
                LineEntry.Target_Arr_OnfsetID = OnfsetID_Target;
                LineEntry.Roll_Arr_OnfsetID = OnfsetID_Roll;
                LineEntry.Fov_Arr_OnfsetID = OnfsetID_Fov;
                cam.CAM_Table3.Lines.Add(InternalID, (LineEntry, i));
                cam.CAM_Table3.IdForNewLine = unchecked((ushort)(InternalID + 1));

                // camera objects
                if (cam.CAM_Camera_Objects.InvDic.ContainsKey(InternalID) == false)
                {
                    cam.CAM_Camera_Objects.InvDic.Add(InternalID, []);
                }
                for (ushort c = 0; c < number_points; c++)
                {
                    cam.CAM_Camera_Objects.InvDic[InternalID].Add(CameraObjects_IdForNewLine);

                    INDEX index = (ushort)cam.CAM_Camera_Objects.InvDic[InternalID].IndexOf(CameraObjects_IdForNewLine);
                    cam.CAM_Camera_Objects.Entry.Add(CameraObjects_IdForNewLine, (InternalID, index));

                    CameraObjects_IdForNewLine++;
                }

            }
            cam.CAM_Camera_Objects.IdForNewLine = CameraObjects_IdForNewLine;

            //--- sub objects
            foreach (var item in FullListToNodes)
            {
                cam.CAM_Camera_SubParts.FullListToNodes.Add(item.Key, item.Value);
            }

            foreach (var item in OnfsetID_Arr)
            {
                cam.CAM_Camera_SubParts.OnfsetID_Arr.Add(item.Key, item.Value);
            }

            foreach (var item in Frame_Arr)
            {
                cam.CAM_Camera_SubParts.Frame_Arr.Add(item.Key, item.Value);
            }

            foreach (var item in CameraPosition_Arr)
            {
                cam.CAM_Camera_SubParts.CameraPosition_Arr.Add(item.Key, item.Value);
            }

            foreach (var item in Target_Arr)
            {
                cam.CAM_Camera_SubParts.Target_Arr.Add(item.Key, item.Value);
            }

            foreach (var item in Roll_Arr)
            {
                cam.CAM_Camera_SubParts.Roll_Arr.Add(item.Key, item.Value);
            }

            foreach (var item in Fov_Arr)
            {
                cam.CAM_Camera_SubParts.Fov_Arr.Add(item.Key, item.Value);
            }

            if (cam.CAM_Camera_SubParts.FullListToNodes.Count != 0)
            {
                cam.CAM_Camera_SubParts.IdForNewLine = (ushort)(cam.CAM_Camera_SubParts.FullListToNodes.Keys.Max() + 1);
            }
            else 
            {
                cam.CAM_Camera_SubParts.IdForNewLine = 1;
            }


            //----------------------- TABLE 4
            ushort Table4_IdForNewLine = 10;
            for (ushort i = 0; i < nLdat; i++)
            {
                byte[] line = br.ReadBytes(16);

                var LineEntry = new My_CAM_Table4_LineEntry(Table4_IdForNewLine, endianness, version, line);
                cam.CAM_Table4.Lines.Add(Table4_IdForNewLine, (LineEntry, i));
                Table4_IdForNewLine++;
            }
            cam.CAM_Table4.IdForNewLine = Table4_IdForNewLine;

            //---------------------
            proj.MyCAM.FileCAM = cam;

            //nodes

            {
                List<ObjectNode> Items = new List<ObjectNode>();
                foreach (var iN in cam.CAM_Table1.Lines.Keys)
                {
                    ObjectNode o = ObjectNode.CreateNewInstance(GroupType.CAM_Table1, iN, proj.MyCAM.NodeCAM_Table1);
                    Items.Add(o);
                }
                proj.MyCAM.NodeCAM_Table1.Items.AddRange(Items);
            }

            {
                List<ObjectNode> Items = new List<ObjectNode>();
                foreach (var iN in cam.CAM_Table2.Lines.Keys)
                {
                    ObjectNode o = ObjectNode.CreateNewInstance(GroupType.CAM_Table2, iN, proj.MyCAM.NodeCAM_Table2);
                    Items.Add(o);
                }
                proj.MyCAM.NodeCAM_Table2.Items.AddRange(Items);
            }

            {
                List<ObjectNode> Items = new List<ObjectNode>();
                foreach (var iN in cam.CAM_Table3.Lines.Keys)
                {
                    ObjectNode o = ObjectNode.CreateNewInstance(GroupType.CAM_Table3, iN, proj.MyCAM.NodeCAM_Table3);
                    Items.Add(o);
                }
                proj.MyCAM.NodeCAM_Table3.Items.AddRange(Items);
            }

            {
                List<ObjectNode> Items = new List<ObjectNode>();
                foreach (var iN in cam.CAM_Table4.Lines.Keys)
                {
                    ObjectNode o = ObjectNode.CreateNewInstance(GroupType.CAM_Table4, iN, proj.MyCAM.NodeCAM_Table4);
                    Items.Add(o);
                }
                proj.MyCAM.NodeCAM_Table4.Items.AddRange(Items);
            }

            {
                List<ObjectNode> Items = new List<ObjectNode>();
                foreach (var iN in cam.CAM_TriggerZone_Points.Entry.Keys)
                {
                    ObjectNode o = ObjectNode.CreateNewInstance(GroupType.CAM_TRIGGERZONE_POINT, iN, proj.MyCAM.NodeCAM_TriggerZonePoints);
                    Items.Add(o);
                }
                proj.MyCAM.NodeCAM_TriggerZonePoints.Items.AddRange(Items);
            }

            {
                List<ObjectNode> Items = new List<ObjectNode>();
                foreach (var iN in cam.CAM_Camera_Objects.Entry.Keys)
                {
                    ObjectNode o = ObjectNode.CreateNewInstance(GroupType.CAM_CAMERA_OBJECT, iN, proj.MyCAM.NodeCAM_Camera_Objects);
                    Items.Add(o);
                }
                proj.MyCAM.NodeCAM_Camera_Objects.Items.AddRange(Items);
            }

            {
                List<ObjectNode> Items = new List<ObjectNode>();
                foreach (var iN in cam.CAM_Camera_SubParts.FullListToNodes.Keys)
                {
                    ObjectNode o = ObjectNode.CreateNewInstance(GroupType.CAM_SUB_OBJECT, iN, proj.MyCAM.NodeCAM_Sub_Objects);
                    Items.Add(o);
                }
                proj.MyCAM.NodeCAM_Sub_Objects.Items.AddRange(Items);
            }

            GC.Collect();

        }

        public static void LoadFileBLK(ProjectContainer proj, Stream file, long startOffset, IsRe4VersionBLK version)
        {
            switch (version)
            {
                case IsRe4VersionBLK.BIG_ENDIAN:
                    LoadFileBLK_ALL(proj, file, startOffset, IsRe4VersionBLK.BIG_ENDIAN, Endianness.BigEndian, 56);
                    break;
                case IsRe4VersionBLK.UHD:
                    LoadFileBLK_ALL(proj, file, startOffset, IsRe4VersionBLK.UHD, Endianness.LittleEndian, 56);
                    break;
                case IsRe4VersionBLK.PS4NS:
                    LoadFileBLK_ALL(proj, file, startOffset, IsRe4VersionBLK.PS4NS, Endianness.LittleEndian, 64);
                    break;
            }
        }
        private static void LoadFileBLK_ALL(ProjectContainer proj, Stream file, long startOffset, IsRe4VersionBLK version, Endianness endianness, int Table2LineLength) 
        {
            proj.MyBLK.NodeBLK_Table1.Items.Clear();
            proj.MyBLK.NodeBLK_Table2.Items.Clear();
            proj.MyBLK.NodeBLK_Table3.Items.Clear();
            proj.MyBLK.FileBLK = null;

            ZFile_BLK_Archive blk = new ZFile_BLK_Archive(proj.MyBLK, version, endianness);

            EndianBinaryReader br = new EndianBinaryReader(file, endianness);
            br.Position = startOffset;

            byte[] header = br.ReadBytes(6);
            blk.StartFile = header;

            ushort Amount_Table1 = br.ReadUInt16();
            ushort Amount_Table2 = br.ReadUInt16();
            ushort Amount_Table3 = br.ReadUInt16();

            if (Amount_Table1 > ZFileConsts.AmountLimit_BLK_Table1)
            {
                Amount_Table1 = ZFileConsts.AmountLimit_BLK_Table1;
            }
            if (Amount_Table2 > ZFileConsts.AmountLimit_BLK_Table2)
            {
                Amount_Table2 = ZFileConsts.AmountLimit_BLK_Table2;
            }
            if (Amount_Table3 > ZFileConsts.AmountLimit_BLK_Table3)
            {
                Amount_Table3 = ZFileConsts.AmountLimit_BLK_Table3;
            }

            uint Offset_Table1 = br.ReadUInt32();
            uint Offset_Table2 = br.ReadUInt32();
            uint Offset_Table3 = br.ReadUInt32();

            // TABLE 1
            br.Position = startOffset + Offset_Table1;
            for (ushort i = 0; i < Amount_Table1; i++)
            {
                byte[] Table1Arr = br.ReadBytes(12);
                blk.BLK_Table1.Lines.Add(i, (new My_BLK_Table1_LineEntry(i, endianness, Table1Arr), i));
            }
            blk.BLK_Table1.IdForNewLine = Amount_Table1;

            // TABLE 2
            br.Position = startOffset + Offset_Table2;
            for (ushort i = 0; i < Amount_Table2; i++)
            {
                byte[] Table2Arr = br.ReadBytes(Table2LineLength);
                blk.BLK_Table2.Lines.Add(i, (new My_BLK_Table2_LineEntry(i, endianness, version, Table2Arr), i));
            }
            blk.BLK_Table2.IdForNewLine = Amount_Table2;

            // TABLE 3
            br.Position = startOffset + Offset_Table3;
            for (ushort i = 0; i < Amount_Table3; i++)
            {
                byte[] Table3Arr = br.ReadBytes(20);
                blk.BLK_Table3.Lines.Add(i, (new My_BLK_Table3_LineEntry(i, endianness, Table3Arr), i));
            }
            blk.BLK_Table3.IdForNewLine = Amount_Table3;

            proj.MyBLK.FileBLK = blk;

            {
                List<ObjectNode> Items = new List<ObjectNode>();
                for (ushort iN = 0; iN < Amount_Table1; iN++)
                {
                    ObjectNode o = ObjectNode.CreateNewInstance(GroupType.BLK_Table1, iN, proj.MyBLK.NodeBLK_Table1);
                    Items.Add(o);
                }
                proj.MyBLK.NodeBLK_Table1.Items.AddRange(Items);
            }

            {
                List<ObjectNode> Items = new List<ObjectNode>();
                for (ushort iN = 0; iN < Amount_Table2; iN++)
                {
                    ObjectNode o = ObjectNode.CreateNewInstance(GroupType.BLK_Table2, iN, proj.MyBLK.NodeBLK_Table2);
                    Items.Add(o);
                }
                proj.MyBLK.NodeBLK_Table2.Items.AddRange(Items);
            }

            {
                List<ObjectNode> Items = new List<ObjectNode>();
                for (ushort iN = 0; iN < Amount_Table3; iN++)
                {
                    ObjectNode o = ObjectNode.CreateNewInstance(GroupType.BLK_Table3, iN, proj.MyBLK.NodeBLK_Table3);
                    Items.Add(o);
                }
                proj.MyBLK.NodeBLK_Table3.Items.AddRange(Items);
            }

            GC.Collect();
        }


        #endregion

        #region newFile

        public static void NewFileESL(Endianness endianness)
        {
            SceneManager.MyESL.NodeESL.Items.Clear();
            SceneManager.MyESL.FileESL = null;

            // criação das linhas
            ZFile_ESL_Archive esl = new ZFile_ESL_Archive(endianness);
            for (ushort i = 0; i < 256; i++)
            {
                esl.Lines.Add(i, new My_ESL_LineEntry(i, endianness, new byte[32]));
            }

            SceneManager.MyESL.FileESL = esl;

            // atualiza node
            List<ObjectNode> Items = new List<ObjectNode>();
            for (ushort iN = 0; iN < 256; iN++)
            {
                ObjectNode o = ObjectNode.CreateNewInstance(GroupType.ESL, iN, SceneManager.MyESL.NodeESL);
                Items.Add(o);
            }
            SceneManager.MyESL.NodeESL.Items.AddRange(Items);
            GC.Collect();
        }

        public static void NewFileETS(ProjectContainer proj, IsRe4Version3 version)
        {
            proj.MyETS.NodeETS.Items.Clear();
            proj.MyETS.FileETS = null;

            Endianness endianness = version == IsRe4Version3.BIG_ENDIAN ? Endianness.BigEndian : Endianness.LittleEndian;

            ZFile_ETS_Archive ets = new ZFile_ETS_Archive(proj, version, endianness);
            byte[] header = new byte[16];
            ets.StartFile = header;

            ets.IdForNewLine = 0;
            ets.CreateNewETS_ID_List();

            proj.MyETS.FileETS = ets;
            GC.Collect();
        }

        public static void NewFileITA(ProjectContainer proj, IsRe4Version4 version)
        {
            proj.MySpecial.NodeITA.Items.Clear();
            proj.MySpecial.FileITA = null;
            proj.MySpecial.Extras.ClearITAs();

            Endianness endianness = version == IsRe4Version4.BIG_ENDIAN ? Endianness.BigEndian : Endianness.LittleEndian;

            ZFile_Special_Archive ita = new ZFile_Special_Archive(proj, version, SpecialFileFormat.ITA, endianness);

            byte[] header = new byte[16];
            header[0] = 0x49;
            header[1] = 0x54;
            header[2] = 0x41;
            header[3] = 0x00;
            if (endianness == Endianness.BigEndian)
            {
                header[4] = 0x01;
                header[5] = 0x05;
            }
            else
            {
                header[4] = 0x05;
                header[5] = 0x01;
            }
            ita.StartFile = header;
            ita.IdForNewLine = 0;
            ita.SetStartIdexContent();

            proj.MySpecial.FileITA = ita;
            proj.MySpecial.Extras.SetStartRefInteractionTypeContent();
            proj.MySpecial.Extras.AddITAs();
            GC.Collect();
        }

        public static void NewFileAEV(ProjectContainer proj, IsRe4Version4 version)
        {
            proj.MySpecial.NodeAEV.Items.Clear();
            proj.MySpecial.FileAEV = null;
            proj.MySpecial.Extras.ClearAll();

            Endianness endianness = version == IsRe4Version4.BIG_ENDIAN ? Endianness.BigEndian : Endianness.LittleEndian;

            ZFile_Special_Archive aev = new ZFile_Special_Archive(proj, version, SpecialFileFormat.AEV, endianness);

            byte[] header = new byte[16];
            header[0] = 0x41;
            header[1] = 0x45;
            header[2] = 0x56;
            header[3] = 0x00;

            if (endianness == Endianness.BigEndian)
            {
                header[4] = 0x01;
                header[5] = 0x04;
            }
            else
            {
                header[4] = 0x04;
                header[5] = 0x01;
            }

            aev.StartFile = header;
            aev.IdForNewLine = 0;
            aev.SetStartIdexContent();

            proj.MySpecial.FileAEV = aev;
            proj.MySpecial.Extras.SetStartRefInteractionTypeContent();
            proj.MySpecial.Extras.AddAll();
            GC.Collect();
        }

        public static void NewFileDSE(ProjectContainer proj, Endianness endianness)
        {
            ZFile_DSE_Archive dse = new ZFile_DSE_Archive(endianness);
            dse.IdForNewLine = 0;

            proj.MyDSE.NodeDSE.Items.Clear();
            proj.MyDSE.FileDSE = null;
            proj.MyDSE.FileDSE = dse;
            GC.Collect();
        }

        public static void NewFileFSE(ProjectContainer proj, Endianness endianness)
        {
            proj.MyFSE.NodeFSE.Items.Clear();
            proj.MyFSE.FileFSE = null;

            ZFile_FSE_Archive fse = new ZFile_FSE_Archive(endianness);

            byte[] header = new byte[16];
            header[0] = 0x46;
            header[1] = 0x53;
            header[2] = 0x45;
            header[3] = 0x00;

            if (endianness == Endianness.BigEndian)
            {
                header[4] = 0x01;
                header[5] = 0x03;
            }
            else
            {
                header[4] = 0x03;
                header[5] = 0x01;
            }

            fse.StartFile = header;
            fse.IdForNewLine = 0;

            proj.MyFSE.FileFSE = fse;
            GC.Collect();
        }

        public static void NewFileSAR(ProjectContainer proj, Endianness endianness)
        {
            proj.MySAR.NodeSAR.Items.Clear();
            proj.MySAR.FileSAR = null;

            ZFile_SAR_Archive sar = new ZFile_SAR_Archive(endianness);

            byte[] header = new byte[16];
            sar.StartFile = header;

            sar.IdForNewLine = 0;

            proj.MySAR.FileSAR = sar;
            GC.Collect();
        }

        public static void NewFileEAR(ProjectContainer proj, Endianness endianness)
        {
            proj.MyEAR.NodeEAR.Items.Clear();
            proj.MyEAR.FileEAR = null;

            ZFile_EAR_Group ear = new ZFile_EAR_Group(endianness);

            byte[] header = new byte[16];
            ear.StartFile = header;

            ear.IdForNewLine = 0;


            proj.MyEAR.FileEAR = ear;
            GC.Collect();
        }

        public static void NewFileEMI(ProjectContainer proj, IsRe4Version3 version)
        {
            proj.MyEMI.NodeEMI.Items.Clear();
            proj.MyEMI.FileEMI = null;

            Endianness endianness = version == IsRe4Version3.BIG_ENDIAN ? Endianness.BigEndian : Endianness.LittleEndian;

            ZFile_EMI_Archive emi = new ZFile_EMI_Archive(version, endianness);

            byte[] header;
            if (version == IsRe4Version3.V2007PS2)
            {
                header = new byte[16];
            }
            else
            {
                header = new byte[8];
            }
            emi.StartFile = header;
            emi.IdForNewLine = 0;

            proj.MyEMI.FileEMI = emi;
            GC.Collect();
        }

        public static void NewFileESE(ProjectContainer proj, IsRe4Version3 version)
        {
            proj.MyESE.NodeESE.Items.Clear();
            proj.MyESE.FileESE = null;

            Endianness endianness = version == IsRe4Version3.BIG_ENDIAN ? Endianness.BigEndian : Endianness.LittleEndian;

            ZFile_ESE_Archive ese = new ZFile_ESE_Archive(version, endianness);
            byte[] header = new byte[16];
            header[0] = 0x45;
            header[1] = 0x53;
            header[2] = 0x45;
            header[3] = 0x00;

            if (endianness == Endianness.BigEndian)
            {
                header[4] = 0x01;
                header[5] = 0x00;
            }
            else
            {
                header[4] = 0x00;
                header[5] = 0x01;
            }

            ese.StartFile = header;
            ese.IdForNewLine = 0;

            proj.MyESE.FileESE = ese;
            GC.Collect();
        }

        public static void NewFileQuadCustom()
        {
            SceneManager.MyQuadCustom.NodeQuadCustom.Items.Clear();
            SceneManager.MyQuadCustom.FileQuadCustom = null;

            File_QuadCustom quad = new File_QuadCustom();
            SceneManager.MyQuadCustom.FileQuadCustom = quad;

            GC.Collect();
        }

        public static void NewFileEFFBLOB(ProjectContainer proj, Endianness endianness)
        {
            proj.MyEFF.NodeEFF_Table0.Items.Clear();
            proj.MyEFF.NodeEFF_Table1.Items.Clear();
            proj.MyEFF.NodeEFF_Table2.Items.Clear();
            proj.MyEFF.NodeEFF_Table3.Items.Clear();
            proj.MyEFF.NodeEFF_Table4.Items.Clear();
            proj.MyEFF.NodeEFF_Table6.Items.Clear();
            proj.MyEFF.NodeEFF_Table7_Effect_0.Items.Clear();
            proj.MyEFF.NodeEFF_Table8_Effect_1.Items.Clear();
            proj.MyEFF.NodeEFF_EffectEntry.Items.Clear();
            proj.MyEFF.NodeEFF_Table9.Items.Clear();
            proj.MyEFF.FileEFF = null;

            ZFile_EFFBLOB_Archive eff = new ZFile_EFFBLOB_Archive(endianness, proj.MyEFF);
            proj.MyEFF.FileEFF = eff;

            GC.Collect();
        }

        public static void NewFileLIT(ProjectContainer proj, IsRe4Version3 version)
        {
            proj.MyLIT.NodeLIT_Groups.Items.Clear();
            proj.MyLIT.NodeLIT_Entrys.Items.Clear();
            proj.MyLIT.FileLIT = null;

            Endianness endianness = version == IsRe4Version3.BIG_ENDIAN ? Endianness.BigEndian : Endianness.LittleEndian;

            ZFile_LIT_Archive lit = new ZFile_LIT_Archive(proj.MyLIT, version, endianness);
            lit.HeaderFile = new byte[2];
            lit.LightGroups.IdForNewLine = 0;
            lit.LightEntrys.IdForNewLine = 0;

            proj.MyLIT.FileLIT = lit;

            GC.Collect();

        }

        public static void NewFileCAM(ProjectContainer proj, IsRe4Version4 version)
        {
            proj.MyCAM.NodeCAM_Table1.Items.Clear();
            proj.MyCAM.NodeCAM_Table2.Items.Clear();
            proj.MyCAM.NodeCAM_Table3.Items.Clear();
            proj.MyCAM.NodeCAM_Table4.Items.Clear();
            proj.MyCAM.NodeCAM_TriggerZonePoints.Items.Clear();
            proj.MyCAM.NodeCAM_Camera_Objects.Items.Clear();
            proj.MyCAM.NodeCAM_Sub_Objects.Items.Clear();
            proj.MyCAM.FileCAM = null;

            Endianness endianness = version == IsRe4Version4.BIG_ENDIAN ? Endianness.BigEndian : Endianness.LittleEndian;

            ZFile_CAM_Archive cam = new ZFile_CAM_Archive(proj.MyCAM, version, endianness);
            Header_CAM_File header = new Header_CAM_File();
            header[0] = 0x42;
            header[1] = 0x34;
            header[2] = 0x30;
            header[3] = 0x34;
            cam.StartFile = header;
            proj.MyCAM.FileCAM = cam;
            GC.Collect();
        } 
        
        public static void NewFileBLK(ProjectContainer proj, IsRe4VersionBLK version)
        {
            proj.MyBLK.NodeBLK_Table1.Items.Clear();
            proj.MyBLK.NodeBLK_Table2.Items.Clear();
            proj.MyBLK.NodeBLK_Table3.Items.Clear();
            proj.MyBLK.FileBLK = null;

            Endianness endianness = version == IsRe4VersionBLK.BIG_ENDIAN ? Endianness.BigEndian : Endianness.LittleEndian;

            ZFile_BLK_Archive blk = new ZFile_BLK_Archive(proj.MyBLK, version, endianness);

            byte[] header = new byte[6];
            header[0] = 0x42;
            header[1] = 0x4C;
            header[2] = 0x4B;
            header[3] = 0x00;
            if (endianness == Endianness.BigEndian)
            {
                header[4] = 0x01;
                header[5] = 0x00;
            }
            else
            {
                header[4] = 0x00;
                header[5] = 0x01;
            }
            blk.StartFile = header;

            proj.MyBLK.FileBLK = blk;
            GC.Collect();
        }

        #endregion

        #region Clear

        public static void ClearESL()
        {
            SceneManager.MyESL.NodeESL.Items.Clear();
            SceneManager.MyESL.FileESL = null;
            GC.Collect();
        }

        public static void ClearETS(ProjectContainer proj)
        {
            proj.MyETS.NodeETS.Items.Clear();
            proj.MyETS.FileETS = null;
            GC.Collect();
        }

        public static void ClearITA(ProjectContainer proj)
        {
            proj.MySpecial.Extras.ClearITAs();
            proj.MySpecial.NodeITA.Items.Clear();
            proj.MySpecial.FileITA = null;
            proj.MySpecial.Extras.SetStartRefInteractionTypeContent();
            GC.Collect();
        }

        public static void ClearAEV(ProjectContainer proj)
        {
            proj.MySpecial.Extras.ClearAll();
            proj.MySpecial.NodeAEV.Items.Clear();
            proj.MySpecial.FileAEV = null;
            proj.MySpecial.Extras.AddAll();
            proj.MySpecial.Extras.SetStartRefInteractionTypeContent();
            GC.Collect();
        }

        public static void ClearDSE(ProjectContainer proj)
        {
            proj.MyDSE.NodeDSE.Items.Clear();
            proj.MyDSE.FileDSE = null;
            GC.Collect();
        }

        public static void ClearFSE(ProjectContainer proj)
        {
            proj.MyFSE.NodeFSE.Items.Clear();
            proj.MyFSE.FileFSE = null;
            GC.Collect();
        }

        public static void ClearSAR(ProjectContainer proj)
        {
            proj.MySAR.NodeSAR.Items.Clear();
            proj.MySAR.FileSAR = null;
            GC.Collect();
        }

        public static void ClearEAR(ProjectContainer proj)
        {
            proj.MyEAR.NodeEAR.Items.Clear();
            proj.MyEAR.FileEAR = null;
            GC.Collect();
        }

        public static void ClearEMI(ProjectContainer proj)
        {
            proj.MyEMI.NodeEMI.Items.Clear();
            proj.MyEMI.FileEMI = null;
            GC.Collect();
        }

        public static void ClearESE(ProjectContainer proj)
        {
            proj.MyESE.NodeESE.Items.Clear();
            proj.MyESE.FileESE = null;
            GC.Collect();
        }

        public static void ClearQuadCustom()
        {
            SceneManager.MyQuadCustom.NodeQuadCustom.Items.Clear();
            SceneManager.MyQuadCustom.FileQuadCustom = null;
            GC.Collect();
        }

        public static void ClearEFFBLOB(ProjectContainer proj)
        {
            proj.MyEFF.NodeEFF_Table0.Items.Clear();
            proj.MyEFF.NodeEFF_Table1.Items.Clear();
            proj.MyEFF.NodeEFF_Table2.Items.Clear();
            proj.MyEFF.NodeEFF_Table3.Items.Clear();
            proj.MyEFF.NodeEFF_Table4.Items.Clear();
            proj.MyEFF.NodeEFF_Table6.Items.Clear();
            proj.MyEFF.NodeEFF_Table7_Effect_0.Items.Clear();
            proj.MyEFF.NodeEFF_Table8_Effect_1.Items.Clear();
            proj.MyEFF.NodeEFF_EffectEntry.Items.Clear();
            proj.MyEFF.NodeEFF_Table9.Items.Clear();
            proj.MyEFF.FileEFF = null;
            GC.Collect();
        }

        public static void ClearLIT(ProjectContainer proj)
        {
            proj.MyLIT.NodeLIT_Groups.Items.Clear();
            proj.MyLIT.NodeLIT_Entrys.Items.Clear();
            proj.MyLIT.FileLIT = null;
            GC.Collect();
        }

        public static void ClearCAM(ProjectContainer proj)
        {
            proj.MyCAM.NodeCAM_Table1.Items.Clear();
            proj.MyCAM.NodeCAM_Table2.Items.Clear();
            proj.MyCAM.NodeCAM_Table3.Items.Clear();
            proj.MyCAM.NodeCAM_Table4.Items.Clear();
            proj.MyCAM.NodeCAM_TriggerZonePoints.Items.Clear();
            proj.MyCAM.NodeCAM_Camera_Objects.Items.Clear();
            proj.MyCAM.NodeCAM_Sub_Objects.Items.Clear();
            proj.MyCAM.FileCAM = null;
            GC.Collect();
        }    
        
        public static void ClearBLK(ProjectContainer proj)
        {
            proj.MyBLK.NodeBLK_Table1.Items.Clear();
            proj.MyBLK.NodeBLK_Table2.Items.Clear();
            proj.MyBLK.NodeBLK_Table3.Items.Clear();
            proj.MyBLK.FileBLK = null;
            GC.Collect();
        }

        #endregion

        #region save / save_as

        private static void PutNeededPadding(Stream stream) 
        {
            //alinhamento
            long paddingNeeded = (16 - (stream.Position % 16)) % 16;
            if (paddingNeeded > 0)
            {
                Span<byte> fill = stackalloc byte[(int)paddingNeeded];
                fill.Fill(0xCD);
                stream.Write(fill);
            }
        }

        public static void SaveFileESL(Stream stream)
        {
            if (SceneManager.MyESL.FileESL != null && SceneManager.MyESL.FileESL.Lines != null)
            {
                for (ushort i = 0; i < 256; i++)
                {
                    byte[] b = SceneManager.MyESL.FileESL.Lines[i].ReturnLineClone();
                    stream.Write(b, 0, b.Length);
                }

                if (SceneManager.MyESL.FileESL.EndFile != null && SceneManager.MyESL.FileESL.EndFile.Length > 0)
                {
                    stream.Write(SceneManager.MyESL.FileESL.EndFile, 0, SceneManager.MyESL.FileESL.EndFile.Length);
                }
            }
        }

        public static void SaveFileETS(ProjectContainer proj, Stream stream, long startOffset)
        {
            if (proj.MyETS.FileETS != null && proj.MyETS.FileETS.Lines != null)
            {
                stream.Position = startOffset;

                byte[] length = EndianBitConverter.GetBytes((ushort)proj.MyETS.FileETS.Lines.Count, proj.MyETS.FileETS.GetEndianness);
                proj.MyETS.FileETS.StartFile[0x00] = length[0];
                proj.MyETS.FileETS.StartFile[0x01] = length[1];

                stream.Write(proj.MyETS.FileETS.StartFile, 0, proj.MyETS.FileETS.StartFile.Length);

                var Items = proj.MyETS.NodeETS.Items.Cast<ObjectNode>();
                ushort[] Order = (from obj in Items select obj.ObjLineRef).ToArray();

                for (int i = 0; i < Order.Length; i++)
                {
                    byte[] b = proj.MyETS.FileETS.Lines[Order[i]].Z__ReturnLineClone();
                    stream.Write(b, 0, b.Length);
                }

                PutNeededPadding(stream);
            }
        }

        public static void SaveFileITA(ProjectContainer proj, Stream stream, long startOffset)
        {
            if (proj.MySpecial.FileITA != null && proj.MySpecial.FileITA.Lines != null)
            {
                stream.Position = startOffset;

                byte[] length = EndianBitConverter.GetBytes((ushort)proj.MySpecial.FileITA.Lines.Count, proj.MySpecial.FileITA.GetEndianness);
                proj.MySpecial.FileITA.StartFile[0x06] = length[0];
                proj.MySpecial.FileITA.StartFile[0x07] = length[1];

                stream.Write(proj.MySpecial.FileITA.StartFile, 0, proj.MySpecial.FileITA.StartFile.Length);

                var Items = proj.MySpecial.NodeITA.Items.Cast<ObjectNode>();
                ushort[] Order = (from obj in Items select obj.ObjLineRef).ToArray();

                for (int i = 0; i < Order.Length; i++)
                {
                    byte[] b = proj.MySpecial.FileITA.Lines[Order[i]].Z__ReturnLineClone();
                    stream.Write(b, 0, b.Length);
                }

                PutNeededPadding(stream);
            }
        }

        public static void SaveFileAEV(ProjectContainer proj, Stream stream, long startOffset)
        {
            if (proj.MySpecial.FileAEV != null && proj.MySpecial.FileAEV.Lines != null)
            {
                stream.Position = startOffset;

                byte[] length = EndianBitConverter.GetBytes((ushort)proj.MySpecial.FileAEV.Lines.Count, proj.MySpecial.FileAEV.GetEndianness);
                proj.MySpecial.FileAEV.StartFile[0x06] = length[0];
                proj.MySpecial.FileAEV.StartFile[0x07] = length[1];

                stream.Write(proj.MySpecial.FileAEV.StartFile, 0, proj.MySpecial.FileAEV.StartFile.Length);

                var Items = proj.MySpecial.NodeAEV.Items.Cast<ObjectNode>();
                ushort[] Order = (from obj in Items select obj.ObjLineRef).ToArray();

                for (int i = 0; i < Order.Length; i++)
                {
                    byte[] b = proj.MySpecial.FileAEV.Lines[Order[i]].Z__ReturnLineClone();
                    stream.Write(b, 0, b.Length);
                }

                PutNeededPadding(stream);
            }
        }

        public static void SaveFileDSE(ProjectContainer proj, Stream stream, long startOffset)
        {
            if (proj.MyDSE.FileDSE != null && proj.MyDSE.FileDSE.Lines != null)
            {
                stream.Position = startOffset;

                byte[] length = EndianBitConverter.GetBytes((uint)proj.MyDSE.FileDSE.Lines.Count, proj.MyDSE.FileDSE.GetEndianness);

                stream.Write(length, 0, length.Length);

                var Items = proj.MyDSE.NodeDSE.Items.Cast<ObjectNode>();
                ushort[] Order = (from obj in Items select obj.ObjLineRef).ToArray();

                for (int i = 0; i < Order.Length; i++)
                {
                    byte[] b = proj.MyDSE.FileDSE.Lines[Order[i]].Z__ReturnLineClone();
                    stream.Write(b, 0, b.Length);
                }

                PutNeededPadding(stream);
            }
        }

        public static void SaveFileFSE(ProjectContainer proj, Stream stream, long startOffset)
        {
            if (proj.MyFSE.FileFSE != null && proj.MyFSE.FileFSE.Lines != null)
            {
                stream.Position = startOffset;

                byte[] length = EndianBitConverter.GetBytes((ushort)proj.MyFSE.FileFSE.Lines.Count, proj.MyFSE.FileFSE.GetEndianness);
                proj.MyFSE.FileFSE.StartFile[0x06] = length[0];
                proj.MyFSE.FileFSE.StartFile[0x07] = length[1];

                stream.Write(proj.MyFSE.FileFSE.StartFile, 0, proj.MyFSE.FileFSE.StartFile.Length);

                var Items = proj.MyFSE.NodeFSE.Items.Cast<ObjectNode>();
                ushort[] Order = (from obj in Items select obj.ObjLineRef).ToArray();

                for (int i = 0; i < Order.Length; i++)
                {
                    byte[] b = proj.MyFSE.FileFSE.Lines[Order[i]].Z__ReturnLineClone();
                    stream.Write(b, 0, b.Length);
                }

                PutNeededPadding(stream);
            }
        }

        public static void SaveFileSAR(ProjectContainer proj, Stream stream, long startOffset)
        {
            if (proj.MySAR.FileSAR != null && proj.MySAR.FileSAR.Lines != null)
            {
                stream.Position = startOffset;

                byte[] length = EndianBitConverter.GetBytes((uint)proj.MySAR.FileSAR.Lines.Count, proj.MySAR.FileSAR.GetEndianness);
                proj.MySAR.FileSAR.StartFile[0x00] = length[0];
                proj.MySAR.FileSAR.StartFile[0x01] = length[1];
                proj.MySAR.FileSAR.StartFile[0x02] = length[2];
                proj.MySAR.FileSAR.StartFile[0x03] = length[3];

                stream.Write(proj.MySAR.FileSAR.StartFile, 0, proj.MySAR.FileSAR.StartFile.Length);

                var Items = proj.MySAR.NodeSAR.Items.Cast<ObjectNode>();
                ushort[] Order = (from obj in Items select obj.ObjLineRef).ToArray();

                for (int i = 0; i < Order.Length; i++)
                {
                    byte[] b = proj.MySAR.FileSAR.Lines[Order[i]].Z__ReturnLineClone();
                    stream.Write(b, 0, b.Length);
                }

                PutNeededPadding(stream);
            }
        }

        public static void SaveFileEAR(ProjectContainer proj, Stream stream, long startOffset)
        {
            if (proj.MyEAR.FileEAR != null && proj.MyEAR.FileEAR.Lines != null)
            {
                stream.Position = startOffset;

                byte[] length = EndianBitConverter.GetBytes((uint)proj.MyEAR.FileEAR.Lines.Count, proj.MyEAR.FileEAR.GetEndianness);
                proj.MyEAR.FileEAR.StartFile[0x00] = length[0];
                proj.MyEAR.FileEAR.StartFile[0x01] = length[1];
                proj.MyEAR.FileEAR.StartFile[0x02] = length[2];
                proj.MyEAR.FileEAR.StartFile[0x03] = length[3];

                stream.Write(proj.MyEAR.FileEAR.StartFile, 0, proj.MyEAR.FileEAR.StartFile.Length);

                var Items = proj.MyEAR.NodeEAR.Items.Cast<ObjectNode>();
                ushort[] Order = (from obj in Items select obj.ObjLineRef).ToArray();

                for (int i = 0; i < Order.Length; i++)
                {
                    byte[] b = proj.MyEAR.FileEAR.Lines[Order[i]].Z__ReturnLineClone();
                    stream.Write(b, 0, b.Length);
                }

                PutNeededPadding(stream);
            }
        }

        public static void SaveFileEMI(ProjectContainer proj, Stream stream, long startOffset)
        {
            if (proj.MyEMI.FileEMI != null && proj.MyEMI.FileEMI.Lines != null)
            {
                stream.Position = startOffset;

                byte[] length = EndianBitConverter.GetBytes((uint)proj.MyEMI.FileEMI.Lines.Count, proj.MyEMI.FileEMI.GetEndianness);
                proj.MyEMI.FileEMI.StartFile[0x00] = length[0];
                proj.MyEMI.FileEMI.StartFile[0x01] = length[1];
                proj.MyEMI.FileEMI.StartFile[0x02] = length[2];
                proj.MyEMI.FileEMI.StartFile[0x03] = length[3];

                stream.Write(proj.MyEMI.FileEMI.StartFile, 0, proj.MyEMI.FileEMI.StartFile.Length);

                var Items = proj.MyEMI.NodeEMI.Items.Cast<ObjectNode>();
                ushort[] Order = (from obj in Items select obj.ObjLineRef).ToArray();

                for (int i = 0; i < Order.Length; i++)
                {
                    byte[] b = proj.MyEMI.FileEMI.Lines[Order[i]].Z__ReturnLineClone();
                    stream.Write(b, 0, b.Length);
                }

                PutNeededPadding(stream);
            }
        }

        public static void SaveFileESE(ProjectContainer proj, Stream stream, long startOffset)
        {
            if (proj.MyESE.FileESE != null && proj.MyESE.FileESE.Lines != null)
            {
                stream.Position = startOffset;

                byte[] length = EndianBitConverter.GetBytes((ushort)proj.MyESE.FileESE.Lines.Count, proj.MyESE.FileESE.GetEndianness);
                proj.MyESE.FileESE.StartFile[0x06] = length[0];
                proj.MyESE.FileESE.StartFile[0x07] = length[1];

                stream.Write(proj.MyESE.FileESE.StartFile, 0, proj.MyESE.FileESE.StartFile.Length);

                var Items = proj.MyESE.NodeESE.Items.Cast<ObjectNode>();
                ushort[] Order = (from obj in Items select obj.ObjLineRef).ToArray();

                for (int i = 0; i < Order.Length; i++)
                {
                    byte[] b = proj.MyESE.FileESE.Lines[Order[i]].Z__ReturnLineClone();
                    stream.Write(b, 0, b.Length);
                }

                PutNeededPadding(stream);
            }
        }

        public static void SaveFileQuadCustom(Stream stream)
        {
            if (SceneManager.MyQuadCustom.FileQuadCustom != null && SceneManager.MyQuadCustom.FileQuadCustom.Lines != null)
            {
                byte[] count = BitConverter.GetBytes(SceneManager.MyQuadCustom.FileQuadCustom.Lines.Count);
                byte[] byteArryLength = BitConverter.GetBytes(ZFileConsts.QuadCustomLineArrayLength);

                byte[] header = new byte[32];
                header[0x00] = 0x51;//Q
                header[0x01] = 0x55;//U
                header[0x02] = 0x41;//A
                header[0x03] = 0x44;//D
                header[0x04] = 0x43;//C
                header[0x05] = 0x55;//U
                header[0x06] = 0x53;//S
                header[0x07] = 0x54;//T
                header[0x08] = 0x4F;//O
                header[0x09] = 0x4D;//M
                header[0x0A] = 0x20;// 
                header[0x0B] = 0x42;//B
                header[0x0C] = 0x49;//I
                header[0x0D] = 0x4E;//N
                header[0x0E] = 0x0D;//new line
                header[0x0F] = 0x0A;//new line
                header[0x10] = 0x56;//V
                header[0x11] = 0x30;//0
                header[0x12] = 0x30;//0
                header[0x13] = 0x31;//1
                header[0x14] = 0x00;
                header[0x15] = 0x00;
                header[0x16] = 0x00;
                header[0x17] = 0x00;
                header[0x18] = 0x00;
                header[0x19] = 0x00;
                header[0x1A] = 0x00;
                header[0x1B] = 0x00;
                header[0x1C] = byteArryLength[0];
                header[0x1D] = byteArryLength[1];
                header[0x1E] = count[0];
                header[0x1F] = count[1];

                stream.Write(header, 0, header.Length);

                var Items = SceneManager.MyQuadCustom.NodeQuadCustom.Items.Cast<ObjectNode>();
                ushort[] Order = (from obj in Items select obj.ObjLineRef).ToArray();

                for (int i = 0; i < Order.Length; i++)
                {
                    byte[] b = SceneManager.MyQuadCustom.FileQuadCustom.Lines[Order[i]].Z__ReturnLineClone();
                    stream.Write(b, 0, b.Length);
                }

                for (int i = 0; i < Order.Length; i++)
                {
                    var utf8 = SceneManager.MyQuadCustom.FileQuadCustom.Texts[Order[i]];
                    var bText = utf8.GetUsedSpace();
                    byte[] length = BitConverter.GetBytes((ushort)bText.Length);
                    stream.Write(length, 0, length.Length);
                    stream.Write(bText);
                }
            }
        }

        public static void SaveFileLIT(ProjectContainer proj, Stream stream, long startOffset)
        {
            if (proj.MyLIT.FileLIT != null && proj.MyLIT.FileLIT.LightGroups.Lines != null && proj.MyLIT.FileLIT.LightEntrys.Lines != null)
            {
                // verificar quantidade de groups;
                // verificar quantidade de entry de cada grupo;

                HashSet<INDEX> GroupsIDs = [];
                foreach (var item in proj.MyLIT.FileLIT.LightGroups.InternalID_GroupOrderID)
                {
                    GroupsIDs.Add(item.Value);
                }
                foreach (var item in proj.MyLIT.FileLIT.LightEntrys.GroupConnection)
                {
                    GroupsIDs.Add(item.Value.GroupOrderID);
                }
                int groupCount = GroupsIDs.OrderBy(x => x).LastOrDefault() + 1;
                if (GroupsIDs.Count == 0)
                {
                    groupCount = 0;
                }

                stream.Position = startOffset;

                byte[] length = EndianBitConverter.GetBytes((ushort)groupCount, proj.MyLIT.FileLIT.GetEndianness);
                stream.Write(length, 0, 2);
                stream.Write(proj.MyLIT.FileLIT.HeaderFile, 0, 2);

                //pega a ordem certa dos grupos
                var GroupOrderID_InternalID = proj.MyLIT.FileLIT.LightGroups.InternalID_GroupOrderID.ToDictionary(v => v.Value, k => k.Key);

                //calculo tamanho do header parte dos offset
                int FirstOffset = 4 + (4 * groupCount);
                uint nextOffset = (uint)FirstOffset;

                for (ushort i = 0; i < groupCount; i++)
                {
                    if (GroupsIDs.Contains(i))
                    {
                        stream.Position = 4 + (4 * i);
                        byte[] bNextOffset = EndianBitConverter.GetBytes((uint)nextOffset, proj.MyLIT.FileLIT.GetEndianness);
                        stream.Write(bNextOffset, 0, bNextOffset.Length);

                        stream.Position = nextOffset + startOffset;

                        byte[] arr = null;
                        if (GroupOrderID_InternalID.ContainsKey(i))
                        {
                            arr = proj.MyLIT.FileLIT.LightGroups.Lines[GroupOrderID_InternalID[i]].Z__ReturnLineClone();
                        }
                        else if (proj.MyLIT.FileLIT.GetRe4Version == IsRe4Version3.V2007PS2)
                        {
                            arr = new byte[100];
                        }
                        else
                        {
                            arr = new byte[260];
                        }

                        var entrysIDs = proj.MyLIT.FileLIT.LightEntrys.GroupConnection.Where(x => x.Value.GroupOrderID == i).ToArray();
                        int entryCount = entrysIDs.Length;
                        byte[] bEntryCount = EndianBitConverter.GetBytes((uint)entryCount, proj.MyLIT.FileLIT.GetEndianness);
                        arr[4] = bEntryCount[0];
                        arr[5] = bEntryCount[1];
                        arr[6] = bEntryCount[2];
                        arr[7] = bEntryCount[3];

                        stream.Write(arr, 0, arr.Length);

                        for (int j = 0; j < entryCount; j++)
                        {
                            byte[] e = proj.MyLIT.FileLIT.LightEntrys.Lines[entrysIDs.Where(x => x.Value.EntryOrderID == j).FirstOrDefault().Key].Z__ReturnLineClone();
                            stream.Write(e, 0, e.Length);
                        }

                        nextOffset = (uint)(stream.Position - startOffset);
                    }
                }

                PutNeededPadding(stream);
            }
        }

        public static void SaveFileEFFBLOB(ProjectContainer proj, Stream stream, long startOffset)
        {
            if (proj.MyEFF.FileEFF != null)
            {
                EFF_SPLIT.TableIndex table0 = new EFF_SPLIT.TableIndex((uint)proj.MyEFF.FileEFF._Table0.TableLines.Count);
                for (int i = 0; i < proj.MyEFF.FileEFF._Table0.TableLines.Count; i++)
                {
                    table0.Entries[i] = new EFF_SPLIT.TableEntry();
                    table0.Entries[i].Value = proj.MyEFF.FileEFF._Table0.TableLines.Where(x => x.Value.OrderID == i).Select(x => x.Value.Line).FirstOrDefault()?.Z__ReturnLineClone() ?? new byte[8];
                }

                EFF_SPLIT.TableIndex table1 = new EFF_SPLIT.TableIndex((uint)proj.MyEFF.FileEFF._Table1.TableLines.Count);
                for (int i = 0; i < proj.MyEFF.FileEFF._Table1.TableLines.Count; i++)
                {
                    table1.Entries[i] = new EFF_SPLIT.TableEntry();
                    table1.Entries[i].Value = proj.MyEFF.FileEFF._Table1.TableLines.Where(x => x.Value.OrderID == i).Select(x => x.Value.Line).FirstOrDefault()?.Z__ReturnLineClone() ?? new byte[8];
                }

                EFF_SPLIT.TableIndex table2 = new EFF_SPLIT.TableIndex((uint)proj.MyEFF.FileEFF._Table2.TableLines.Count);
                for (int i = 0; i < proj.MyEFF.FileEFF._Table2.TableLines.Count; i++)
                {
                    table2.Entries[i] = new EFF_SPLIT.TableEntry();
                    table2.Entries[i].Value = proj.MyEFF.FileEFF._Table2.TableLines.Where(x => x.Value.OrderID == i).Select(x => x.Value.Line).FirstOrDefault()?.Z__ReturnLineClone() ?? new byte[8];
                }

                EFF_SPLIT.TableIndex table3 = new EFF_SPLIT.TableIndex((uint)proj.MyEFF.FileEFF._Table3.TableLines.Count);
                for (int i = 0; i < proj.MyEFF.FileEFF._Table3.TableLines.Count; i++)
                {
                    table3.Entries[i] = new EFF_SPLIT.TableEntry();
                    table3.Entries[i].Value = proj.MyEFF.FileEFF._Table3.TableLines.Where(x => x.Value.OrderID == i).Select(x => x.Value.Line).FirstOrDefault()?.Z__ReturnLineClone() ?? new byte[8];
                }

                EFF_SPLIT.TableIndex table4 = new EFF_SPLIT.TableIndex((uint)proj.MyEFF.FileEFF._Table4.TableLines.Count);
                for (int i = 0; i < proj.MyEFF.FileEFF._Table4.TableLines.Count; i++)
                {
                    table4.Entries[i] = new EFF_SPLIT.TableEntry();
                    table4.Entries[i].Value = proj.MyEFF.FileEFF._Table4.TableLines.Where(x => x.Value.OrderID == i).Select(x => x.Value.Line).FirstOrDefault()?.Z__ReturnLineClone() ?? new byte[8];
                }

                EFF_SPLIT.TableIndex table6 = new EFF_SPLIT.TableIndex((uint)proj.MyEFF.FileEFF._Table6.TableLines.Count);
                for (int i = 0; i < proj.MyEFF.FileEFF._Table6.TableLines.Count; i++)
                {
                    table6.Entries[i] = new EFF_SPLIT.TableEntry();
                    table6.Entries[i].Value = proj.MyEFF.FileEFF._Table6.TableLines.Where(x => x.Value.OrderID == i).Select(x => x.Value.Line).FirstOrDefault()?.Z__ReturnLineClone() ?? new byte[32];
                }

                int table9GroupCount = proj.MyEFF.FileEFF._Table9.Table9Lines.Count != 0 ? proj.MyEFF.FileEFF._Table9.Table9Lines.Max(x => x.Value.GroupOrderID) + 1 : 0;
                EFF_SPLIT.Table09 table9 = new EFF_SPLIT.Table09((uint)table9GroupCount);
                for (int i = 0; i < table9GroupCount; i++)
                {
                    var selected = proj.MyEFF.FileEFF._Table9.Table9Lines.Where(x => x.Value.GroupOrderID == i);
                    int table9EntryCount = selected.Count() != 0 ? selected.Max(x => x.Value.EntryOrderID) + 1 : 0;
                    table9.Entries[i] = new EFF_SPLIT.TableIndex((uint)table9EntryCount);

                    for (int j = 0; j < table9EntryCount; j++)
                    {
                        table9.Entries[i].Entries[j] = new EFF_SPLIT.TableEntry();
                        table9.Entries[i].Entries[j].Value = selected.Where(x => x.Value.EntryOrderID == j).Select(x => x.Value.Line).FirstOrDefault()?.Z__ReturnLineClone() ?? new byte[40];
                    }
                }

                byte[] content = new byte[46];
                content[0x08] = 0xFE;
                content[0x22] = 0x10;

                EFF_SPLIT.TableEffectType table7 = null;
                EFF_SPLIT.TableEffectType table8 = null;

                {
                    //table7
                    var selectedtable7 = proj.MyEFF.FileEFF._TableEffectEntry.EffectEntry.Where(x => x.Value.TableID == EffectEntryTableID.Table7);
                    int table7GroupCount = selectedtable7.Count() != 0 ? selectedtable7.Max(x => x.Value.GroupOrderID) + 1 : 0;
                    if (proj.MyEFF.FileEFF._Table7_Effect0_Group.Table_Effect_Group.Count > table7GroupCount)
                    {
                        table7GroupCount = proj.MyEFF.FileEFF._Table7_Effect0_Group.Table_Effect_Group.Count;
                    }

                    table7 = new EFF_SPLIT.TableEffectType((uint)table7GroupCount);

                    for (int i = 0; i < table7GroupCount; i++)
                    {
                        var selectedtable7GroupEntries = selectedtable7.Where(x => x.Value.GroupOrderID == i);
                        int selectedtable7GroupEntriesCount = selectedtable7GroupEntries.Count() != 0 ? selectedtable7GroupEntries.Max(x => x.Value.EntryOrderID) + 1 : 0;

                        byte[] header = proj.MyEFF.FileEFF._Table7_Effect0_Group.Table_Effect_Group.Where(x => x.Value.OrderID == i).Select(x => x.Value.Line).FirstOrDefault()?.Z__ReturnLineClone() ?? content;
                        byte[] headerFix = new byte[48];
                        EndianBitConverter.GetBytes((ushort)selectedtable7GroupEntriesCount, proj.MyEFF.FileEFF.Endian).CopyTo(headerFix, 0);
                        header.CopyTo(headerFix, 2);

                        table7.Groups[i] = new EFF_SPLIT.EffectGroup((uint)selectedtable7GroupEntriesCount);
                        table7.Groups[i].Header = headerFix;

                        for (int j = 0; j < selectedtable7GroupEntriesCount; j++)
                        {
                            var Entry = selectedtable7GroupEntries.Where(x => x.Value.EntryOrderID == j).Select(x => x.Value.Line).FirstOrDefault()?.Z__ReturnLineClone() ?? new byte[300];
                            table7.Groups[i].Entries[j] = new EFF_SPLIT.EffectEntry();
                            table7.Groups[i].Entries[j].Value = Entry;
                        }
                    }
                }

                {
                    //table8
                    var selectedtable8 = proj.MyEFF.FileEFF._TableEffectEntry.EffectEntry.Where(x => x.Value.TableID == EffectEntryTableID.Table8);
                    int table8GroupCount = selectedtable8.Count() != 0 ? selectedtable8.Max(x => x.Value.GroupOrderID) + 1 : 0;
                    if (proj.MyEFF.FileEFF._Table8_Effect1_Group.Table_Effect_Group.Count > table8GroupCount)
                    {
                        table8GroupCount = proj.MyEFF.FileEFF._Table8_Effect1_Group.Table_Effect_Group.Count;
                    }

                    table8 = new EFF_SPLIT.TableEffectType((uint)table8GroupCount);

                    for (int i = 0; i < table8GroupCount; i++)
                    {
                        var selectedtable8GroupEntries = selectedtable8.Where(x => x.Value.GroupOrderID == i);
                        int selectedtable8GroupEntriesCount = selectedtable8GroupEntries.Count() != 0 ? selectedtable8GroupEntries.Max(x => x.Value.EntryOrderID) + 1 : 0;

                        byte[] header = proj.MyEFF.FileEFF._Table8_Effect1_Group.Table_Effect_Group.Where(x => x.Value.OrderID == i).Select(x => x.Value.Line).FirstOrDefault()?.Z__ReturnLineClone() ?? content;
                        byte[] headerFix = new byte[48];
                        EndianBitConverter.GetBytes((ushort)selectedtable8GroupEntriesCount, proj.MyEFF.FileEFF.Endian).CopyTo(headerFix, 0);
                        header.CopyTo(headerFix, 2);

                        table8.Groups[i] = new EFF_SPLIT.EffectGroup((uint)selectedtable8GroupEntriesCount);
                        table8.Groups[i].Header = headerFix;

                        for (int j = 0; j < selectedtable8GroupEntriesCount; j++)
                        {
                            var Entry = selectedtable8GroupEntries.Where(x => x.Value.EntryOrderID == j).Select(x => x.Value.Line).FirstOrDefault()?.Z__ReturnLineClone() ?? new byte[300];
                            table8.Groups[i].Entries[j] = new EFF_SPLIT.EffectEntry();
                            table8.Groups[i].Entries[j].Value = Entry;
                        }
                    }

                }

                EFF_SPLIT.TablesGroup tablesGroup = new EFF_SPLIT.TablesGroup();
                tablesGroup.Table00 = table0;
                tablesGroup.Table01 = table1;
                tablesGroup.Table02 = table2;
                tablesGroup.Table03 = table3;
                tablesGroup.Table04 = table4;
                tablesGroup.Table06 = table6;
                tablesGroup.Table09 = table9;
                tablesGroup.Table07_Effect_0_Type = table7;
                tablesGroup.Table08_Effect_1_Type = table8;

                EFF_SPLIT.Join join = new EFF_SPLIT.Join(tablesGroup);
                stream.Position = startOffset;
                join.Create_EFF_File(stream, proj.MyEFF.FileEFF.Endian);
            }
        }

        /// <summary>
        /// atenção codigo quebrado, tem que arrumar antes de liberar a tool.
        /// </summary>
        public static unsafe void SaveFileCAM(ProjectContainer proj, Stream stream, long startOffset) 
        {
            if (proj?.MyCAM?.FileCAM != null)
            {
                EndianBinaryWriter bw = new EndianBinaryWriter(stream, proj.MyCAM.FileCAM.GetEndianness);
                bw.Position = startOffset;

                byte nCdat = (byte)proj.MyCAM.FileCAM.CAM_Table3.Lines.Count;
                byte nAdat = proj.MyCAM.FileCAM.CAM_Table1.Lines.Count > proj.MyCAM.FileCAM.CAM_Table2.Lines.Count ?
                (byte)proj.MyCAM.FileCAM.CAM_Table1.Lines.Count : (byte)proj.MyCAM.FileCAM.CAM_Table2.Lines.Count;
                byte nLdat = (byte)proj.MyCAM.FileCAM.CAM_Table4.Lines.Count;

                byte[] header = proj.MyCAM.FileCAM.StartFile.Clone();
                header[4] = nCdat;
                header[5] = nAdat;
                header[6] = nLdat;
                bw.Write(header);

                // TABLE 1 -------------------
                (long OffsetToAreaData, long OffsetToCameraData)[] OffsetTable1 = new (long OffsetToAreaData, long OffsetToCameraData)[nAdat];

                var ItemsT1 = proj.MyCAM.NodeCAM_Table1.Items.Cast<ObjectNode>();
                ushort[] OrderT1 = (from obj in ItemsT1 select obj.ObjLineRef).ToArray();

                for (int i = 0; i < nAdat; i++)
                {
                    if (i < OrderT1.Length)
                    {
                        byte[] b = proj.MyCAM.FileCAM.CAM_Table1.Lines[OrderT1[i]].Line.Z__ReturnLineClone();
                        bw.Write(b);
                    }
                    else
                    {
                        bw.Write(new byte[8]);
                    }

                    long OffsetToAreaData = bw.Position;

                    if (proj.MyCAM.FileCAM.GetRe4Version == IsRe4Version4.PS4NS)
                    {
                        bw.Write(new byte[8]); // offset 64 bits
                    }
                    else 
                    {
                        bw.Write(new byte[4]); // offset 32 bits
                    }

                    long OffsetToCameraData = bw.Position;

                    if (proj.MyCAM.FileCAM.GetRe4Version == IsRe4Version4.PS4NS)
                    {
                        bw.Write(new byte[8]); // offset 64 bits
                    }
                    else
                    {
                        bw.Write(new byte[4]); // offset 32 bits
                    }

                    OffsetTable1[i] = (OffsetToAreaData, OffsetToCameraData);
                }

                // TABLE 2 -------------------
                (long OffsetToVerticesCount, long OffsetToVerticies)[] OffsetTable2 = new (long OffsetToVerticesCount, long OffsetToVerticies)[nAdat];

                Dictionary<ushort, uint> Table2ThisOffset = new Dictionary<ushort, uint>();

                var ItemsT2 = proj.MyCAM.NodeCAM_Table2.Items.Cast<ObjectNode>();
                ushort[] OrderT2 = (from obj in ItemsT2 select obj.ObjLineRef).ToArray();

                for (int i = 0; i < nAdat; i++)
                {
                    Table2ThisOffset.Add(OrderT2[i], (uint)(bw.Position - startOffset));

                    if (i < OrderT2.Length)
                    {
                        byte[] b = proj.MyCAM.FileCAM.CAM_Table2.Lines[OrderT2[i]].Line.Z__ReturnLineClone();
                        bw.Write(b);
                    }
                    else
                    {
                        bw.Write(new byte[40]);
                    }

                    long OffsetToVerticesCount = bw.Position;

                    if (proj.MyCAM.FileCAM.GetRe4Version == IsRe4Version4.PS4NS)
                    {
                        bw.Write(new byte[8]); // offset 32 bits mais padding de 4 bytes
                    }
                    else
                    {
                        bw.Write(new byte[4]); // offset 32 bits
                    }

                    long OffsetToVerticies = bw.Position;

                    if (proj.MyCAM.FileCAM.GetRe4Version == IsRe4Version4.PS4NS)
                    {
                        bw.Write(new byte[8]); // offset 64 bits
                    }
                    else
                    {
                        bw.Write(new byte[4]); // offset 32 bits
                    }

                    OffsetTable2[i] = (OffsetToVerticesCount, OffsetToVerticies);
                }

                // TABLE 3 -------------------
                (bool HasFrames, long OffsetToFrames, long OffsetToAmount, long OffsetToCameraPositions, long OffsetToTargetPositions, long OffsetToRoll, long OffsetToFov)[] OffsetTable3 = new 
                (bool HasFrames, long OffsetToFrames, long OffsetToAmount, long OffsetToCameraPositions, long OffsetToTargetPositions, long OffsetToRoll, long OffsetToFov)[nCdat];

                Dictionary<ushort, uint> Table3ThisOffset = new Dictionary<ushort, uint>();

                var ItemsT3 = proj.MyCAM.NodeCAM_Table3.Items.Cast<ObjectNode>();
                ushort[] OrderT3 = (from obj in ItemsT3 select obj.ObjLineRef).ToArray();

                for (int i = 0; i < nCdat; i++)
                {
                    Table3ThisOffset.Add(OrderT3[i], (uint)(bw.Position - startOffset));

                    byte CameraType = 0;
                    if (i < OrderT3.Length)
                    {
                        byte[] b = proj.MyCAM.FileCAM.CAM_Table3.Lines[OrderT3[i]].Line.Z__ReturnLineClone();
                        bw.Write(b);

                        // so define essa variavel aqui onde a entry é valida
                        CameraType = proj.MyCAM.FileCAM.CAM_Table3.Lines[OrderT3[i]].Line.Value.CameraType__CAM_Table_3;
                    }
                    else
                    {
                        bw.Write(new byte[16]);
                    }

                    bool HasFrames = CameraType == 6 || CameraType == 7;
                    long OffsetToFrames = bw.Position;

                    if (proj.MyCAM.FileCAM.GetRe4Version == IsRe4Version4.PS4NS)
                    {
                        if (HasFrames)
                        {
                            bw.Write(new byte[8]); // offset 64 bits
                        }
                        else if (i < OrderT3.Length)
                        {
                            bw.Write(proj.MyCAM.FileCAM.CAM_Table3.Lines[OrderT3[i]].Line.Frame_Offset_Garbage_Data.Value.Garbage_Data__PS4NS.GetValue());
                        }
                    }
                    else 
                    {
                        if (HasFrames)
                        {
                            bw.Write(new byte[4]); // offset 32 bits
                        }
                        else if (i < OrderT3.Length)
                        {
                            bw.Write(proj.MyCAM.FileCAM.CAM_Table3.Lines[OrderT3[i]].Line.Frame_Offset_Garbage_Data.Value.Garbage_Data__UHD.GetValue()); // somente os primeiros 4 bytes
                        }
                    }

                    byte[] FloorRatio_Or_Target = new byte[12];
                    for (int j = 0; j < 12 && i < OrderT3.Length; j++)
                    {
                        FloorRatio_Or_Target[j] = proj.MyCAM.FileCAM.CAM_Table3.Lines[OrderT3[i]].Line.FloorRatio_Or_Target.Value.Arr[j];
                    }
                    bw.Write(FloorRatio_Or_Target);

                    long OffsetToNumberPoints = bw.Position;
                    bw.Write(new byte[4]); // campo NumberPoints

                    long OffsetToCameraPositions = bw.Position;

                    if (proj.MyCAM.FileCAM.GetRe4Version == IsRe4Version4.PS4NS)
                    {
                        bw.Write(new byte[8]); // offset 64 bits
                    }
                    else
                    {
                        bw.Write(new byte[4]); // offset 32 bits
                    }

                    long OffsetToTargetPositions = bw.Position;

                    if (proj.MyCAM.FileCAM.GetRe4Version == IsRe4Version4.PS4NS)
                    {
                        bw.Write(new byte[8]); // offset 64 bits
                    }
                    else
                    {
                        bw.Write(new byte[4]); // offset 32 bits
                    }

                    long OffsetToRoll = bw.Position;

                    if (proj.MyCAM.FileCAM.GetRe4Version == IsRe4Version4.PS4NS)
                    {
                        bw.Write(new byte[8]); // offset 64 bits
                    }
                    else
                    {
                        bw.Write(new byte[4]); // offset 32 bits
                    }

                    long OffsetToFov = bw.Position;

                    if (proj.MyCAM.FileCAM.GetRe4Version == IsRe4Version4.PS4NS)
                    {
                        bw.Write(new byte[8]); // offset 64 bits
                    }
                    else
                    {
                        bw.Write(new byte[4]); // offset 32 bits
                    }

                    OffsetTable3[i] = (HasFrames, OffsetToFrames, OffsetToNumberPoints, OffsetToCameraPositions, OffsetToTargetPositions, OffsetToRoll, OffsetToFov);
                }

                // TABLE 4 -------------------
                var ItemsT4 = proj.MyCAM.NodeCAM_Table4.Items.Cast<ObjectNode>();
                ushort[] OrderT4 = (from obj in ItemsT4 select obj.ObjLineRef).ToArray();

                for (int i = 0; i < nLdat; i++)
                {
                    if (i < OrderT4.Length)
                    {
                        byte[] b = proj.MyCAM.FileCAM.CAM_Table4.Lines[OrderT4[i]].Line.Z__ReturnLineClone();
                        bw.Write(b);
                    }
                    else
                    {
                        bw.Write(new byte[16]);
                    }
                }

                // posição para o conteudo abaixo
                long OffsetAreaTemp = bw.Position;

                // define os offsets da table 1
                for (int i = 0; i < nAdat && i < OrderT1.Length; i++)
                {
                    ushort AreaDataInID = proj.MyCAM.FileCAM.CAM_Table1.Lines[OrderT1[i]].Line.AreaDataLineID;
                    ushort CameraDataInID = proj.MyCAM.FileCAM.CAM_Table1.Lines[OrderT1[i]].Line.CameraDataLineID;

                    if (Table2ThisOffset.ContainsKey(AreaDataInID))
                    {
                        bw.Position = OffsetTable1[i].OffsetToAreaData;
                        bw.Write(Table2ThisOffset[AreaDataInID]);
                    }
              
                    if (Table3ThisOffset.ContainsKey(CameraDataInID))
                    {
                        bw.Position = OffsetTable1[i].OffsetToCameraData;
                        bw.Write(Table3ThisOffset[CameraDataInID]);
                    }
                }


                // offset areas // codigo provisorio permanente

                //--- table 2 triggerZone
                // nesse dicionario define quais onfset já foram usados, evitando duplicatas no arquivo.
                Dictionary<ONFSETID, (uint finalOffset, int verticesCount)> Table2_OnfsetIdDic = [];

                for (int i = 0; i < nAdat; i++)
                {
                    if (i < OrderT2.Length)
                    {
                        ONFSETID Vertices_OnfsetID = proj.MyCAM.FileCAM.CAM_Table2.Lines[OrderT2[i]].Line.Vertices_OnfsetID;

                        bw.Position = OffsetAreaTemp;

                        uint offsetToSet = 0; // se não tem dados fica tudo zerado
                        int verticesCount = 0;

                        if (Table2_OnfsetIdDic.ContainsKey(Vertices_OnfsetID))
                        {
                            offsetToSet = Table2_OnfsetIdDic[Vertices_OnfsetID].finalOffset;
                            verticesCount = Table2_OnfsetIdDic[Vertices_OnfsetID].verticesCount;
                        }
                        else if (proj.MyCAM.FileCAM.CAM_TriggerZone_Points.InvDic.ContainsKey(Vertices_OnfsetID))
                        {
                            offsetToSet = (uint)(OffsetAreaTemp - startOffset);
                            verticesCount = proj.MyCAM.FileCAM.CAM_TriggerZone_Points.InvDic[Vertices_OnfsetID].Count;

                            foreach (var pointInternalID in proj.MyCAM.FileCAM.CAM_TriggerZone_Points.InvDic[Vertices_OnfsetID])
                            {
                                if (proj.MyCAM.FileCAM.CAM_TriggerZone_Points.Vertices.TryGetValue(pointInternalID, out var vec))
                                {
                                    bw.Write((float)vec.X);
                                    bw.Write((float)vec.Y);
                                    bw.Write((float)vec.Z);
                                }
                                else
                                {
                                    bw.Write((float)0);
                                    bw.Write((float)0);
                                    bw.Write((float)0);
                                }
                            }

                            Table2_OnfsetIdDic.Add(Vertices_OnfsetID, (offsetToSet, verticesCount));
                        }

                        OffsetAreaTemp = bw.Position;

                        bw.Position = OffsetTable2[i].OffsetToVerticesCount;
                        bw.Write(verticesCount);
                        bw.Position = OffsetTable2[i].OffsetToVerticies;
                        bw.Write(offsetToSet);
                    }
                }

                // offsets table 3 ------------
                int[] Table3ObjectCamCount = new int[nCdat];


                //conteudos por onfset, mais a quantidade maxima que tem que colocar, depois o offset em onde foi colocado
                Dictionary<ONFSETID, (int maxCount, uint? finalOffset)> countByOnfset_Dic = [];
                // caso o osiario não definiu um onfsetID correto ainda assim tem que colocar os valores no arquivos considerando a qunatidade de CAM_Camera_Objects
                Dictionary<CamSubPartOnfsetID, (int maxCount, uint? finalOffset)> missingFieldsCounts = [];
                missingFieldsCounts.Add(CamSubPartOnfsetID.CamPos, (0, null));
                missingFieldsCounts.Add(CamSubPartOnfsetID.Target, (0, null));
                missingFieldsCounts.Add(CamSubPartOnfsetID.Roll, (0, null));
                missingFieldsCounts.Add(CamSubPartOnfsetID.Fov, (0, null));
                missingFieldsCounts.Add(CamSubPartOnfsetID.Frame, (0, null));


                // lista na mesma ordem que a tabela 3 no arquivo CAM final
                ONFSETID[] Frames_Arr = new ONFSETID[nCdat];
                ONFSETID[] Camera_Positions_Arr = new ONFSETID[nCdat];
                ONFSETID[] Target_Arr = new ONFSETID[nCdat];
                ONFSETID[] Roll_Arr = new ONFSETID[nCdat];
                ONFSETID[] Fov_Arr = new ONFSETID[nCdat];
          
                for (int i = 0; i < nCdat; i++)
                {
                    int ccount = 0;

                    if (i < OrderT3.Length && proj.MyCAM.FileCAM.CAM_Camera_Objects.InvDic.ContainsKey(OrderT3[i]) && proj.MyCAM.FileCAM.CAM_Table3.Lines.ContainsKey(OrderT3[i]))
                    {
                       ushort InternalID_Table3 = OrderT3[i];

                        ccount = proj.MyCAM.FileCAM.CAM_Camera_Objects.InvDic[InternalID_Table3].Count;
                        if (ccount > 500) { ccount = 500; }

                        //-----------------

                        var CamPos_Arr_OnfsetID = proj.MyCAM.FileCAM.CAM_Table3.Lines[InternalID_Table3].Line.CamPos_Arr_OnfsetID;

                        if (CamPos_Arr_OnfsetID != 0
                            && proj.MyCAM.FileCAM.CAM_Camera_SubParts.OnfsetID_Arr.ContainsKey(CamPos_Arr_OnfsetID)
                            && proj.MyCAM.FileCAM.CAM_Camera_SubParts.OnfsetID_Arr[CamPos_Arr_OnfsetID].OnfsetType == CamSubPartOnfsetID.CamPos)
                        {
                            if (countByOnfset_Dic.ContainsKey(CamPos_Arr_OnfsetID))
                            {
                                var val = countByOnfset_Dic[CamPos_Arr_OnfsetID];
                                if (ccount > val.maxCount) { val.maxCount = ccount; }
                                countByOnfset_Dic[CamPos_Arr_OnfsetID] = val;
                            }
                            else
                            {
                                countByOnfset_Dic.Add(CamPos_Arr_OnfsetID, (ccount, null));
                            }

                            Camera_Positions_Arr[i] = CamPos_Arr_OnfsetID;
                        }
                        else 
                        {
                            if (missingFieldsCounts[CamSubPartOnfsetID.CamPos].maxCount < ccount)
                            {
                                var vv = missingFieldsCounts[CamSubPartOnfsetID.CamPos];
                                vv.maxCount = ccount;
                                missingFieldsCounts[CamSubPartOnfsetID.CamPos] = vv;
                            }
                        }

                        //---------

                            var Target_Arr_OnfsetID = proj.MyCAM.FileCAM.CAM_Table3.Lines[InternalID_Table3].Line.Target_Arr_OnfsetID;

                        if (Target_Arr_OnfsetID != 0
                            && proj.MyCAM.FileCAM.CAM_Camera_SubParts.OnfsetID_Arr.ContainsKey(Target_Arr_OnfsetID)
                            && proj.MyCAM.FileCAM.CAM_Camera_SubParts.OnfsetID_Arr[Target_Arr_OnfsetID].OnfsetType == CamSubPartOnfsetID.Target)
                        {
                            if (countByOnfset_Dic.ContainsKey(Target_Arr_OnfsetID))
                            {
                                var val = countByOnfset_Dic[Target_Arr_OnfsetID];
                                if (ccount > val.maxCount) { val.maxCount = ccount; }
                                countByOnfset_Dic[Target_Arr_OnfsetID] = val;
                            }
                            else
                            {
                                countByOnfset_Dic.Add(Target_Arr_OnfsetID, (ccount, null));
                            }

                            Target_Arr[i] = Target_Arr_OnfsetID;
                        }
                        else
                        {
                            if (missingFieldsCounts[CamSubPartOnfsetID.Target].maxCount < ccount)
                            {
                                var vv = missingFieldsCounts[CamSubPartOnfsetID.Target];
                                vv.maxCount = ccount;
                                missingFieldsCounts[CamSubPartOnfsetID.Target] = vv;
                            }
                        }

                        //---------

                        var Roll_Arr_OnfsetID = proj.MyCAM.FileCAM.CAM_Table3.Lines[InternalID_Table3].Line.Roll_Arr_OnfsetID;

                        if (Roll_Arr_OnfsetID != 0
                            && proj.MyCAM.FileCAM.CAM_Camera_SubParts.OnfsetID_Arr.ContainsKey(Roll_Arr_OnfsetID)
                            && proj.MyCAM.FileCAM.CAM_Camera_SubParts.OnfsetID_Arr[Roll_Arr_OnfsetID].OnfsetType == CamSubPartOnfsetID.Roll)
                        {
                            if (countByOnfset_Dic.ContainsKey(Roll_Arr_OnfsetID))
                            {
                                var val = countByOnfset_Dic[Roll_Arr_OnfsetID];
                                if (ccount > val.maxCount) { val.maxCount = ccount; }
                                countByOnfset_Dic[Roll_Arr_OnfsetID] = val;
                            }
                            else
                            {
                                countByOnfset_Dic.Add(Roll_Arr_OnfsetID, (ccount, null));
                            }

                            Roll_Arr[i] = Roll_Arr_OnfsetID;
                        }
                        else
                        {
                            if (missingFieldsCounts[CamSubPartOnfsetID.Roll].maxCount < ccount)
                            {
                                var vv = missingFieldsCounts[CamSubPartOnfsetID.Roll];
                                vv.maxCount = ccount;
                                missingFieldsCounts[CamSubPartOnfsetID.Roll] = vv;
                            }
                        }

                        //--------------

                        var Fov_Arr_OnfsetID = proj.MyCAM.FileCAM.CAM_Table3.Lines[InternalID_Table3].Line.Fov_Arr_OnfsetID;

                        if (Fov_Arr_OnfsetID != 0
                            && proj.MyCAM.FileCAM.CAM_Camera_SubParts.OnfsetID_Arr.ContainsKey(Fov_Arr_OnfsetID)
                            && proj.MyCAM.FileCAM.CAM_Camera_SubParts.OnfsetID_Arr[Fov_Arr_OnfsetID].OnfsetType == CamSubPartOnfsetID.Fov)
                        {
                            if (countByOnfset_Dic.ContainsKey(Fov_Arr_OnfsetID))
                            {
                                var val = countByOnfset_Dic[Fov_Arr_OnfsetID];
                                if (ccount > val.maxCount) { val.maxCount = ccount; }
                                countByOnfset_Dic[Fov_Arr_OnfsetID] = val;
                            }
                            else
                            {
                                countByOnfset_Dic.Add(Fov_Arr_OnfsetID, (ccount, null));
                            }

                            Fov_Arr[i] = Fov_Arr_OnfsetID;
                        }
                        else
                        {
                            if (missingFieldsCounts[CamSubPartOnfsetID.Fov].maxCount < ccount)
                            {
                                var vv = missingFieldsCounts[CamSubPartOnfsetID.Fov];
                                vv.maxCount = ccount;
                                missingFieldsCounts[CamSubPartOnfsetID.Fov] = vv;
                            }
                        }

                        //------------
                        var Frame_Arr_OnfsetID = proj.MyCAM.FileCAM.CAM_Table3.Lines[InternalID_Table3].Line.Frame_Arr_OnfsetID;

                        if (Frame_Arr_OnfsetID != 0 && OffsetTable3[i].HasFrames
                            && proj.MyCAM.FileCAM.CAM_Camera_SubParts.OnfsetID_Arr.ContainsKey(Frame_Arr_OnfsetID)
                            && proj.MyCAM.FileCAM.CAM_Camera_SubParts.OnfsetID_Arr[Frame_Arr_OnfsetID].OnfsetType == CamSubPartOnfsetID.Frame)
                        {
                            if (countByOnfset_Dic.ContainsKey(Frame_Arr_OnfsetID))
                            {
                                var val = countByOnfset_Dic[Frame_Arr_OnfsetID];
                                if (ccount > val.maxCount) { val.maxCount = ccount; }
                                countByOnfset_Dic[Frame_Arr_OnfsetID] = val;
                            }
                            else
                            {
                                countByOnfset_Dic.Add(Frame_Arr_OnfsetID, (ccount, null));
                            }

                            Frames_Arr[i] = Frame_Arr_OnfsetID;
                        }
                        else if (OffsetTable3[i].HasFrames)
                        {
                            if (missingFieldsCounts[CamSubPartOnfsetID.Frame].maxCount < ccount)
                            {
                                var vv = missingFieldsCounts[CamSubPartOnfsetID.Frame];
                                vv.maxCount = ccount;
                                missingFieldsCounts[CamSubPartOnfsetID.Frame] = vv;
                            }
                        }

                    }

                    Table3ObjectCamCount[i] = ccount;

                    bw.BaseStream.Position = OffsetTable3[i].OffsetToAmount;
                    bw.Write(ccount);
                }

                Func<ONFSETID, CamSubPartOnfsetID, Action<int>, Action, uint> ProcessForSubPartObj = 
                    (ONFSETID CurrentOnfsetID, CamSubPartOnfsetID CurrentCamSubPartOnfsetIDType, Action<int> toSet, Action noneSet) => 
                {
                    uint offsetToSet = 0;
                    int Count = 0;

                    if (CurrentOnfsetID != 0 && countByOnfset_Dic[CurrentOnfsetID].finalOffset.HasValue) // caso já existir no arquivo
                    {
                        offsetToSet = countByOnfset_Dic[CurrentOnfsetID].finalOffset.Value;
                        Count = countByOnfset_Dic[CurrentOnfsetID].maxCount;
                    }
                    else if (CurrentOnfsetID != 0) // o onfset é valido, e tem que por no arquivo.
                    {
                        offsetToSet = (uint)(OffsetAreaTemp - startOffset);
                        Count = countByOnfset_Dic[CurrentOnfsetID].maxCount;

                        for (int j = 0; j < Count; j++)
                        {
                            toSet(j);
                        }

                        var vv = countByOnfset_Dic[CurrentOnfsetID];
                        vv.finalOffset = offsetToSet;
                        countByOnfset_Dic[CurrentOnfsetID] = vv;
                    }
                    else // o onfset é invalido e tem que preencher com algo
                    {
                        if (missingFieldsCounts[CurrentCamSubPartOnfsetIDType].finalOffset.HasValue) // pra caso já foi preenchido uma vez
                        {
                            offsetToSet = missingFieldsCounts[CurrentCamSubPartOnfsetIDType].finalOffset.Value;
                            Count = missingFieldsCounts[CurrentCamSubPartOnfsetIDType].maxCount;
                        }
                        else // tem que preencher na primeira vez
                        {
                            offsetToSet = (uint)(OffsetAreaTemp - startOffset);
                            Count = missingFieldsCounts[CurrentCamSubPartOnfsetIDType].maxCount;

                            for (int j = 0; j < Count; j++)
                            {
                                noneSet();
                            }

                            var vv = missingFieldsCounts[CurrentCamSubPartOnfsetIDType];
                            vv.finalOffset = offsetToSet;
                            missingFieldsCounts[CurrentCamSubPartOnfsetIDType] = vv;
                        }
                    }
                    return offsetToSet;
                };



                //Camera_Positions_Arr
                for (int i = 0; i < nCdat; i++)
                {
                    var CurrentOnfsetID = Camera_Positions_Arr[i];
                    const CamSubPartOnfsetID CurrentCamSubPartOnfsetID = CamSubPartOnfsetID.CamPos;

                    bw.Position = OffsetAreaTemp;

                    uint offsetToSet = ProcessForSubPartObj(CurrentOnfsetID, CurrentCamSubPartOnfsetID,
                        (int j) => {
                            (float x, float y, float z, uint w) item = (0f, 0f, 0f, 0x0000803F);
                            if (proj.MyCAM.FileCAM.CAM_Camera_SubParts.OnfsetID_Arr[CurrentOnfsetID].SharedInID_Arr.Count > j)
                            {
                                ushort sharedID = proj.MyCAM.FileCAM.CAM_Camera_SubParts.OnfsetID_Arr[CurrentOnfsetID].SharedInID_Arr[j];
                                item = proj.MyCAM.FileCAM.CAM_Camera_SubParts.CameraPosition_Arr[sharedID];
                            }
                            bw.Write(item.x);
                            bw.Write(item.y);
                            bw.Write(item.z);
                            if (proj.MyCAM.FileCAM.GetRe4Version == IsRe4Version4.V2007PS2) { bw.Write(item.w); }
                            },
                        () => {
                            (float x, float y, float z, uint w) item = (0f, 0f, 0f, 0x0000803F);
                            bw.Write(item.x);
                            bw.Write(item.y);
                            bw.Write(item.z);
                            if (proj.MyCAM.FileCAM.GetRe4Version == IsRe4Version4.V2007PS2) { bw.Write(item.w); }
                            }
                        );

                    OffsetAreaTemp = bw.Position;
                    bw.Position = OffsetTable3[i].OffsetToCameraPositions;
                    bw.Write(offsetToSet);
                }

                //Target_Arr
                for (int i = 0; i < nCdat; i++)
                {
                    var CurrentOnfsetID = Target_Arr[i];
                    const CamSubPartOnfsetID CurrentCamSubPartOnfsetID = CamSubPartOnfsetID.Target;

                    bw.Position = OffsetAreaTemp;

                    uint offsetToSet = ProcessForSubPartObj(CurrentOnfsetID, CurrentCamSubPartOnfsetID,
                       (int j) => {
                           (float x, float y, float z, uint w) item = (0f, 0f, 0f, 0x0000803F);
                           if (proj.MyCAM.FileCAM.CAM_Camera_SubParts.OnfsetID_Arr[CurrentOnfsetID].SharedInID_Arr.Count > j)
                           {
                               ushort sharedID = proj.MyCAM.FileCAM.CAM_Camera_SubParts.OnfsetID_Arr[CurrentOnfsetID].SharedInID_Arr[j];
                               item = proj.MyCAM.FileCAM.CAM_Camera_SubParts.Target_Arr[sharedID];
                           }
                           bw.Write(item.x);
                           bw.Write(item.y);
                           bw.Write(item.z);
                           if (proj.MyCAM.FileCAM.GetRe4Version == IsRe4Version4.V2007PS2) { bw.Write(item.w); }
                           },
                       () => {
                           (float x, float y, float z, uint w) item = (0f, 0f, 0f, 0x0000803F);
                           bw.Write(item.x);
                           bw.Write(item.y);
                           bw.Write(item.z);
                           if (proj.MyCAM.FileCAM.GetRe4Version == IsRe4Version4.V2007PS2) { bw.Write(item.w); }
                           }
                    );


                    OffsetAreaTemp = bw.Position;
                    bw.Position = OffsetTable3[i].OffsetToTargetPositions;
                    bw.Write(offsetToSet);
                }

                //Roll_Arr
                for (int i = 0; i < nCdat; i++)
                {
                    bw.Position = OffsetAreaTemp;

                    var CurrentOnfsetID = Roll_Arr[i];
                    const CamSubPartOnfsetID CurrentCamSubPartOnfsetID = CamSubPartOnfsetID.Roll;

                    uint offsetToSet = ProcessForSubPartObj(CurrentOnfsetID, CurrentCamSubPartOnfsetID,
                    (int j) => {
                        float item = 0f;
                        if (proj.MyCAM.FileCAM.CAM_Camera_SubParts.OnfsetID_Arr[CurrentOnfsetID].SharedInID_Arr.Count > j)
                        {
                            ushort sharedID = proj.MyCAM.FileCAM.CAM_Camera_SubParts.OnfsetID_Arr[CurrentOnfsetID].SharedInID_Arr[j];
                            item = proj.MyCAM.FileCAM.CAM_Camera_SubParts.Roll_Arr[sharedID];
                        }
                        bw.Write(item);
                        },
                    () => {
                        bw.Write((float)0);
                        }
                    );

                    OffsetAreaTemp = bw.Position;
                    bw.Position = OffsetTable3[i].OffsetToRoll;
                    bw.Write(offsetToSet);
                }

                //Fov_Arr
                for (int i = 0; i < nCdat; i++)
                {
                    bw.Position = OffsetAreaTemp;

                    var CurrentOnfsetID = Fov_Arr[i];
                    const CamSubPartOnfsetID CurrentCamSubPartOnfsetID = CamSubPartOnfsetID.Fov;

                    uint offsetToSet = ProcessForSubPartObj(CurrentOnfsetID, CurrentCamSubPartOnfsetID,
                    (int j) => {
                        float item = 0f;
                        if (proj.MyCAM.FileCAM.CAM_Camera_SubParts.OnfsetID_Arr[CurrentOnfsetID].SharedInID_Arr.Count > j)
                        {
                            ushort sharedID = proj.MyCAM.FileCAM.CAM_Camera_SubParts.OnfsetID_Arr[CurrentOnfsetID].SharedInID_Arr[j];
                            item = proj.MyCAM.FileCAM.CAM_Camera_SubParts.Fov_Arr[sharedID];
                        }
                        bw.Write(item);
                        },
                    () => {
                        bw.Write((float)0);
                        }
                    );

                    OffsetAreaTemp = bw.Position;
                    bw.Position = OffsetTable3[i].OffsetToFov;
                    bw.Write(offsetToSet);
                }

                //Frames_Arr
                for (int i = 0; i < nCdat; i++)
                {
                    if (OffsetTable3[i].HasFrames)
                    {
                        bw.Position = OffsetAreaTemp;

                        var CurrentOnfsetID = Frames_Arr[i];
                        const CamSubPartOnfsetID CurrentCamSubPartOnfsetID = CamSubPartOnfsetID.Frame;

                        uint offsetToSet = ProcessForSubPartObj(CurrentOnfsetID, CurrentCamSubPartOnfsetID,
                        (int j) => {
                            short item = 0;
                            if (proj.MyCAM.FileCAM.CAM_Camera_SubParts.OnfsetID_Arr[CurrentOnfsetID].SharedInID_Arr.Count > j)
                            {
                                ushort sharedID = proj.MyCAM.FileCAM.CAM_Camera_SubParts.OnfsetID_Arr[CurrentOnfsetID].SharedInID_Arr[j];
                                item = proj.MyCAM.FileCAM.CAM_Camera_SubParts.Frame_Arr[sharedID];
                            }
                            bw.Write(item);
                            },
                        () => {
                            bw.Write((short)0);
                            }
                        );

                        OffsetAreaTemp = bw.Position;
                        bw.Position = OffsetTable3[i].OffsetToFrames;
                        bw.Write(offsetToSet);
                    }
                }

                bw.Position = OffsetAreaTemp;

                //alinhamento
                PutNeededPadding(stream);

            }
        }

        public static void SaveFileBLK(ProjectContainer proj, Stream stream, long startOffset)
        {
            if (proj?.MyBLK?.FileBLK != null
                && proj?.MyBLK?.FileBLK?.BLK_Table1?.Lines != null
                && proj?.MyBLK?.FileBLK?.BLK_Table2?.Lines != null
                && proj?.MyBLK?.FileBLK?.BLK_Table3?.Lines != null
                )
            {
                EndianBinaryWriter bw = new EndianBinaryWriter(stream, proj.MyBLK.FileBLK.GetEndianness);
                bw.Position = startOffset;
                bw.Write(proj.MyBLK.FileBLK.StartFile);
                bw.Write((ushort)proj.MyBLK.NodeBLK_Table1.Items.Count);
                bw.Write((ushort)proj.MyBLK.NodeBLK_Table2.Items.Count);
                bw.Write((ushort)proj.MyBLK.NodeBLK_Table3.Items.Count);

                int table2Length = proj.MyBLK.FileBLK.GetRe4Version == IsRe4VersionBLK.PS4NS ? 64 : 56;

                uint table1Offset = 0x18; // offset da primeira tabela é fixo
                uint table2Offset = (uint)(table1Offset + (proj.MyBLK.NodeBLK_Table1.Items.Count * 12));
                uint table3Offset = (uint)(table2Offset + (proj.MyBLK.NodeBLK_Table2.Items.Count * table2Length));
                uint endOffset = (uint)(table3Offset + (proj.MyBLK.NodeBLK_Table3.Items.Count * 20));

                bw.Write(table1Offset);
                bw.Write(table2Offset);
                bw.Write(table3Offset);

                {
                    var Items = proj.MyBLK.NodeBLK_Table1.Items.Cast<ObjectNode>();
                    ushort[] Order = (from obj in Items select obj.ObjLineRef).ToArray();

                    for (int i = 0; i < Order.Length; i++)
                    {
                        byte[] b = proj.MyBLK.FileBLK.BLK_Table1.Lines[Order[i]].Line.Z__ReturnLineClone();
                        bw.Write(b);
                    }
                }

                {
                    var Items = proj.MyBLK.NodeBLK_Table2.Items.Cast<ObjectNode>();
                    ushort[] Order = (from obj in Items select obj.ObjLineRef).ToArray();

                    for (int i = 0; i < Order.Length; i++)
                    {
                        byte[] b = proj.MyBLK.FileBLK.BLK_Table2.Lines[Order[i]].Line.Z__ReturnLineClone();
                        bw.Write(b);
                    }
                }

                {
                    var Items = proj.MyBLK.NodeBLK_Table3.Items.Cast<ObjectNode>();
                    ushort[] Order = (from obj in Items select obj.ObjLineRef).ToArray();

                    for (int i = 0; i < Order.Length; i++)
                    {
                        byte[] b = proj.MyBLK.FileBLK.BLK_Table3.Lines[Order[i]].Line.Z__ReturnLineClone();
                        bw.Write(b);
                    }
                }

                //alinhamento 32
                long paddingNeeded = (32 - (bw.BaseStream.Position % 32)) % 32;
                if (paddingNeeded > 0)
                {
                    Span<byte> fill = stackalloc byte[(int)paddingNeeded];
                    fill.Fill(0xCD);
                    bw.Write(fill);
                }
            }

        }

        #endregion

    }
}

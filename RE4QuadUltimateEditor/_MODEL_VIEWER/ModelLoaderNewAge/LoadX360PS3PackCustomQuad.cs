using JADERLINK_MODEL_VIEWER.src.Nodes;
using MyBitmap;
using SimpleEndianBinaryIO;
using StbImageSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using ViewerBase;

namespace RE4_X360PS3_MODEL_VIEWER.src
{
    public class LoadX360PS3PackCustomQuad
    {
        private ModelGroup modelGroup;
        private TexturePackNodeGroup tpng;
        private bool isPS3Pack;

        public LoadX360PS3PackCustomQuad(ModelGroup modelGroup, TexturePackNodeGroup tpng, bool isPS3Pack)
        {
            this.modelGroup = modelGroup;
            this.tpng = tpng;
            this.isPS3Pack = isPS3Pack;
        }

        public void LoadPack(string packPath, int[] texIds)
        {
            EndianBinaryReader pack = null;

            try
            {
                FileInfo fileInfo = new FileInfo(packPath);
                pack = new EndianBinaryReader(fileInfo.OpenRead(), Endianness.BigEndian);

                uint PackID = pack.ReadUInt32();
                uint Amount = pack.ReadUInt32();

                List<uint> offsets = new List<uint>();

                for (int i = 0; i < Amount; i++)
                {
                    uint offset = pack.ReadUInt32();
                    offsets.Add(offset);
                }

                for (int i = 0; i < offsets.Count; i++)
                {
                    if (offsets[i] != 0 && texIds.Contains(i))
                    {
                        string texkey = PackID.ToString("X8") + "/" + i.ToString("D4");

                        if (modelGroup.TextureRefDic.ContainsKey(texkey))
                        {
                            var node = tpng.Nodes.Find(texkey, false).FirstOrDefault();
                            ((NodeItem)node)?.Responsibility.ReleaseResponsibilities();
                            node?.Remove();
                        }

                        SimpleBitmap bitmap = null;

                        pack.BaseStream.Position = offsets[i];
                        uint fileLength = pack.ReadUInt32();
                        uint ff_ff_ff_ff = pack.ReadUInt32();
                        uint PackID_ = pack.ReadUInt32();
                        uint Type = pack.ReadUInt32();

                        string Extension = "NULL";
                        
                        byte[] imagebytes = new byte[fileLength];
                        pack.BaseStream.Read(imagebytes, 0, (int)fileLength);


                        uint imagemagic = 0xFF_FF_FF_FF;
                        try
                        {
                            imagemagic = BitConverter.ToUInt32(imagebytes, 0);
                        }
                        catch (Exception)
                        {
                        }

                        if (isPS3Pack == false)
                        {
                            if (imagemagic == 0x20534444)
                            {
                                Extension = "DDS";

                                try
                                {
                                    var cont = NsDDSReaderSharp.DDSReaderSharp.ToBitmap(imagebytes);
                                    bitmap = new SimpleBitmap(cont.Width, cont.Height, cont.Data);
                                }
                                catch (Exception)
                                {
                                }
                            }
                            else if (imagemagic == 0x00020000 || imagemagic == 0x000A0000)
                            {
                                Extension = "TGA";

                                try
                                {
                                    ImageResult image = ImageResult.FromMemory(imagebytes, ColorComponents.RedGreenBlueAlpha);
                                    byte[] data = image.Data;
                                    Span<(byte R, byte G, byte B, byte A)> pixels = MemoryMarshal.Cast<byte, (byte R, byte G, byte B, byte A)>(data.AsSpan());
                                    foreach (ref var pixel in pixels)
                                    {
                                        (pixel.R, pixel.B) = (pixel.B, pixel.R);
                                    }
                                    bitmap = new SimpleBitmap(image.Width, image.Height, image.Data);
                                }
                                catch (Exception)
                                {
                                }

                            }

                        }

                        if (bitmap != null)
                        {
                            ResponsibilityContainer texContainer = new ResponsibilityContainer();
                            TEX_Representation tex_representation = new TEX_Representation(texkey, new List<string>() { texkey });
                            TextureGroupResponsibility textureGroupResponsibility = new TextureGroupResponsibility(modelGroup, tex_representation);
                            texContainer.Add(textureGroupResponsibility);

                            NodeTexture nodeTexture = new NodeTexture();
                            nodeTexture.Name = texkey;
                            nodeTexture.Text = texkey + "." + Extension;
                            nodeTexture.Responsibility = texContainer;
                            tpng.Nodes.Add(nodeTexture);

                            // GL da textura
                            modelGroup.AddTextureRef(new Dictionary<string, SimpleBitmap> { { texkey, bitmap } });
                        }

                    }
                }

            }
            catch (Exception)
            {
            }
            finally
            {
                pack?.Close();
            }

        }
    }
}

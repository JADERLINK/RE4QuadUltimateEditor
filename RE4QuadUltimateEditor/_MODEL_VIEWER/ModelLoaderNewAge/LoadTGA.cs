using JADERLINK_MODEL_VIEWER.src.Nodes;
using MyBitmap;
using StbImageSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using ViewerBase;


namespace RE4_2007_MODEL_VIEWER.src
{
    public class LoadTGA
    {
        private ModelGroup modelGroup;
        private TexturePackNodeGroup tpng;

        public LoadTGA(ModelGroup modelGroup, TexturePackNodeGroup tpng)
        {
            this.modelGroup = modelGroup;
            this.tpng = tpng;
        }

        public void LoadTga(string[] TGAPath)
        {
            foreach (var TexPath in TGAPath)
            {
                string texId = new FileInfo(TexPath).Name.ToLowerInvariant();

                if (modelGroup.TextureRefDic.ContainsKey(texId))
                {
                    var node = tpng.Nodes.Find(texId, false).FirstOrDefault();
                    ((NodeItem)node)?.Responsibility.ReleaseResponsibilities();
                    node?.Remove();
                }

                SimpleBitmap bitmap = null;
                if (File.Exists(TexPath))
                {
                    try
                    {
                        using (var stream = File.OpenRead(TexPath))
                        {
                            ImageResult image = ImageResult.FromStream(stream, ColorComponents.RedGreenBlueAlpha);
                            byte[] data = image.Data;
                            Span<(byte R, byte G, byte B, byte A)> pixels = MemoryMarshal.Cast<byte, (byte R, byte G, byte B, byte A)>(data.AsSpan());
                            foreach (ref var pixel in pixels)
                            {
                                (pixel.R, pixel.B) = (pixel.B, pixel.R);
                            }
                            bitmap = new SimpleBitmap(image.Width, image.Height, image.Data);
                        }
                    }
                    catch (Exception)
                    {
                    }
                }

                if (bitmap != null)
                {
                    // texturas
                    ResponsibilityContainer texContainer = new ResponsibilityContainer();
                    TEX_Representation tex_representation = new TEX_Representation(texId, new List<string>() { texId });
                    TextureGroupResponsibility textureGroupResponsibility = new TextureGroupResponsibility(modelGroup, tex_representation);
                    texContainer.Add(textureGroupResponsibility);

                    NodeTexture nodeTexture = new NodeTexture();
                    nodeTexture.Name = texId;
                    nodeTexture.Text = texId;
                    nodeTexture.Responsibility = texContainer;
                    tpng.Nodes.Add(nodeTexture);

                    // GL das texturas
                    modelGroup.AddTextureRef(new Dictionary<string, SimpleBitmap> { { texId, bitmap } });

                }
            }

        }


    }
}

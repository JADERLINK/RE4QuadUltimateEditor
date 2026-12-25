using ImGuiNET;
using NsTheRender;
using OpenTK.Graphics.OpenGL4;
using SimpleEndianTypes;
using System;

namespace GuiControl.Controls
{

    public class Viewport3D
    {
        //main fbo
        private int mainFbo;
        private int mainTexture;
        private int mainRbo;

        //selection fbo
        private int selectionFbo;
        private int selectionTexture;
        private int selectionRbo;

        //valid size
        private int Width;
        private int Height;

        private OtkMatrix4 projMatrix;
        public OtkMatrix4 ProjectionMatrix => projMatrix;

        private float fov = 60; // field of view (in degrees)

        public float FOV { get => fov; set { fov = value; } }

        private static bool sceneChanged = true;


        public Viewport3D()
        {
            Width = 0;
            Height = 0;
        }

        public void RecalculateProjectionMatrixOnChagedFov() 
        {
            if (Width != 0 && Height != 0)
            {
                RecalculateProjectionMatrix(Width, Height);
            }
        }

        private void RecalculateProjectionMatrix(float _width, float _height)
        {
            float aspect = (_height > 0) ? (float)_width / (float)_height : 1.0f; //aspectratio

            float clampedFov = Math.Clamp(fov, 1.0f, 179.0f);
            float fovRadians = OtkMath.DegreesToRadians(clampedFov);

            projMatrix = OtkMatrix4.CreatePerspectiveFieldOfView(fovRadians, aspect, 0.01f, 1_000_000f);
        }

        public void Render(ref OtkMatrix4 view, OtkVector3 camPos, float objY, bool isSelectMode)
        {
            if (!sceneChanged || mainFbo == 0) { return; }

            GL.BindFramebuffer(FramebufferTarget.Framebuffer, mainFbo);
            GL.Viewport(0, 0, Width, Height);

            TheRender.AllRender(ref view, ref projMatrix, camPos, objY, isSelectMode);

            GL.BindFramebuffer(FramebufferTarget.Framebuffer, 0);

            sceneChanged = false;
        }

        public void DrawToImGui(SysVector2 contentRegion)
        {
            if (mainTexture == 0) { return; }

            //draw image
            ImGui.Image((IntPtr)mainTexture, contentRegion, new SysVector2(0, 1), new SysVector2(1, 0));
        }


        public void Resize(int _width, int _height)
        {
            int newWidth = Math.Max(1, _width);
            int newHeight = Math.Max(1, _height);

            if (Width != newWidth || Height != newHeight)
            {
                Width = newWidth;
                Height = newHeight;

                RecalculateProjectionMatrix(Width, Height);

                //main fbo
                CreateFBO(ref mainFbo, ref mainTexture, ref mainRbo, false, Width, Height);
                //selection fbo
                CreateFBO(ref selectionFbo, ref selectionTexture, ref selectionRbo, true, Width, Height);

                sceneChanged = true;
            }
        }


        private void CreateFBO(ref int _framebuffer, ref int _texture, ref int _renderbuffer, bool _isPixelPerfect, int _width, int _height)
        {
            if (_framebuffer != 0) { GL.DeleteFramebuffer(_framebuffer); }
            if (_texture != 0) { GL.DeleteTexture(_texture); }
            if (_renderbuffer != 0) { GL.DeleteRenderbuffer(_renderbuffer); }

            _framebuffer = GL.GenFramebuffer();
            GL.BindFramebuffer(FramebufferTarget.Framebuffer, _framebuffer);

            _texture = GL.GenTexture();
            GL.BindTexture(TextureTarget.Texture2D, _texture);
            GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba, _width, _height, 0, PixelFormat.Rgba, PixelType.UnsignedByte, IntPtr.Zero);

            int _filter = _isPixelPerfect ? (int)TextureMinFilter.Nearest : (int)TextureMinFilter.Linear;
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, _filter);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, _filter);

            GL.FramebufferTexture2D(FramebufferTarget.Framebuffer, FramebufferAttachment.ColorAttachment0, TextureTarget.Texture2D, _texture, 0);

            _renderbuffer = GL.GenRenderbuffer();
            GL.BindRenderbuffer(RenderbufferTarget.Renderbuffer, _renderbuffer);
            GL.RenderbufferStorage(RenderbufferTarget.Renderbuffer, RenderbufferStorage.Depth24Stencil8, _width, _height);
            GL.FramebufferRenderbuffer(FramebufferTarget.Framebuffer, FramebufferAttachment.DepthStencilAttachment, RenderbufferTarget.Renderbuffer, _renderbuffer);

            GL.BindFramebuffer(FramebufferTarget.Framebuffer, 0);
        }

        public RgbaPixel Pick(int mouseX, int mouseY, ref OtkMatrix4 view, OtkVector3 camPos, float objY)
        {

            if (selectionFbo == 0) { return default; }

            //bind selection fbo
            GL.BindFramebuffer(FramebufferTarget.Framebuffer, selectionFbo);
            GL.Viewport(0, 0, Width, Height);

            //render only IDs
            TheRender.AllRender(ref view, ref projMatrix, camPos, objY, true);

            RgbaPixel pixel = default;
            int readY = Height - mouseY;

            //check to avoid out of bounds click (invalid position to viewpor)
            if (mouseX >= 0 && mouseX < Width && readY >= 0 && readY < Height)
            {
                GL.ReadPixels(mouseX, readY, 1, 1, PixelFormat.Rgba, PixelType.UnsignedByte, ref pixel);
            }
            //unbind
            GL.BindFramebuffer(FramebufferTarget.Framebuffer, 0);

            return pixel;
        }

        public void Unload()
        {
            GL.DeleteFramebuffer(mainFbo);
            GL.DeleteTexture(mainTexture);
            GL.DeleteRenderbuffer(mainRbo);

            GL.DeleteFramebuffer(selectionFbo);
            GL.DeleteTexture(selectionTexture);
            GL.DeleteRenderbuffer(selectionRbo);
        }

        public static void UpdateSceneGL()
        {
            sceneChanged = true;
        }
    }

}
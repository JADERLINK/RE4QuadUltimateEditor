using Archives.Others;
using ImGuiNET;

namespace PropertyGrid.Drawers.Widget
{
    public class Utf8TextWidget(string label)
    {
        private readonly Utf8StringReadOnly _label = label;

        public unsafe bool Draw(ref Utf8ToWrite value)
        {
            int len = value.GetLen();

            fixed (byte* lab = _label.AsSpan())
            {
                if (ImGuiNative.igInputText(lab, value.GetPtr(), (uint)value.FullLength(), ImGuiInputTextFlags.CallbackAlways, Callback, &len) != 0)
                {
                    value.SetLen(len);
                }
                
            }

            return false;
        }

        private unsafe static int Callback(ImGuiInputTextCallbackData* data)
        {
            if (data->UserData != null)
            {
                *(int*)data->UserData = data->BufTextLen;
            }

            return 0;
        }

    }
}

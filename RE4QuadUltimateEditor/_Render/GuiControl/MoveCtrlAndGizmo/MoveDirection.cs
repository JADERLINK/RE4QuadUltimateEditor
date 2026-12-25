using System;

namespace GuiControl.MoveCtrlAndGizmo;

[Flags]
public enum MoveDirection : byte
{
    Null = 0,
    X = 1,
    Y = 2,
    Z = 4
}
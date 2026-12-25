using Archives.ZMethods;
using ImGuizmoNET;
using Re4QuadSRC.Enums;

namespace GuiControl.MoveCtrlAndGizmo
{
    public readonly struct ManipulationTarget(string label, MoveType moveType, MoveObjFlags moveObjFlag, SelectedSubObjType defaultSelectObjs, GizmoTarget[] gizmoTargets, bool useDefaultSelectObjs = false)
    {
        public string Label { get; } = label;

        public MoveType MoveType { get; } = moveType;

        public MoveObjFlags MoveObjFlag { get; } = moveObjFlag; //usado no MoveControlPanel

        public SelectedSubObjType DefaultSelectObjs { get; } = defaultSelectObjs; // usado no single mode seleciona o objeto na troca

        public bool UseDefaultSelectObjs { get; } = useDefaultSelectObjs;

        public GizmoTarget[] GizmoTargets { get; } = gizmoTargets; // usado no Gizmo
        // sendo para GizmoTargets;
        // count 0: Desabilitado
        // count 1: não tem botões, essa é a função principal
        // count 2+: tem os botões;
    }

    public readonly struct GizmoTarget(string buttonLabel, WhatToMove[] whatToMoveTargets, OPERATION operations, bool hasDualGismoMODE = true, MODE firstMODE = MODE.WORLD) 
    {
        public string ButtonLabel { get; } = buttonLabel;
        public OPERATION Operations { get; } = operations;
        public bool HasDualGismoMODE { get; } = hasDualGismoMODE;
        public MODE FirstMODE { get; } = firstMODE;
        public WhatToMove[] WhatToMoveTargets { get; } = whatToMoveTargets;
    }
}

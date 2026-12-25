namespace JADERLINK_MODEL_VIEWER.src.Nodes
{
    public class ScenarioNodeGroup : TreeNodeGroup
    {
        public ScenarioNodeGroup() : base() { }
        public ScenarioNodeGroup(string text) : base(text) { }

        public override GroupType GetGroup()
        {
            return GroupType.Scenario;
        }
    }
}

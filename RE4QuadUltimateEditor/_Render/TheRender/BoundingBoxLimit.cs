namespace NsTheRender
{
    public struct BoundingBoxLimit(OtkVector3 min, OtkVector3 max)
    {
        public OtkVector3 LowerBoundary { get; private set; } = min;
        public OtkVector3 UpperBoundary { get; private set; } = max;
    }
}

using AProperty.ZDatasets;
using PropertyGrid.Drawers.Explicit;
using System;

namespace PropertyGrid.Drawers.Container
{
    public class PropertiesSet(Func<DataComponent> component, IsDataset data)
    {
        public Func<DataComponent> Component { get; private set; } = component;

        public IsDataset Data { get; private set; } = data;
    }

    public interface IsDataset
    {
        public void DefineData(IsDataContent value);
        public void ClearData();
    }
}

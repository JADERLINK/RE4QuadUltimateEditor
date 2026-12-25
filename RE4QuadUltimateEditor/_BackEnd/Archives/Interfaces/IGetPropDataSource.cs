using AProperty.ZDatasets;
using Re4QuadSRC.Enums;

namespace Archives.Interfaces
{
    public interface IGetPropDataSource
    {
        IsDataContent GetPropDataSource(ushort nodeObjLineRef);

        GroupType Group { get; }
    }
}

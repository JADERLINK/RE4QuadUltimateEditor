using Archives.ZMethods.CustomDelegates;

namespace Archives.ZMethodsForGL
{
    public class SpecialMethodsForGL : BaseTriggerZoneMethodsForGL
    {
        public ReturnSpecialType GetSpecialType;
        
        public ReturnVector3 GetItemPosition;

        public ReturnMatrix4 GetItemRotation;

        public ReturnUshort GetItemModelID;

        public ReturnFloat GetItemTrigggerRadius;

        public ReturnEndianness GetEndianness;

        public ReturnUshort GetEnemyID_SnakeSpawn;

        public ReturnUshort GetItemDrop_SnakeSpawn;

        public ReturnVector3 GetAuraPos;
        public ReturnByte GetAuraType;

        public ReturnBool IsType03WithUseTZ;
    }
}

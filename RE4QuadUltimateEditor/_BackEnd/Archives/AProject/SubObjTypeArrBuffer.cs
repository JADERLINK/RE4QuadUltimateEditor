using Re4QuadSRC.Enums;
using System.Runtime.InteropServices;

namespace Archives.AProject
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct SubObjTypeArrBuffer
    {
        [FieldOffset(0)]
        private fixed byte FullArray[16];

        public SubObjTypeArrBuffer(SubObjType init)
        {
            Reset(init);
        }

        public SubObjTypeArrBuffer() 
        {
            Reset(SubObjType.___NULL);
        }

        public SubObjType GetLast()
        {
            SubObjType last = SubObjType.___NULL;
            for (int i = 0; i < 16; i++)
            {
                if (FullArray[i] != 0xFF)
                {
                    last = (SubObjType)FullArray[i];
                }
                else 
                {
                    break;
                }
            }
            return last;
        }

        public void Add(SubObjType sub) 
        {
            for (int i = 0; i < 16; i++)
            {
                if (FullArray[i] == 0xFF)
                {
                    FullArray[i] = (byte)sub;
                    break;
                }
            }
        }

        public SubObjType this[int index] { get => (SubObjType)FullArray[index]; }
           
        public void Remove(SubObjType sub) 
        {
            int indexToRemove = -1;
            for (int i = 0; i < 16; i++)
            {
                if (FullArray[i] == (byte)sub)
                {
                    indexToRemove = i;
                    break;
                }
            }

            if (indexToRemove > -1)
            {
                for (int i = indexToRemove; i < 15; i++)
                {
                    FullArray[i] = FullArray[i + 1];
                }
                FullArray[15] = 0xFF;
            }
        }

        public void Reset(SubObjType init) 
        {
            for (int i = 0; i < 16; i++)
            {
                FullArray[i] = 0xFF;
            }
            FullArray[0] = (byte)init;
        }

        public int Count()
        {
            int count = 0;
            for (int i = 0; i < 16; i++)
            {
                if (FullArray[i] == 0xFF)
                {
                    break;
                }
                count++;
            }
            return count;
        }

        public bool Has(SubObjType sub) 
        {
            bool has = false;
            for (int i = 0; i < 16; i++)
            {
                if (FullArray[i] == (byte)sub)
                {
                    break;
                }
            }
            return has;
        }
    }
}

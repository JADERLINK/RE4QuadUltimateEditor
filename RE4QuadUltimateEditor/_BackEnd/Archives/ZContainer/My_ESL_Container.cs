using Archives.ZFiles;
using Archives.ZNodes;

namespace Archives.ZContainer
{
    public class My_ESL_Container
    {
        public static My_ESL_Container GetInstance()
        {
            instance ??= new My_ESL_Container();
            return instance;
        }

        private static My_ESL_Container instance = null;

        private My_ESL_Container()
        {
            NodeESL = new My_ESL_NodeGroup(this);
        }

        public My_ESL_NodeGroup NodeESL { get; private init; }
        public ZFile_ESL_Archive FileESL { get; set; }
    }
}

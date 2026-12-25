using Archives.ZFiles;
using Archives.ZNodes;

namespace Archives.ZContainer
{
    public class QuadCustom_Container
    {
        public static QuadCustom_Container GetInstance()
        {
            instance ??= new QuadCustom_Container();
            return instance;
        }

        private static QuadCustom_Container instance = null;

        private QuadCustom_Container()
        {
            NodeQuadCustom = new QuadCustom_NodeGroup(this);
        }

        public File_QuadCustom FileQuadCustom { get; set; }
        public QuadCustom_NodeGroup NodeQuadCustom { get; private init; }

    }
}

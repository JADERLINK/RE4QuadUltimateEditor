using NsTheRender;
using Re4QuadJSON;
using System.Collections.Generic;

namespace Re4QuadSRC
{
    /// <summary>
    /// Contem todo o conteudo da modelagem(3d) e as definições dos objetos;
    /// </summary>
    public static class DataBase
    { 
        // os grupos de objetos presentes no programa
        public static ModelGroupConteiner EnemiesModels; // modelos dos inimigos
        public static ModelGroupConteiner ItemsModels; // modelos dos itens
        public static ModelGroupConteiner EtcModels; // modelos da pasta "etcmodel"
        public static ModelGroupConteiner InternalModels; // modelos proprios para o programa
        public static ModelGroupConteiner QuadCustomModels; // QuadCustom File


        // Dicionarios com os ids dos objetos no jogo
        public static ObjectInfoList EnemiesIDs;
        public static ObjectInfoList ItemsIDs;
        public static ObjectInfoList EtcModelIDs;
        // dicionario com os modelos 3d e nomes para QuadCustomIDs
        public static QuadCustomInfoList QuadCustomIDs;

        // dicionarios para os nomes.
        public static NamingInfoList Naming_EnemiesIDs;
        public static NamingInfoList Naming_ItemsIDs;
        public static NamingInfoList Naming_EtcModelIDs;


        //dicionario com a lista de diretorio para os models usar
        //PathKey, diretorio
        public static Dictionary<string, string> DirectoryDic;

    }
}

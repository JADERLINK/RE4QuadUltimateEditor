namespace Re4QuadSRC
{
    /// <summary>
    /// todas as constantes do programa
    /// </summary>
    public static class Consts
    {
        #region Program Directories
        // lista de de diretorios do programa
        // diretorio principal
        public const string dataDirectory = @"data";
        // diretorio do arquivo de configurações
        public const string ConfigsFileName = @"Configs.json";

        // diretorios com as listagem
        public const string RoomsDirectory = @"data/Rooms";
        public const string ItemsDirectory = @"data/ModelsLists/Items";
        public const string EtcModelsDirectory = @"data/ModelsLists/EtcModels";
        public const string EnemiesDirectory = @"data/ModelsLists/Enemies";
        public const string InternalModelsDirectory = @"data/Internal";
        public const string QuadCustomDirectory = @"data/QuadCustom";
        
        // nome padrão dos arquivos de listagem
        public const string DefaultItemsListFileName = @"ItemsList.json";
        public const string DefaultEtcModelsListFileName = @"EtcModelsList.json";
        public const string DefaultEnemiesListFileName = @"EnemiesList.json";
        public const string DefaultQuadCustomModelsListFileName = @"QuadCustomList.json";
  
        // diretorio das listas com os nomes
        public const string PromptMessageList_FilePath = @"data/NamesLists/PromptMessageList.json";
        public const string NamingEnemiesList_FilePath = @"data/NamesLists/NamingEnemiesList.json";
        public const string NamingEtcModelsList_FilePath = @"data/NamesLists/NamingEtcModelsList.json";
        public const string NamingItemsList_FilePath = @"data/NamesLists/NamingItemsList.json";

        // diretorio da pasta de linguagens/fonts
        public const string LangDirectory = @"lang";
        public const string FontDirectory = @"font";

        #endregion

        //nome do grupo dentro do arquivo json
        public const string NameItemsList = @"ItemsList";
        public const string NameEtcModelsList = @"EtcModelsList";
        public const string NameEnemiesList = @"EnemiesList";
        public const string NamingItemsList = @"NamingItemsList";
        public const string NamingEtcModelsList = @"NamingEtcModelsList";
        public const string NamingEnemiesList = @"NamingEnemiesList";
        public const string NameNull = @"null";

        // nome para os grupos
        public const string ItemsModelGroupName = "ItemsModelGroupName";
        public const string EtcModelGroupName = "EtcModelGroupName";
        public const string EnemiesModelGroupName = "EnemiesModelGroupName";
        public const string InternalModelGroupName = "InternalModelGroupName";
        public const string QuadCustomModelGroupName = "QuadCustomModelGroupName";

        // nomes dos modelos internos usados nos objetos extras
        public const string ModelKeyWarpPoint = "warparrow.json";
        public const string ModelKeyLadderPoint = "ladderx.json";
        public const string ModelKeyLadderObj = "ladder.json";
        public const string ModelKeyLadderError = "laddererror.json";
        public const string ModelKeyAshleyPoint = "ashleypoint.json";
        public const string ModelKeyGrappleGunPoint = "grapplegunarrow.json";
        public const string ModelKeyLocalTeleportationPoint = "localteleportationarrow.json";
        public const string ModelKeyQuadCustomPoint = "quadcustomarrow.json";
        public const string ModelKey_ESE_Point = "ese_point.json";
        public const string ModelKey_EMI_Point = "emi_point.json";
        public const string ModelKey_LIT_Point = "lit_point.json";
        public const string ModelKey_EFF_EntryPoint = "effentrypoint.json";
        public const string ModelKey_EFF_GroupPoint = "effgrouppoint.json";
        public const string ModelKey_EFF_Table9 = "efftable9.json";
        public const string ModelKey_NO_MODEL = "no_model.json";
    }
}

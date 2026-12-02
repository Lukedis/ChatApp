
namespace Chat_App
{
    /// <summary>
    ///  搜索框设计时的模型
    /// </summary>
    public class SerchTextBoxDesignModel : SerchTexyBoxViewModel
    {
        #region Public Properties

        // 静态单例
        public static SerchTextBoxDesignModel Instance { get; set; } = new SerchTextBoxDesignModel();

        #endregion

        #region Contructor

        public SerchTextBoxDesignModel()
        {
            CurrentDefaultTextt = "搜索感兴趣的!";
            SerchInPutText = "";
            SerchButtonContent = "Serch";
        } 

        #endregion
    }
}

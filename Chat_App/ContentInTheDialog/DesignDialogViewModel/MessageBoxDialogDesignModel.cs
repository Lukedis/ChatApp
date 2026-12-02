

namespace Chat_App
{
    /// <summary>
    /// MessageBoxDialogViewModel设计时的数据
    /// </summary>
    public class MessageBoxDialogDesignModel : MessageBoxDialogViewModel
    {
        #region Public Properties

        // 设计时对话框的模型
        public static MessageBoxDialogDesignModel Instance => new MessageBoxDialogDesignModel();

        #endregion

        #region Contructor

        public MessageBoxDialogDesignModel()
        {
            Message = "Hello Word YOUT NOT ME";
            OkText = "OK";
        }

        #endregion
    }
}

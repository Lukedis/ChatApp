

namespace Chat_App
{
    /// <summary>
    /// 聊天列表视图模型
    /// </summary>
    public class ChatlistViewModel : BaseViewModel
    {
        /// <summary>
        /// 聊天项的列表
        /// </summary>
        public List<ChatlistitemViewModel>? Items { get; set; }
    }
}

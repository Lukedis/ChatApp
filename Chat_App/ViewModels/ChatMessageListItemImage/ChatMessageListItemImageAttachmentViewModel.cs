
namespace Chat_App
{
    public class ChatMessageListItemImageAttachmentViewModel : BaseViewModel
    {

        #region Private Memebers

        private string? _ThumbnailUrl;

        #endregion

        #region Public Properties

        /// <summary>
        /// 图片标题
        /// </summary>
        public string? Title { get; set; }

        /// <summary>
        /// 文件名
        /// </summary>
        public string? FileName { get; set; }

        /// <summary>
        /// 文件的大小
        /// </summary>
        public long FileSize { get; set; }

        /// <summary>
        /// 图片的地址
        /// </summary>
        public string ThumbnailUrl
        {
            get => _ThumbnailUrl;
            set
            {
                if (value == _ThumbnailUrl)
                    return;

                _ThumbnailUrl = value;

                Task.Delay(2000).ContinueWith(continueWithFunction => LocalFilePath = "/Images/Background/Jack.jpg");
            }
        }

        /// <summary>
        /// 本地文件路径
        /// </summary>
        public string? LocalFilePath { get; set; }

        /// <summary>
        /// 图片是否加载
        /// </summary>
        public bool ImageLoaded => LocalFilePath != null; 

        #endregion
    }
}

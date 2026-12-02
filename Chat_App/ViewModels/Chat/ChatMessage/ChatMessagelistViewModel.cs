


using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Chat_App
{
    /// <summary>
    /// 聊天消息列表视图模型
    /// </summary>
    public class ChatMessagelistViewModel : BaseViewModel
    {

        /// <summary>
        /// 上次搜索的文本
        /// </summary>
        protected string _LastSerchText;

        /// <summary>
        /// 想要搜索的文本
        /// </summary>
        protected string _WantSerchText;

        /// <summary>
        /// 搜索后聊天消息项的列表
        /// </summary>
        protected ObservableCollection<ChatMessagelistitemViewModel>? _SerchedItems;

        /// <summary>
        /// 搜索框是否打开
        /// </summary>
        protected bool _SerchIsOpen;

        #region Public Properties

        /// <summary>
        /// 聊天消息项的列表
        /// </summary>
        public ObservableCollection<ChatMessagelistitemViewModel>? Items
        {
            get => _SerchedItems;

            set
            {
                if (value == _SerchedItems)
                    return;

                _SerchedItems = value;

                FilterItems = new ObservableCollection<ChatMessagelistitemViewModel>(_SerchedItems);
            }
        }


        /// <summary>
        /// 搜索后包含条件的列表
        /// </summary>
        public ObservableCollection<ChatMessagelistitemViewModel>? FilterItems { get; set; }

        /// <summary>
        /// 附件菜单是否可见
        /// </summary>
        public bool AttachmentMenuVisible { get; set; }

        /// <summary>
        /// 聊天列表的标题
        /// </summary>
        public string DisplayTitle { get; set; }

        /// <summary>
        /// true 为弹出菜单可见
        /// </summary>
        public bool AnyPopupMenuVisible => AttachmentMenuVisible;

        /// <summary>
        /// true bras为弹出菜单可见
        /// </summary>
        public bool AnyPopupBarsMenuVisible => AttachBarsMenuVisible;

        /// <summary>
        /// Bars的菜单是否可见
        /// </summary>
        public bool AttachBarsMenuVisible { get; set; }

        /// <summary>
        /// 附件菜单的视图模型
        /// </summary>
        public ChatAttachmentPopupMenuViewModel AttachmentMenu {  get; set; }

        /// <summary>
        /// barsS附件菜单的视图模型
        /// </summary>
        public ChatAttachmentPopupBarsViewModel AttachBarsMenu { get; set; }

        /// <summary>
        /// 待处理的文本
        /// </summary>
        public string PendingMessageText { get; set; }

        /// <summary>
        /// 发送消息的头像
        /// </summary>
        public ImageSource SendPicure { get; set; } = new BitmapImage(new Uri("pack://application:,,,/Chat_App;component/Images/Background/LoginIcon.jpg"));

        /// <summary>
        /// 搜索的文本
        /// </summary>
        public string SerchText
        {
            get => _WantSerchText;
            set
            {
                if (_WantSerchText == value)
                    return;

                _WantSerchText = value;

                if (string.IsNullOrEmpty(_WantSerchText))
                    SerachText();
            }
        }

        /// <summary>
        /// 搜索框是否打开
        /// </summary>
        public bool SerachIsOpen
        {
            get => _SerchIsOpen;
            set
            {
                if (_SerchIsOpen == value)
                    return;

                _SerchIsOpen = value;

                if (!_SerchIsOpen)
                    SerchText = string.Empty;
            }
        }


        #endregion

        #region Public Commands

        /// <summary>
        /// 附件菜单命令
        /// </summary>
        public ICommand AttachmenuButtonCommand { get; set; }

        /// <summary>
        /// bars的附件菜单命令
        /// </summary>
        public ICommand AttachhBarsButtonCommand { get; set; }

        /// <summary>
        /// 点击其他地方弹出菜单的反应
        /// </summary>
        public ICommand PopupClickawayCommand { get; set; }

        /// <summary>
        /// 点击其他地方弹出Bars菜单的反应
        /// </summary>
        public ICommand PopupClickawayBarsCommand { get; set; }

        /// <summary>
        /// 发送命令
        /// </summary>
        public ICommand SendCommand { get; set; }
        
        /// <summary>
        /// 多命令
        /// </summary>
        public ICommand MultiCommand { get; set; }

        /// <summary>
        /// 搜索命令
        /// </summary>
        public ICommand SerachCommand { get; set; }

        /// <summary>
        /// 打开搜索框命令
        /// </summary>
        public ICommand OpenSerachCommand { get; set; }

        /// <summary>
        /// 关闭搜索框命令
        /// </summary>
        public ICommand CloseSerachCommand { get; set; }

        /// <summary>
        /// 清理搜索文本命令
        /// </summary>
        public ICommand ClearSerachTextCommand { get; set; }

        #endregion

        #region Constoructor

        public ChatMessagelistViewModel()
        {
            // 创建命令
            AttachmenuButtonCommand = new RelayCommand(AttachmenuButton);

            AttachhBarsButtonCommand = new RelayCommand(AttachBarsButton);

            PopupClickawayCommand = new RelayCommand(PopupClickAway);

            PopupClickawayBarsCommand = new RelayCommand(PopupBarsClickAway);

            SerachCommand = new RelayCommand(SerachText);
            OpenSerachCommand = new RelayCommand(OpenSerach);
            CloseSerachCommand = new RelayCommand(CloseSerach);
            ClearSerachTextCommand = new RelayCommand(ClearSerachText);

            var multiCmd = new CompositeCommand();
            multiCmd.AddCommand(PopupClickawayCommand);
            multiCmd.AddCommand(PopupClickawayBarsCommand);

            MultiCommand = multiCmd;

            SendCommand = new RelayCommand(Send);

            AttachmentMenu = new ChatAttachmentPopupMenuViewModel();

            AttachBarsMenu = new ChatAttachmentPopupBarsViewModel();
        }

        #endregion

        #region Command Methods

        /// <summary>
        /// 附件菜单弹出按钮
        /// </summary>
        public void AttachmenuButton()
        { 
            AttachmentMenuVisible ^= true;
        }

        public void AttachBarsButton()
        {
            AttachBarsMenuVisible ^= true;
        }

        public void PopupClickAway()
        {
            AttachmentMenuVisible = false;
        }

        public void PopupBarsClickAway()
        {
            AttachBarsMenuVisible = false;
        }

        public void Send()
        {
            // 如果文本是空的
            if (string.IsNullOrEmpty(PendingMessageText))
                return;

            // 如果消息列表是空的
            if (Items == null)
                Items = new ObservableCollection<ChatMessagelistitemViewModel>();

            // 如果搜索后的聊天列表是空的
            if (FilterItems == null)
                FilterItems = new ObservableCollection<ChatMessagelistitemViewModel>();

            // 想发送的消息
            var WantSendmessage = (new ChatMessagelistitemViewModel
            {
                Message = PendingMessageText,
                IsSendByMe = true,
                MessageSentTime = DateTime.UtcNow,
                MyProfilePicture = SendPicure,
                NewItem = true,
            });

            // 添加到列表和搜索后的列表中
            Items.Add(WantSendmessage);
            FilterItems.Add(WantSendmessage);

            // 清理文本
            PendingMessageText = string.Empty;
        }

        /// <summary>
        /// 搜索文本方法
        /// </summary>
        public void SerachText()
        {
            if ((string.IsNullOrEmpty(_LastSerchText) && string.IsNullOrEmpty(SerchText)) ||
                string.Equals(_LastSerchText, SerchText))
                return;

            if (string.IsNullOrEmpty(SerchText) || Items == null || Items.Count <= 0)
            {
                FilterItems = new ObservableCollection<ChatMessagelistitemViewModel>(Items);

                _LastSerchText = SerchText;

                return;
            }

            FilterItems = new ObservableCollection<ChatMessagelistitemViewModel>(Items.Where
                (items => items.Message.ToLower().Contains(SerchText)));

            _LastSerchText = SerchText;
        }

        /// <summary>
        /// 打开搜索框
        /// </summary>
        public void OpenSerach()
        {
            SerachIsOpen = true;
        }

        /// <summary>
        /// 关闭搜索框
        /// </summary>
        public void CloseSerach()
        {
            SerachIsOpen = false;
        }

        /// <summary>
        /// 清理搜索文本
        /// </summary>
        public void ClearSerachText()
        {
            if (!string.IsNullOrEmpty(SerchText))
                SerchText = string.Empty;
            else
                SerachIsOpen = false;
        }

        #endregion
    }
}

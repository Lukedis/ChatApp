using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Chat_App
{
    /// <summary>
    /// 聊天列表项
    /// </summary>
    public class ChatlistitemViewModel : BaseViewModel
    {
        #region Public Properties

        /// <summary>
        /// 好友名
        /// </summary>
        public string? FriendName { get; set; }
        /// <summary>
        /// 头像来源
        /// </summary>
        public ImageSource? Source { get; set; }
        /// <summary>
        /// 好友发送内容
        /// </summary>
        public string? Message { get; set; }

        /// <summary>
        /// 是否显示边框线
        /// true:显示
        /// false:不显示
        /// </summary>
        public bool NewContentAvailable { get; set; }

        /// <summary>
        /// 是否选中
        /// </summary>
        public bool IsSelected { get; set; }

        /// <summary>
        /// 未读的消息数目
        /// </summary>
        public int UnreadMessages { get; set; }

        /// <summary>
        /// 是否显示未读消息
        /// </summary>
        public bool IsDisplayUnread { get; set; }

        /// <summary>
        /// 本人的头像
        /// </summary>
        public ImageSource Myprofilepicture { get; set; } = new BitmapImage(new Uri("pack://application:,,,/Chat_App;component/Images/Background/LoginIcon.jpg"));

        #endregion

        #region Public Commands

        public ICommand OpenMessageCommand { get; set; }

        #endregion

        #region Contructor

        public ChatlistitemViewModel()
        {
            OpenMessageCommand = new RelayCommand(OpenMessage);
        }

        #endregion

        #region Command Methods

        public void OpenMessage()
        {
            ServiceProvider.Application.GoToPage(ApplicationPage.Chat, new ChatMessagelistViewModel
            {
                Items = new ObservableCollection<ChatMessagelistitemViewModel>
                {
                    new ChatMessagelistitemViewModel
                    {
                        Message = Message,
                        NewContentAvailable = true,
                        IsSelected = true,
                        IsSendByMe = false,
                        MessageSentTime = DateTimeOffset.UtcNow,
                        Friendsprofile = Source,
                    },

                    new ChatMessagelistitemViewModel
                    {
                        Message = Message,
                        NewContentAvailable = true,
                        IsSelected = true,
                        IsSendByMe = false,
                        MessageSentTime = DateTimeOffset.UtcNow,
                        Friendsprofile = Source,
                    },

                    new ChatMessagelistitemViewModel
                    {
                        Message = Message,
                        NewContentAvailable = true,
                        IsSelected = true,
                        IsSendByMe = true,
                        MessageSentTime = DateTimeOffset.UtcNow,
                        MyProfilePicture = Myprofilepicture,
                    },
                    new ChatMessagelistitemViewModel
                    {
                        Message = Message,
                        NewContentAvailable = true,
                        ImageAttachment = new ChatMessageListItemImageAttachmentViewModel
                        {
                            ThumbnailUrl = "https://anywhere",
                        },
                        IsSelected = true,
                        IsSendByMe = false,
                        MessageSentTime = DateTimeOffset.UtcNow,
                        Friendsprofile = Source,
                    }
                },
            });
        } 

        #endregion
    }
}

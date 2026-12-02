using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Chat_App
{
    /// <summary>
    /// 聊天消息项
    /// </summary>
    public class ChatMessagelistitemViewModel : BaseViewModel
    {
        /// <summary>
        /// 发送的名称
        /// </summary>
        public string? SendName { get; set; }


        /// <summary>
        /// 发送内容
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
        /// 聊天框的头像
        /// </summary>
        public ImageSource? Friendsprofile  { get; set; }

        /// <summary>
        /// 是否是我发送的消息
        /// </summary>
        public bool IsSendByMe { get; set; }

        /// <summary>
        /// 本人的头像
        /// </summary>
        public ImageSource? MyProfilePicture { get; set; }

        /// <summary>
        /// 消息被阅读的时间
        /// </summary>
        public DateTimeOffset MessageReadTime { get; set; }

        /// <summary>
        /// 消息发送的时间
        /// </summary>
        public DateTimeOffset MessageSentTime { get; set; }

        /// <summary>
        /// 消息是否已经阅读
        /// </summary>
        public bool IsMessageRead => MessageReadTime > DateTimeOffset.MinValue;

        /// <summary>
        /// 发送的表情
        /// </summary>
        public string? EmojiIcon { get; set; }

        /// <summary>
        /// 是否是新的列表
        /// </summary>
        public bool NewItem { get; set; }

        /// <summary>
        /// 聊天页面中的图片
        /// </summary>
        public ChatMessageListItemImageAttachmentViewModel ImageAttachment { get; set; }

        /// <summary>
        /// 是否有消息
        /// </summary>
        public bool HasMessaeg => Message != null;


        /// <summary>
        /// 是否有图片
        /// </summary>
        public bool HasImageAttachment => ImageAttachment != null;
    }
}

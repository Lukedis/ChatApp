

using System.Collections.ObjectModel;
using System.Windows.Media.Imaging;

namespace Chat_App
{
    public class ChatMessageListDesignModel : ChatMessagelistViewModel
    {
        #region Public Property

        /// <summary>
        ///  本类的静态示例
        /// </summary>
        public static ChatMessageListDesignModel Instance => new ChatMessageListDesignModel();

        #endregion

        #region Constructor
        public ChatMessageListDesignModel()
        {
            Items = new ObservableCollection<ChatMessagelistitemViewModel>
            {
                new ChatMessagelistitemViewModel
                {
                    SendName = "Jack",
                    Message = "The sun rose slowly, painting the sky with brilliant shades of orange and pink, promising a brand new day filled with endless possibilities and fresh opportunities for everyone.",
                    MessageSentTime = DateTimeOffset.UtcNow,
                    IsSendByMe = false,
                    Friendsprofile = new BitmapImage(new Uri("pack://application:,,,/Chat_App;component/Images/Background/Peopel.jpg"))
                },
                new ChatMessagelistitemViewModel
                {
                    SendName = "Jack",
                    Message = "Birds chirped cheerfully outside my window, welcoming the gentle morning breeze and the golden sunshine of a brand new day ahead..",
                    MessageSentTime = DateTimeOffset.UtcNow,
                    MessageReadTime = DateTimeOffset.UtcNow.Subtract(TimeSpan.FromDays(1.3)),
                    IsSendByMe = true,
                    MyProfilePicture = new BitmapImage(new Uri("pack://application:,,,/Chat_App;component/Images/Background/LoginIcon.jpg"))
                },
                new ChatMessagelistitemViewModel
                {
                    SendName = "Jack",
                    Message = "The old wooden sailboat creaked softly as it glided across the calm, moonlit bay under a blanket of twinkling stars..",
                    MessageSentTime = DateTimeOffset.UtcNow,
                    IsSendByMe = false,
                    Friendsprofile = new BitmapImage(new Uri("pack://application:,,,/Chat_App;component/Images/Background/Peopel.jpg"))
                },
            };
        } 
        #endregion
    }
}

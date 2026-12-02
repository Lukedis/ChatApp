using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;


namespace Chat_App
{
    /// <summary>
    /// 设计时的测试列表项数据
    /// </summary>
    public class ChatMessagelistitemDesignModel : ChatMessagelistitemViewModel
    {
        #region Singleton
        /// <summary>
        /// 这个类的静态单例
        /// </summary>
        public static ChatMessagelistitemDesignModel Instance => new ChatMessagelistitemDesignModel(); 

        #endregion

        #region Constructor
        public ChatMessagelistitemDesignModel()
        {
            Friendsprofile = new BitmapImage(new Uri("pack://application:,,,/Chat_App;component/Images/Background/Peopel.jpg"));
            SendName = "Luke";
            Message = "Hey, I just finished watching that amazing movie you recommended yesterday, and honestly, it completely blew my mind away!";
            IsSendByMe = true;
            MessageSentTime = DateTimeOffset.UtcNow;
            MessageReadTime = DateTimeOffset.UtcNow.Subtract(TimeSpan.FromDays(1.3));
        } 
        #endregion
    }
}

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
    public class ChatlistitemDesignModel : ChatlistitemViewModel
    {
        #region Singleton
        /// <summary>
        /// 这个类的静态单例
        /// </summary>
        public static ChatlistitemDesignModel Instance => new ChatlistitemDesignModel(); 
        #endregion

        #region Constructor
        public ChatlistitemDesignModel()
        {
            Source = new BitmapImage(new Uri("pack://application:,,,/Chat_App;component/Images/Background/Peopel.jpg"));
            FriendName = "Luke";
            Message = "Hey, I just finished watching that amazing movie you recommended yesterday, and honestly, it completely blew my mind away!";
        } 
        #endregion
    }
}

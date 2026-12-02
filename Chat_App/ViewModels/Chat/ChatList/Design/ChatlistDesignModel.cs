

using System.Windows.Media.Imaging;


namespace Chat_App
{
    /// <summary>
    /// 设计阶段的数据
    /// </summary>
    public class ChatlistDesignModel : ChatlistViewModel
    {
        /// <summary>
        /// 静态单例
        /// </summary>
        public static ChatlistDesignModel Instance => new ChatlistDesignModel();

        public ChatlistDesignModel()
        {
            //创建一个ChatlistitemViewModel类型的列表
            Items = new List<ChatlistitemViewModel>
            {
                //创建好友
                new ChatlistitemViewModel
                {
                    Source = new BitmapImage(new Uri("pack://application:,,,/Chat_App;component/Images/Background/Peopel.jpg")),
                    FriendName = "Jack",
                    Message = "The quick brown fox jumps over the lazy dog.",
                    NewContentAvailable = true,
                    IsDisplayUnread = true,
                    UnreadMessages = 2,
                },
                new ChatlistitemViewModel
                {
                    Source = new BitmapImage(new Uri("pack://application:,,,/Chat_App;component/Images/Background/Alex.jpg")),
                    FriendName = "Luke",
                    Message = "A gentle breeze blew through the open window quietly.",
                },
                new ChatlistitemViewModel
                {
                    Source = new BitmapImage(new Uri("pack://application:,,,/Chat_App;component/Images/Background/Riben.jpg")),
                    FriendName = "さくら",
                    Message = "The adventurous explorer trekked through dense jungles, discovering ancient ruins and encountering exotic wildlife along the challenging path forward.",
                    IsSelected = true,
                    IsDisplayUnread = true,
                    UnreadMessages = 3,
                },
                new ChatlistitemViewModel
                {
                    Source = new BitmapImage(new Uri("pack://application:,,,/Chat_App;component/Images/Background/ShowMark.jpg")),
                    FriendName = "陽翔",
                    Message = "On a crisp autumn morning, the old fisherman cast his net into the shimmering lake, hoping for a bountiful catch.",
                    UnreadMessages = 5,
                    IsDisplayUnread = true,
                },
                new ChatlistitemViewModel
                {
                    Source = new BitmapImage(new Uri("pack://application:,,,/Chat_App;component/Images/Background/Jordan.jpg")),
                    FriendName = "Jordan ",
                    Message = "On quiet mornings, she finds immense comfort in slowly sipping a steaming cup of richly aromatic coffee",
                },
                new ChatlistitemViewModel
                {
                    Source = new BitmapImage(new Uri("pack://application:,,,/Chat_App;component/Images/Background/Touxiang.jpg")),
                    FriendName = "Alex",
                    Message = "he dedicated scientist spent countless hours in the laboratory, conducting experiments to find cures for various diseases.",
                    UnreadMessages = 2,
                    IsDisplayUnread = true,
                },
                new ChatlistitemViewModel
                {
                    Source = new BitmapImage(new Uri("pack://application:,,,/Chat_App;component/Images/Background/Liux.jpeg")),
                    FriendName = "韩雯雯",
                    Message = "Under the starry night sky, campers sat around the crackling fire, sharing stories and singing songs together."
                },
                new ChatlistitemViewModel
                {
                    Source = new BitmapImage(new Uri("pack://application:,,,/Chat_App;component/Images/Background/Sime.jpeg")),
                    FriendName = "별빛에 그댄",
                    Message = "Children laughed joyfully while building sandcastles on the sunny beach during their wonderful summer vacation together.。",
                },
                new ChatlistitemViewModel
                {
                    Source = new BitmapImage(new Uri("pack://application:,,,/Chat_App;component/Images/Background/Jack.jpg")),
                    FriendName = "ShowMark",
                    Message = "Any places you've visited recently or dream of visiting?。",
                    UnreadMessages = 1,
                    IsDisplayUnread = true,
                },
                new ChatlistitemViewModel
                {
                    Source = new BitmapImage(new Uri("pack://application:,,,/Chat_App;component/Images/Background/Gule.jpeg")),
                    FriendName = "Jeff",
                    Message = "How has your day been so far? Anything interesting happen?。",
                },
                new ChatlistitemViewModel
                {
                    Source = new BitmapImage(new Uri("pack://application:,,,/Chat_App;component/Images/Background/Some.jpg")),
                    FriendName = "烟雨任平生",
                    Message = "Through the bustling city streets, the delivery rider navigated skillfully, carrying important packages to their destinations.",
                },
            };
        }
    }
}

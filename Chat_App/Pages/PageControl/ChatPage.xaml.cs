

using System.Security;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;

namespace Chat_App
{
    /// <summary>
    /// LoginPage.xaml 的交互逻辑
    /// </summary>
    public partial class ChatPage : BasePage<ChatMessagelistViewModel>
    {
        #region Contructor

        public ChatPage() : base()
        {
            InitializeComponent();
        }

        public ChatPage(ChatMessagelistViewModel specificViewModel) : base(specificViewModel)
        {
            InitializeComponent();
        }

        #endregion

        /// <summary>
        /// 每次点击好友触发的事件
        /// </summary>
        protected override void OnViewModelChanged()
        {
            if (ChatMessageList == null) return;

            var storyboard = new Storyboard();
            storyboard.AddFadeIn(1);
            storyboard.Begin(ChatMessageList);

            MessageText.Focus();
        }

        private void MessageText_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            var textbox = sender as TextBox;

            if (textbox == null) return;

            // 按下Enter键+Control键换行
            if (e.Key == Key.Enter)
            {
                if (Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
                {
                    var index = textbox.CaretIndex;

                    textbox.Text = textbox.Text.Insert(index, Environment.NewLine);

                    textbox.CaretIndex = index + Environment.NewLine.Length;

                    e.Handled = true;
                }
                else
                    ViewModel.Send();

                e.Handled = true;
            }
                
        }
    }
}

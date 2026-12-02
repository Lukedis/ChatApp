
using System.Windows.Input;

namespace Chat_App
{
    /// <summary>
    /// 设置页面的视图模型
    /// </summary>
    public class TextEntryViewModel : BaseViewModel
    {
        #region Public Properties

        /// <summary>
        /// 标签
        /// </summary>
        public string? Label { get; set; }

        /// <summary>
        /// 原始文本
        /// </summary>
        public string? OriginalText { get; set; }

        /// <summary>
        /// 编辑的文本
        /// </summary>
        public string? EditedText { get; set; }

        /// <summary>
        /// 当前的模式
        /// True:编辑模式
        /// False:不是编辑模式
        /// </summary>
        public bool Editing { get; set; }

        #endregion

        #region Public Command

        /// <summary>
        /// 编辑命令
        /// </summary>
        public ICommand EditCommand { get; set; }

        /// <summary>
        /// 取消命令
        /// </summary>
        public ICommand CancelCommand { get; set; }

        /// <summary>
        /// 保存命令
        /// </summary>
        public ICommand SaveCommand { get; set; }

        #endregion

        #region Constructor

        public TextEntryViewModel()
        {
            EditCommand = new RelayCommand(Edit);
            CancelCommand = new RelayCommand(Cancel);
            SaveCommand = new RelayCommand(Save);
        }

        #endregion

        #region Command Methods

        /// <summary>
        /// 编辑
        /// </summary>
        public void Edit()
        {
            // 编辑的文本等于原始的文本
            EditedText = OriginalText;


            Editing = true;
        }

        /// <summary>
        /// 取消
        /// </summary>
        public void Cancel()
        {
            // 编辑的文本等于原始的文本
            EditedText = OriginalText;

            Editing = false;
        }
        /// <summary>
        /// 保存
        /// </summary>
        public void Save()
        {
            // TODO:保存内容
            OriginalText = EditedText;

            Editing = false;
        }
        #endregion
    }
}

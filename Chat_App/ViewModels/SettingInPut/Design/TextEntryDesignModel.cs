
namespace Chat_App
{
    public class TextEntryDesignModel : TextEntryViewModel
    {
        /// <summary>
        /// TextEntry设计时的数据
        /// </summary>
        public static TextEntryDesignModel Instance { get; set; } = new TextEntryDesignModel();

        public TextEntryDesignModel()
        {
            Label = "Name";
            OriginalText = "Sova Lili";
            EditedText = "Editing :)";
        }
    }
}

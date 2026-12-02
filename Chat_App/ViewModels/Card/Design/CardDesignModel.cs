using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat_App
{
    /// <summary>
    ///  card设计时的模型
    /// </summary>
    public class CardDesignModel : CardViewModel
    {
        public static CardDesignModel Instance => new CardDesignModel();

        public CardDesignModel()
        {
            PhoneIcon = "🐱";
            PhoneBrand = "MiMi";
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace Chat_App
{
    /// <summary>
    /// 有密码的接口，访问PasswordBox中的SecureString
    /// </summary>
    public interface IHavePassword
    {
        /// <summary>
        /// 安全的密码
        /// </summary>
        public SecureString SecurePassword {  get; }
    }
}

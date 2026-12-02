

using System.Runtime.InteropServices;
using System.Security;

namespace Chat_App
{
    public static class SecureStringHelpers
    {
        /// <summary>
        /// 将SecureString转换为string--SecureString的扩展方法
        /// </summary>
        /// <param name="secureString">安全字符串</param>
        /// <returns></returns>
        public static string SercureStringConverterToString(this SecureString secureString)
        {
            // 如果传入为空，则返回空字符串
            if (secureString == null) return string.Empty;

            // 用于保存非托管内存的指针
            var unmanageString = IntPtr.Zero;

            try
            {
                // 将 SecureString 解密并复制到非托管内存（Unicode 格式）
                unmanageString = Marshal.SecureStringToGlobalAllocUnicode(secureString);

                // 从非托管内存中读取 Unicode 字符串，返回普通 string
                return Marshal.PtrToStringUni(unmanageString);
            }
            finally
            {
                // 无论是否出错，都要清零并释放非托管内存中的明文数据，防止泄漏
                Marshal.ZeroFreeGlobalAllocUnicode(unmanageString);
            }
        }
    }
}

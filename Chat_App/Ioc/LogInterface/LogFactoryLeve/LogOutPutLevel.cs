
namespace Chat_App
{
    /// <summary>
    /// 日志的输出级别
    /// </summary>
    public enum LogOutPutLevel
    {
        /// <summary>
        /// 记录所有信息
        /// </summary>
        Debug = 1,

        /// <summary>
        /// 记录除了Debug外的所有信息
        /// </summary>
        Verbose = 2,

        /// <summary>
        /// 忽略调试信息，记录所有信息性的信息
        /// </summary>
        Informative = 3,

        /// <summary>
        /// 仅记录严重错误、警告
        /// </summary>
        Critical = 4,

        /// <summary>
        /// 不记录任何信息
        /// </summary>
        Nothing = 7,
    }
}


namespace Chat_App
{
    /// <summary>
    /// 日志级别
    /// </summary>
    public enum LogLevel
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
        /// 记录警告
        /// </summary>
        Warning = 4,

        /// <summary>
        /// 记录错误
        /// </summary>
        Error = 5,

        // <summary>
        /// 记录成功
        /// </summary>
        Success = 6,
    }
}

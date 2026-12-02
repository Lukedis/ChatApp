
namespace Chat_App
{
    /// <summary>
    /// 观察者
    /// </summary>
    public interface ILogger
    {
        /// <summary>
        /// 日志记录的消息
        /// </summary>
        /// <param name="message">消息</param>
        /// <param name="leve">级别</param>
        void Log(string message, LogLevel leve);
    }
}

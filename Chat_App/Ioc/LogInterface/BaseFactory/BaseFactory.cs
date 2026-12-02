using System.IO;
using System.Runtime.CompilerServices;

namespace Chat_App
{
    /// <summary>
    /// 基础日志工厂实现类
    /// 实现了ILogFactory接口，提供具体的日志记录功能
    /// 采用观察者模式管理多个日志记录器
    /// </summary>
    public class BaseFactory : ILogFactory
    {
        #region Protected Methods

        /// <summary>
        /// 日志记录器列表，存储所有已注册的日志记录器实例
        /// 使用List保证记录器的顺序
        /// </summary>
        protected List<ILogger> mLogger = new List<ILogger>();

        /// <summary>
        /// 日志记录器操作的线程锁
        /// 确保在多线程环境下对记录器列表的访问是线程安全的
        /// </summary>
        protected object mLoggerLock = new object();

        #endregion

        #region Public Properties

        /// <summary>
        /// 获取或设置日志输出级别
        /// 只有达到或高于此级别的日志才会被处理和分发
        /// 用于过滤低级别日志，提高性能
        /// </summary>
        public LogOutPutLevel LogOutPutLevel { get; set; }

        /// <summary>
        /// 获取或设置是否包含日志源详细信息
        /// 当为true时，日志消息会包含文件名、方法名和行号信息
        /// 便于调试和问题定位
        /// </summary>
        public bool IncludeLogOriginDetails { get; set; } = true;

        #endregion

        #region Constructor

        /// <summary>
        /// 默认构造函数
        /// 初始化工厂并添加控制台日志记录器作为默认输出
        /// </summary>
        public BaseFactory(ILogger[] loggers = null)
        {
            // 添加默认的Logger - 控制台输出
            // 确保工厂创建后立即具备基本的日志输出能力
            AddLogger(new ConsoleLogger());

            // 添加任何其他传递的参数
            if (loggers is not null)
                foreach (var logger in loggers)
                    AddLogger(logger);
        }

        #endregion

        #region Public Events

        /// <summary>
        /// 新日志事件
        /// 当有新的日志记录被创建时触发
        /// 使用空委托初始化，避免空引用异常
        /// 事件参数包含日志消息内容和级别信息
        /// </summary>
        public event Action<(string Message, LogLevel Leve)> NewLog = (details) => { };

        #endregion

        #region Public Methods

        /// <summary>
        /// 添加日志记录器到工厂
        /// 线程安全操作，避免重复添加相同的记录器
        /// </summary>
        /// <param name="logger">要添加的日志记录器实例</param>
        /// <exception cref="NotImplementedException">当方法未实现时抛出</exception>
        public void AddLogger(ILogger logger)
        {
            // 使用锁确保线程安全，防止在多线程环境下出现竞争条件
            lock (mLoggerLock)
            {
                // 检查是否已存在相同的记录器，避免重复添加
                if (!mLogger.Contains(logger))
                    mLogger.Add(logger);
            }
        }

        /// <summary>
        /// 从工厂中移除指定的日志记录器
        /// 线程安全操作，确保记录器列表的一致性
        /// </summary>
        /// <param name="logger">要移除的日志记录器实例</param>
        /// <exception cref="NotImplementedException">当方法未实现时抛出</exception>
        public void RemoveLogger(ILogger logger)
        {
            // 使用锁确保线程安全
            lock (mLoggerLock)
            {
                // 检查记录器是否存在，避免不必要的移除操作
                if (mLogger.Contains(logger))
                    mLogger.Remove(logger);
            }
        }

        /// <summary>
        /// 记录日志消息的核心方法
        /// 根据配置处理消息格式，并分发给所有注册的记录器
        /// 使用CallerMemberName等特性自动获取调用上下文信息
        /// </summary>
        /// <param name="message">要记录的日志消息内容</param>
        /// <param name="leve">日志级别，默认为Informative</param>
        /// <param name="origin">调用源方法名，由编译器自动填充</param>
        /// <param name="filePath">源代码文件路径，由编译器自动填充</param>
        /// <param name="lineNumber">代码行号，由编译器自动填充</param>
        public void Log(
            string message,
            LogLevel leve = LogLevel.Informative,
            [CallerMemberName] string origin = "",
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0)
        {
            // 检查日志级别是否达到输出要求
            // 使用数值比较提高性能，避免不必要的日志处理
            if ((int)leve < (int)LogOutPutLevel)
                return;

            // 如果需要包含源信息，则格式化消息
            // 提取文件名而非完整路径，使日志更简洁
            if (IncludeLogOriginDetails)
                message = $"|{Path.GetFileName(filePath)} -> {origin}() -> Line {lineNumber}| -- {message}";

            // 遍历所有记录器并分发日志消息
            // 注意：此处未加锁，可能在遍历过程中集合被修改
            // 实际使用时可能需要考虑线程安全
            mLogger.ForEach(logger => logger.Log(message, leve));

            // 触发新日志事件，通知所有订阅者
            // 使用Invoke确保事件处理程序能够接收到日志信息
            NewLog.Invoke((message, leve));
        }

        #endregion
    }
}
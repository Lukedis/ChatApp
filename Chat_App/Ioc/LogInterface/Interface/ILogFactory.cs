
using System.Runtime.CompilerServices;

namespace Chat_App
{
    /// <summary>
    /// 日志工厂接口
    /// 负责管理和协调多个日志记录器，提供统一的日志记录入口
    /// 实现观察者模式，允许监听新日志事件
    /// </summary>
    public interface ILogFactory
    {
        #region Properties

        /// <summary>
        /// 获取或设置日志的输出级别
        /// 只有达到或高于此级别的日志才会被处理
        /// 用于全局控制日志的详细程度
        /// </summary>
        LogOutPutLevel LogOutPutLevel { get; set; }

        /// <summary>
        /// 获取或设置是否包含日志源详细信息
        /// 当设置为 true 时，日志将包含：
        /// - 源代码文件路径
        /// - 行号信息
        /// - 调用源（方法名等）
        /// </summary>
        bool IncludeLogOriginDetails { get; set; }

        #endregion

        #region Events

        /// <summary>
        /// 新日志事件
        /// 当有任何新的日志记录被创建时触发
        /// 事件的发布者
        /// 参数：
        /// - string: 日志消息内容
        /// - LogFactoryLeve: 日志级别
        /// 可用于实时日志显示、日志转发等场景
        /// </summary>
        event Action<(string Message, LogLevel Leve)> NewLog;

        #endregion

        #region Methods

        /// <summary>
        /// 添加日志记录器到工厂
        /// 工厂将把日志消息分发到所有已注册的记录器
        /// 支持多个输出目标（如文件、控制台、数据库等）
        /// </summary>
        /// <param name="logger">要添加的日志记录器实例</param>
        void AddLogger(ILogger logger);

        /// <summary>
        /// 从工厂中移除指定的日志记录器
        /// 当不再需要某个记录器时调用，如关闭文件输出等
        /// </summary>
        /// <param name="logger">要移除的日志记录器实例</param>
        void RemoveLogger(ILogger logger);

        /// <summary>
        /// 记录日志消息的核心方法
        /// 根据配置的级别和选项处理日志消息，并分发给所有注册的记录器
        /// </summary>
        /// <param name="message">要记录的日志消息内容</param>
        /// <param name="leve">日志级别，默认为 Informative（信息级别）</param>
        /// <param name="origin">日志来源标识，通常是方法名或类名</param>
        /// <param name="filePath">记录日志的源代码文件路径</param>
        /// <param name="lineNumber">记录日志的代码行号</param>
        void Log(string message, 
            LogLevel leve = LogLevel.Informative, 
            [CallerMemberName]string origin = "", 
            [CallerFilePath] string filePath = "", 
            [CallerLineNumber]int lineNumber = 0);

        #endregion
    }
}
namespace Chat_App
{
    public class FileLogger : ILogger
    {
        #region Public Properties

        /// <summary>
        /// 要写入的文件路径
        /// </summary>
        public string FilePath { get; set; }

        /// <summary>
        /// 如果为true，则每条日志都会显示时间
        /// </summary>
        public bool LogTime { get; set; } = true;

        #endregion

        #region Constructor

        public FileLogger(string filepath)
        {
            FilePath = filepath;
        }

        #endregion

        public void Log(string message, LogLevel leve)
        {
            // 或者获取本地时间
            var writeTime = DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss");

            // 是否显示日志时间
            var timeLogString = LogTime ? $"|{writeTime}| -- " : "";

            // 将日志写入到文件（添加 Environment.NewLine 实现换行）
            ServiceProvider.File.WriteAllTextToFileAsync(
                $"{timeLogString}{message} -- {leve}{Environment.NewLine}",
                FilePath,
                append: true
            );
        }
    }
}
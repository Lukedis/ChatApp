
namespace Chat_App
{
    /// <summary>
    /// 添加日志到控制台
    /// </summary>
    public class ConsoleLogger : ILogger
    {
        public void Log(string message, LogLevel leve)
        {
            var consoleOldColor = Console.ForegroundColor;

            var consoleNewColor = ConsoleColor.White;

            switch (leve)
            {
                case LogLevel.Debug:
                    Console.ForegroundColor = ConsoleColor.Blue;
                    break;

                case LogLevel.Verbose:
                    Console.ForegroundColor = ConsoleColor.Gray;
                    break;

                case LogLevel.Informative:
                    Console.ForegroundColor = ConsoleColor.White;
                    break;

                case LogLevel.Warning:
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    break;

                case LogLevel.Success:
                    Console.ForegroundColor = ConsoleColor.Green;
                    break;

                case LogLevel.Error:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }

            Console.ForegroundColor = consoleOldColor;

            Console.WriteLine(message);

            Console.ForegroundColor = consoleOldColor;
        }
    }
}

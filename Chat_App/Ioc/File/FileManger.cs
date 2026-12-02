

using System.IO;

namespace Chat_App
{
    public class FileManger : IFileManger
    {
        /// <summary>
        /// 将日志写入到指定的文件
        /// </summary>
        /// <param name="text">要想写入的文本</param>
        /// <param name="path">写入文件的路径</param>
        /// <param name="append">有相同是否覆盖</param>
        /// <returns></returns>
        public async Task WriteAllTextToFileAsync(string text, string path, bool append = false)
        {
            // TODO:添加异常的捕获

            // TODO:规范化路径

            // 锁住异步任务
            await AsyncAwaiter.AwaitAsync(nameof(FileManger) + path, async () =>
            {
                await Task.Run(() =>
                {
                    // 写入日志到文件
                    using (var fileStream = (TextWriter)new StreamWriter(File.Open(path, append ? FileMode.Append : FileMode.Create)))
                        fileStream.Write(text);
                });
            });
        }
    }
}

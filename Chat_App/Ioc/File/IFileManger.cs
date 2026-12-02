namespace Chat_App
{
    public interface IFileManger
    {
        /// <summary>
        /// 将日志写入到指定的文件
        /// </summary>
        /// <param name="text">要想写入的文本</param>
        /// <param name="path">写入文件的路径</param>
        /// <param name="append">有相同是否覆盖</param>
        /// <returns></returns>
        Task WriteAllTextToFileAsync(string text, string path, bool append = false);
    }
}

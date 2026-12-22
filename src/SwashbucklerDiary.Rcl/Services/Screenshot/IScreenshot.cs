namespace SwashbucklerDiary.Rcl.Services
{
    public interface IScreenshot
    {
        /// <summary>
        /// 捕获指定元素选择器的屏幕截图
        /// </summary>
        /// <param name="selector">元素选择器</param>
        /// <returns>文件路径</returns>
        /// <exception cref="ArgumentOutOfRangeException">文件大小超过最大允许值</exception>
        Task<string?> CaptureAsync(string selector);
    }
}

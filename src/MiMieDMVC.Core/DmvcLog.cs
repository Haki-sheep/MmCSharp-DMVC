using System;

namespace MiMieDMVC
{
    /// <summary>
    /// DMVC 日志桥接
    /// </summary>
    public static class DmvcLog
    {
        /// <summary>
        /// 错误日志委托
        /// </summary>
        public static Action<string> LogError { get; set; } = _ => { };
    }
}

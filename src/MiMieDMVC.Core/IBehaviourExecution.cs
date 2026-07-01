using System;

namespace MiMieDMVC
{
    /// <summary>
    /// 三模块执行顺序表
    /// </summary>
    public interface IBehaviourExecution
    {
        /// <summary>
        /// Logic 层类型顺序
        /// </summary>
        Type[] GetLogicBehaviourExecution();

        /// <summary>
        /// Data 层类型顺序
        /// </summary>
        Type[] GetDataBehaviourExecution();

        /// <summary>
        /// Message 层类型顺序
        /// </summary>
        Type[] GetMessageBehaviourExecution();
    }
}

namespace MiMieDMVC
{
    /// <summary>
    /// Message 消息层
    /// </summary>
    public interface IMessageBehaviour
    {
        /// <summary>
        /// 创建
        /// </summary>
        void OnCreate();

        /// <summary>
        /// 销毁
        /// </summary>
        void OnDestroy();
    }
}

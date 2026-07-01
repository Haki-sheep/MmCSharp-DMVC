namespace MiMieDMVC
{
    /// <summary>
    /// Logic 控制层
    /// </summary>
    public interface ILogicBehaviour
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

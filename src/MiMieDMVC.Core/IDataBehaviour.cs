namespace MiMieDMVC
{
    /// <summary>
    /// Data 数据层
    /// </summary>
    public interface IDataBehaviour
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

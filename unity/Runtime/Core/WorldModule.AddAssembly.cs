namespace MiMieDMVC
{
    /// <summary>
    /// 世界模块注册扩展
    /// </summary>
    public partial class WorldModule
    {
        /// <summary>
        /// 注册 Logic
        /// </summary>
        public void AddLogicCtrl(ILogicBehaviour logicBehaviour)
        {
            logicBehaviourDict.Add(logicBehaviour.GetType().Name, logicBehaviour);
            logicBehaviour.OnCreate();
        }

        /// <summary>
        /// 注册 Data
        /// </summary>
        public void AddDataCtrl(IDataBehaviour dataBehaviour)
        {
            dataBehaviourDict.Add(dataBehaviour.GetType().Name, dataBehaviour);
            dataBehaviour.OnCreate();
        }

        /// <summary>
        /// 注册 Message
        /// </summary>
        public void AddMessageCtrl(IMessageBehaviour messageBehaviour)
        {
            messageBehaviourDict.Add(messageBehaviour.GetType().Name, messageBehaviour);
            messageBehaviour.OnCreate();
        }
    }
}

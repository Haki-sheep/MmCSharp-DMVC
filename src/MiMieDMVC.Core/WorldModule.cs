using System;
using System.Collections.Generic;

namespace MiMieDMVC
{
    /// <summary>
    /// 世界模块容器
    /// </summary>
    public partial class WorldModule
    {
        /// <summary>
        /// Logic 字典
        /// </summary>
        private readonly Dictionary<string, ILogicBehaviour> logicBehaviourDict = new Dictionary<string, ILogicBehaviour>();

        /// <summary>
        /// Data 字典
        /// </summary>
        private readonly Dictionary<string, IDataBehaviour> dataBehaviourDict = new Dictionary<string, IDataBehaviour>();

        /// <summary>
        /// Message 字典
        /// </summary>
        private readonly Dictionary<string, IMessageBehaviour> messageBehaviourDict = new Dictionary<string, IMessageBehaviour>();

        /// <summary>
        /// 创建
        /// </summary>
        public virtual void OnCreate() { }

        /// <summary>
        /// 更新
        /// </summary>
        public virtual void OnUpdate() { }

        /// <summary>
        /// 销毁
        /// </summary>
        public virtual void OnDestroy() { }

        /// <summary>
        /// 销毁后处理
        /// </summary>
        public virtual void OnDestroyPostProcess(object args) { }

        /// <summary>
        /// 销毁世界
        /// </summary>
        public virtual void DestroyWorld(string nameSpace, object pars = null)
        {
            var needRemoveList = new List<string>();

            needRemoveList.Clear();
            foreach (var logic in logicBehaviourDict)
            {
                if (string.Equals(logic.Value.GetType().Namespace, nameSpace))
                    needRemoveList.Add(logic.Key);
            }

            foreach (var key in needRemoveList)
            {
                logicBehaviourDict[key].OnDestroy();
                logicBehaviourDict.Remove(key);
            }

            needRemoveList.Clear();
            foreach (var data in dataBehaviourDict)
            {
                if (string.Equals(data.Value.GetType().Namespace, nameSpace))
                    needRemoveList.Add(data.Key);
            }

            foreach (var key in needRemoveList)
            {
                dataBehaviourDict[key].OnDestroy();
                dataBehaviourDict.Remove(key);
            }

            needRemoveList.Clear();
            foreach (var message in messageBehaviourDict)
            {
                if (string.Equals(message.Value.GetType().Namespace, nameSpace))
                    needRemoveList.Add(message.Key);
            }

            foreach (var key in needRemoveList)
            {
                messageBehaviourDict[key].OnDestroy();
                messageBehaviourDict.Remove(key);
            }

            OnDestroy();
            OnDestroyPostProcess(pars);
        }

        /// <summary>
        /// 获取 Logic 模块
        /// </summary>
        public T GetExistLogicCtrl<T>() where T : class, ILogicBehaviour
        {
            if (logicBehaviourDict.TryGetValue(typeof(T).Name, out ILogicBehaviour logic))
                return logic as T;

            DmvcLog.LogError($"GetExistLogicCtrl<{typeof(T).Name}> failed");
            return default;
        }

        /// <summary>
        /// 获取 Data 模块
        /// </summary>
        public T GetExistDataCtrl<T>() where T : class, IDataBehaviour
        {
            if (dataBehaviourDict.TryGetValue(typeof(T).Name, out IDataBehaviour data))
                return data as T;

            DmvcLog.LogError($"GetExistDataCtrl<{typeof(T).Name}> failed");
            return default;
        }

        /// <summary>
        /// 获取 Message 模块
        /// </summary>
        public T GetExistMessageCtrl<T>() where T : class, IMessageBehaviour
        {
            if (messageBehaviourDict.TryGetValue(typeof(T).Name, out IMessageBehaviour message))
                return message as T;

            DmvcLog.LogError($"GetExistMessageCtrl<{typeof(T).Name}> failed");
            return default;
        }
    }
}

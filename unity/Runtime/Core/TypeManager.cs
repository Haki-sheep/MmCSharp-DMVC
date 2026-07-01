using System;
using System.Collections.Generic;
using System.Reflection;

namespace MiMieDMVC
{
    /// <summary>
    /// 反射扫描与模块初始化
    /// </summary>
    public static class TypeManager
    {
        /// <summary>
        /// 当前执行顺序表
        /// </summary>
        private static IBehaviourExecution mbehaviourExecution;

        /// <summary>
        /// 初始化世界程序集
        /// </summary>
        public static void InitWolrdAssemblies(WorldModule targetWorld, IBehaviourExecution behaviourExecution)
        {
            mbehaviourExecution = behaviourExecution;

            if (behaviourExecution == null)
            {
                DmvcLog.LogError(
                    $"World {targetWorld.GetType().Name} 未注册 IBehaviourExecution\n" +
                    "请用执行顺序窗口生成脚本 或调用 WorldManager.RegisterBehaviourExecution");
            }

            Assembly worldAssembly = targetWorld.GetType().Assembly;
            if (worldAssembly == null)
            {
                DmvcLog.LogError("WorldAssembly not found");
                return;
            }

            Type logicType = typeof(ILogicBehaviour);
            Type dataType = typeof(IDataBehaviour);
            Type messageType = typeof(IMessageBehaviour);

            Type[] typeArr = worldAssembly.GetTypes();
            var logicTypeOrderList = new List<TypeOrder>();
            var dataTypeOrderList = new List<TypeOrder>();
            var messageTypeOrderList = new List<TypeOrder>();

            foreach (Type type in typeArr)
            {
                if (type.Namespace != targetWorld.GetType().Namespace)
                    continue;

                if (type.IsAbstract)
                    continue;

                if (logicType.IsAssignableFrom(type))
                {
                    int orderIndex = GetLogicBehaviourExecutionOrderIndex(type);
                    logicTypeOrderList.Add(new TypeOrder(orderIndex, type));
                }

                if (dataType.IsAssignableFrom(type))
                {
                    int orderIndex = GetDataBehaviourExecutionOrderIndex(type);
                    dataTypeOrderList.Add(new TypeOrder(orderIndex, type));
                }

                if (messageType.IsAssignableFrom(type))
                {
                    int orderIndex = GetMessageBehaviourExecutionOrderIndex(type);
                    messageTypeOrderList.Add(new TypeOrder(orderIndex, type));
                }
            }

            logicTypeOrderList.Sort((a, b) => a.order.CompareTo(b.order));
            dataTypeOrderList.Sort((a, b) => a.order.CompareTo(b.order));
            messageTypeOrderList.Sort((a, b) => a.order.CompareTo(b.order));

            // 初始化顺序 Data -> Message -> Logic
            foreach (TypeOrder typeOrder in dataTypeOrderList)
            {
                var dataBehaviour = Activator.CreateInstance(typeOrder.type) as IDataBehaviour;
                targetWorld.AddDataCtrl(dataBehaviour);
            }

            foreach (TypeOrder typeOrder in messageTypeOrderList)
            {
                var messageBehaviour = Activator.CreateInstance(typeOrder.type) as IMessageBehaviour;
                targetWorld.AddMessageCtrl(messageBehaviour);
            }

            foreach (TypeOrder typeOrder in logicTypeOrderList)
            {
                var logicBehaviour = Activator.CreateInstance(typeOrder.type) as ILogicBehaviour;
                targetWorld.AddLogicCtrl(logicBehaviour);
            }

            logicTypeOrderList.Clear();
            dataTypeOrderList.Clear();
            messageTypeOrderList.Clear();
            mbehaviourExecution = null;
        }

        /// <summary>
        /// Logic 顺序索引
        /// </summary>
        private static int GetLogicBehaviourExecutionOrderIndex(Type type)
        {
            if (mbehaviourExecution == null)
                return 999;

            Type[] logicTypeArr = mbehaviourExecution.GetLogicBehaviourExecution();
            for (int i = 0; i < logicTypeArr.Length; i++)
            {
                if (logicTypeArr[i] == type)
                    return i;
            }

            return 999;
        }

        /// <summary>
        /// Data 顺序索引
        /// </summary>
        private static int GetDataBehaviourExecutionOrderIndex(Type type)
        {
            if (mbehaviourExecution == null)
                return 999;

            Type[] dataTypeArr = mbehaviourExecution.GetDataBehaviourExecution();
            for (int i = 0; i < dataTypeArr.Length; i++)
            {
                if (dataTypeArr[i] == type)
                    return i;
            }

            return 999;
        }

        /// <summary>
        /// Message 顺序索引
        /// </summary>
        private static int GetMessageBehaviourExecutionOrderIndex(Type type)
        {
            if (mbehaviourExecution == null)
                return 999;

            Type[] messageTypeArr = mbehaviourExecution.GetMessageBehaviourExecution();
            for (int i = 0; i < messageTypeArr.Length; i++)
            {
                if (messageTypeArr[i] == type)
                    return i;
            }

            return 999;
        }
    }
}

using System;
using System.Collections.Generic;

namespace MiMieDMVC
{
    /// <summary>
    /// 世界管理器
    /// </summary>
    public static class WorldManager
    {
        /// <summary>
        /// 世界列表
        /// </summary>
        private static readonly List<WorldModule> worldModuleList = new List<WorldModule>();

        /// <summary>
        /// 执行顺序工厂表
        /// </summary>
        private static readonly Dictionary<Type, Func<IBehaviourExecution>> worldExecutionDict =
            new Dictionary<Type, Func<IBehaviourExecution>>();

        /// <summary>
        /// 默认世界
        /// </summary>
        public static WorldModule defaultWorldModule { get; private set; }

        /// <summary>
        /// 注册执行顺序
        /// </summary>
        public static void RegisterBehaviourExecution<TWorld>(Func<IBehaviourExecution> factory)
            where TWorld : WorldModule
        {
            worldExecutionDict[typeof(TWorld)] = factory;
        }

        /// <summary>
        /// 创建世界
        /// </summary>
        public static void CreateWorld<T>() where T : WorldModule, new()
        {
            T world = new T();
            defaultWorldModule = world;

            TypeManager.InitWolrdAssemblies(world, GetBehaviourExecution(world));
            world.OnCreate();
            worldModuleList.Add(world);
        }

        /// <summary>
        /// 获取世界
        /// </summary>
        public static WorldModule GetWorldModule<T>() where T : WorldModule, new()
        {
            foreach (WorldModule module in worldModuleList)
            {
                if (module.GetType() == typeof(T))
                    return module;
            }

            DmvcLog.LogError($"WorldModule {typeof(T).Name} not found");
            return null;
        }

        /// <summary>
        /// 获取执行顺序
        /// </summary>
        public static IBehaviourExecution GetBehaviourExecution(WorldModule world)
        {
            if (worldExecutionDict.TryGetValue(world.GetType(), out Func<IBehaviourExecution> factory))
                return factory();

            return null;
        }

        /// <summary>
        /// 销毁世界
        /// </summary>
        public static void DestroyWorld<T>(object pars = null) where T : WorldModule
        {
            foreach (WorldModule module in worldModuleList)
            {
                if (defaultWorldModule.GetType().Name == module.GetType().Name)
                {
                    module.DestroyWorld(typeof(T).Namespace, pars);
                    worldModuleList.Remove(module);
                    break;
                }
            }
        }
    }
}

using UnityEngine;

namespace MiMieDMVC.Unity
{
    /// <summary>
    /// Unity 日志桥接
    /// </summary>
    public static class DmvcUnityBootstrap
    {
        /// <summary>
        /// 注入 Unity 日志
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Init()
        {
            DmvcLog.LogError = Debug.LogError;
        }
    }
}

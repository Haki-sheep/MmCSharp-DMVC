using System;

namespace MiMieDMVC
{
    /// <summary>
    /// 类型排序单元
    /// </summary>
    public class TypeOrder
    {
        /// <summary>
        /// 排序索引
        /// </summary>
        public readonly int order;

        /// <summary>
        /// 目标类型
        /// </summary>
        public readonly Type type;

        /// <summary>
        /// 构造
        /// </summary>
        public TypeOrder(int order, Type type)
        {
            this.order = order;
            this.type = type;
        }
    }
}

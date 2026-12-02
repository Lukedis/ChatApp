
using System.Linq.Expressions;
using System.Reflection;

namespace Chat_App
{
    
    public static class ExpressionHelper
    {
        /// <summary>
        ///  获取一个属性表达式所代表的当前值--Expression的扩展方法
        /// </summary>
        /// <typeparam name="T">属性类型</typeparam>
        /// <param name="lamba">传入一个 Lambda 表达式，例如：() => this.MyProperty</param>
        /// <returns></returns>
        public static T GetPropertyValue<T>(this Expression<Func<T>> lamba)
        {
            // 将表达式编译成可执行的委托， 执行委托（Invoke）来获取属性当前的值
            return lamba.Compile().Invoke();
        }
        //例子
        /*  public class Person
            {
                public string Name { get; set; } = "Jack";
            }

            var p = new Person();

             使用扩展方法读取属性值
            string value = (() => p.Name).GetPropertyValue();  // 返回 "Jack"
            Console.WriteLine(value);
        */

        /// <summary>
        /// 根据表达式树（比如 () => this.MyProperty）自动给该属性设置新值
        /// 作用：(() => this.UserName).SetPropertyValue("Jack");
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="lamba"></param>
        /// <param name="value"></param>
        public static void SetPropertyValue<T>(this Expression<Func<T>> lamba, T value)
        {
            // 获取表达式的主体部分（例如 () => this.Name 中的 this.Name）
            var expression = (lamba as LambdaExpression).Body as MemberExpression;

            // 获取这个成员对应的属性信息（反射 PropertyInfo）
            var propertyInfo = (PropertyInfo)expression.Member;

            // 编译 Lambda 表达式并执行
            var target = Expression.Lambda(expression.Expression).Compile().DynamicInvoke();

            // 用反射给属性赋值
            propertyInfo.SetValue(target, value);
        }

        
    }
}

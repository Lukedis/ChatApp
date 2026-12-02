

using System.ComponentModel;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;


namespace Chat_App
{
    public class BaseViewModel : INotifyPropertyChanged
    {
        // 属性发生变化的事件
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        ///  当属性发生改变通知UI就行更新
        /// </summary>
        /// <param name="propertyname">更改的属性名</param>
        /// <param name="[CallerMemberName]">编译时自动填充调用此方法的属性名</param>
        public void OnPropertyChanged([CallerMemberName] string? propertyname = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyname));
        }

        /// <summary>
        /// 用于防止命令（Command）重复执行
        /// 如果标志为 true（表示命令正在执行），则不执行新的操作
        /// 如果标志为 false（表示当前没有任务在执行），则执行传入的异步操作。
        /// 操作执行完后，会自动将标志重置为 false。
        /// </summary>
        /// <param name="updatingFlag">布尔属性标志，用于定义命令是否正在运行</param>
        /// <param name="action">如果命令尚未运行，则执行此操作</param>
        /// <returns></returns>
        protected async Task RuncommandAsync(Expression<Func<bool>> updatingFlag, Func<Task> action)
        {
            //根据传入的表达式，获取对应属性的值
            //如果为true直接返回
            //如果为false继续执行
            if (updatingFlag.GetPropertyValue()) return;

            //设置表达式的值为true
            updatingFlag.SetPropertyValue(true);

            try
            {
                //执行委托
               await action();
            }
            finally
            {
                //等待委托执行完，设置LoginIsRuning为false
                updatingFlag.SetPropertyValue(false);
            }
        }
    }
}

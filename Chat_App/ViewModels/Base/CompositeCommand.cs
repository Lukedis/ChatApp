
using System.Windows.Input;

namespace Chat_App
{
    /// <summary>
    /// 多命令
    /// </summary>
    public class CompositeCommand : ICommand
    {
        #region private Memebers

        /// <summary>
        /// 命令列表
        /// </summary>
        private readonly List<ICommand> _commands = new List<ICommand>();

        #endregion

        #region Public Method

        /// <summary>
        /// 添加命令
        /// </summary>
        /// <param name="command"></param>
        public void AddCommand(ICommand command)
        {
            _commands.Add(command);
        }

        #endregion

        #region Event Methods

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        #endregion

        #region Command Methods

        /// <summary>
        ///  能否执行命令
        /// </summary>
        /// <param name="parameter"></param>
        /// <returns></returns>
        public bool CanExecute(object? parameter)
        {
            return _commands.All(cmd => cmd?.CanExecute(parameter) != false);
        }

        /// <summary>
        ///  执行命令
        /// </summary>
        /// <param name="parameter"></param>
        public void Execute(object? parameter)
        {
            foreach (var command in _commands)
            {
                command?.Execute(parameter);
            }
        } 

        #endregion
    }
}

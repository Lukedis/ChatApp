
using System.Windows.Input;

namespace Chat_App
{
    /// <summary>
    /// 带参数的中继命令
    /// </summary>
    public class RelayParameterizedCommand : ICommand
    {
        #region Private Members

        private Action<object> mAction;

        #endregion

        #region Constructor
        public RelayParameterizedCommand(Action<object> action)
        {
            mAction = action;
        }

        #endregion

        #region Public Event

        public event EventHandler? CanExecuteChanged = (sender, e) => { };

        #endregion
        
        #region Public Event Methods
        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            mAction(parameter);
        } 

        #endregion
    }
}

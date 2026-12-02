
using System.Windows.Input;

namespace Chat_App
{
    public class RelayCommand : ICommand
    {
        #region Private Members

        private Action _Action;

        #endregion

        #region Constructor
        public RelayCommand(Action action)
        {
            _Action = action;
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
            _Action();
        } 

        #endregion
    }
}

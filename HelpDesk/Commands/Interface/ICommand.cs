

namespace HelpDesk.Commands.Interface
{
    interface ICommand<T>
    {
        void Execute(T entity);
    }
}

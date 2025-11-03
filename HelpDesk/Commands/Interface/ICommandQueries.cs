using System.Collections.Generic;

namespace HelpDesk.Commands.Interface
{
    public interface ICommandQueries<T>
    {
        T Execute();

    }
}
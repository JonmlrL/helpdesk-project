using System.Data;

namespace HelpDesk.Services.Database.Interface
{

    public interface IDatabase
    {
        void CloseConnection();

        DataSet select(string command, string tabla);

        void insert(string command);

        void update(string command);

        void delete(string command);
    }

}
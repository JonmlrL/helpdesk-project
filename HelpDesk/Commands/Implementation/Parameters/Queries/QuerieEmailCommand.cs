using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities.Auxiliar;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.Commands.Implementation.Parameters.Queries
{
    public class QuerieEmailCommand : ICommandQueries<ParametrosEntity>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly string _field;

        public QuerieEmailCommand(IDatabase database, string field)
        {
            _field = field;
            _database = database;
        }


        ParametrosEntity ICommandQueries<ParametrosEntity>.Execute()
        {
            try
            {
                command = "select * from parametro where idSistema = 2 and nombre = '"+ _field + "'";
                var result = _database.select(command, "parametro");

                return ParameterMapper.TableToList(result);
            }
            catch(Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}
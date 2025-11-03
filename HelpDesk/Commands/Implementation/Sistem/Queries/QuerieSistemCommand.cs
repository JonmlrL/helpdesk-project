using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;

namespace HelpDesk.Commands.Implementation.Sistem.Queries
{
    public class QuerieSistemCommand : ICommandQueries<List<SistemaEntity>>
    {
        private IDatabase _database;
        private string command = string.Empty;

        public QuerieSistemCommand(IDatabase database)
        {
            _database = database;
        }


        List<SistemaEntity> ICommandQueries<List<SistemaEntity>>.Execute()
        {
            try
            {
                command = "select * from sistema";
                var result = _database.select(command, "sistema");

                return SistemMapper.TableToList(result);
            }
            catch(Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}
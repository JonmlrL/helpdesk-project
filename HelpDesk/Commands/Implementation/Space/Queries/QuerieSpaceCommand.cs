using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;

namespace HelpDesk.Commands.Implementation.Space.Queries
{
    public class QuerieSpaceCommand : ICommandQueries<List<EspacioEntity>>
    {
        private IDatabase _database;
        private string command = string.Empty;

        public QuerieSpaceCommand(IDatabase database)
        {
            _database = database;
        }


        List<EspacioEntity> ICommandQueries<List<EspacioEntity>>.Execute()
        {
            try
            {
                command = "select * from ESPACIO";
                var result = _database.select(command, "ESPACIO");

                return SpaceMapper.TableToList(result);
            }
            catch(Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}
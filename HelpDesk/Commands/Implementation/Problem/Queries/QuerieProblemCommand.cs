using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;

namespace HelpDesk.Commands.Implementation.Problem.Queries
{
    public class QuerieProblemCommand : ICommandQueries<List<ProblemaFrecuenteEntity>>
    {
        private IDatabase _database;
        private string command = string.Empty;

        public QuerieProblemCommand(IDatabase database)
        {
            _database = database;
        }


        List<ProblemaFrecuenteEntity> ICommandQueries<List<ProblemaFrecuenteEntity>>.Execute()
        {
            try
            {
                command = "select * from PROBLEMAFRECUENTE";
                var result = _database.select(command, "PROBLEMAFRECUENTE");

                return ProblemMapper.TableToList(result);
            }
            catch(Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}
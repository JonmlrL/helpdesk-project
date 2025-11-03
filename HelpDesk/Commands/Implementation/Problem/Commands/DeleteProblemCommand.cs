using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.Commands.Implementation.Problem.Commands
{
    public class DeleteProblemCommand : ICommand<ProblemaFrecuenteEntity>
    {
        private IDatabase _database;
        private string command = string.Empty;
        private ProblemLogic problemLogic;

        public DeleteProblemCommand(IDatabase database)
        {
            _database = database;
            problemLogic = new ProblemLogic(_database);
        }

        public void Execute(ProblemaFrecuenteEntity entity)
        {
            try
            {
                var cod = problemLogic.GetCod(entity);

                command = "delete from PROBLEMAFRECUENTE where id = "+ cod + "";
                _database.delete(command);

            }
            catch (CustomException ex)
            {
                throw new CustomException(ex._errorMessage);
            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}
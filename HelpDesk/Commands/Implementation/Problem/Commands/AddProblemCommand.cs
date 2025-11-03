using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.Commands.Implementation.Problem.Commands
{
    public class AddProblemCommand : ICommand<ProblemaFrecuenteEntity>
    {
        private IDatabase _database;
        private string command = string.Empty;

        public AddProblemCommand(IDatabase database)
        {
            _database = database;
        }

        public void Execute(ProblemaFrecuenteEntity entity)
        {
            try
            {
                command = "insert into PROBLEMAFRECUENTE(Nombre,Descripcion,Solucion) " +
                "values ('" + entity.Nombre + "', '" + entity.Descripcion + "', '" + entity.Solucion + "')";
                _database.insert(command);

            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}
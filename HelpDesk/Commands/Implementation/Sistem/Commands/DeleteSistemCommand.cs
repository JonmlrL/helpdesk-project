using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.Commands.Implementation.Sistem.Commands
{
    public class DeleteSistemCommand : ICommand<SistemaEntity>
    {
        private IDatabase _database;
        private string command = string.Empty;
        private SistemLogic sistemLogic;

        public DeleteSistemCommand(IDatabase database)
        {
            _database = database;
            sistemLogic = new SistemLogic(_database);
        }

        public void Execute(SistemaEntity entity)
        {
            try
            {
                sistemLogic.ValidateEliminar(entity);

                command = "delete from sistema where id = '"+ entity.Id + "'";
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
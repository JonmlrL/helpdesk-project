using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.Commands.Implementation.Problem.Commands
{
    public class AddSpaceCommand : ICommand<EspacioEntity>
    {
        private IDatabase _database;
        private string command = string.Empty;
        private readonly SpaceLogic spaceLogic;

        public AddSpaceCommand(IDatabase database)
        {
            _database = database;
            spaceLogic = new SpaceLogic(database);
        }

        public void Execute(EspacioEntity entity)
        {
            try
            {
                spaceLogic.ValidateAdd(entity);

                command = "insert into ESPACIO(Nombre,Empresa) " +
                "values ('" + entity.Nombre + "', " + (int)entity.Empresa + ")";
                _database.insert(command);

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
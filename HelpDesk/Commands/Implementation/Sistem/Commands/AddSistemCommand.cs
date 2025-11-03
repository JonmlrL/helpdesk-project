using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.Commands.Implementation.Sistem.Commands
{
    public class AddSistemCommand : ICommand<SistemaEntity>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;

        public AddSistemCommand(IDatabase database)
        {
            _database = database;
        }

        public void Execute(SistemaEntity entity)
        {
            try
            {
                command = "insert into sistema(Descripcion) values ('" + entity.Descripcion + "')";
                _database.insert(command);

            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}
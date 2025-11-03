using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.Commands.Implementation.Stock.Commands
{
    public class UpdateStockCommand : ICommand<InventarioEntity>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly string _operation;

        public UpdateStockCommand(IDatabase database, string operation)
        {
            _database = database;
            _operation = operation;
        }

        public void Execute(InventarioEntity entity)
        {
            try
            {
                command = "update inventario" +
                    " set Cant = Cant "+ _operation + " "+ entity.Cantidad + ", FechaUpdate = CURRENT_TIMESTAMP " +
                    "where idEquipo = " + entity.Equipo.Id;
                _database.update(command);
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
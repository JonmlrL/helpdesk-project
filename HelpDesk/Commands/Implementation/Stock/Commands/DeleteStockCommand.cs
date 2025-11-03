using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.Commands.Implementation.Stock.Commands
{
    public class DeleteStockCommand : ICommand<InventarioEntity>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly StockLogic stockLogic;

        public DeleteStockCommand(IDatabase database)
        {
            _database = database;
            stockLogic = new StockLogic(_database);
        }

        public void Execute(InventarioEntity entity)
        {
            try
            {
                var cod = stockLogic.GetCod(entity);

                command = "delete from inventario where idEquipo = '"+ cod + "'";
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
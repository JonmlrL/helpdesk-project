using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.Commands.Implementation.Stock.Commands
{
    public class AddStockCommand : ICommand<InventarioEntity>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly StockLogic stockLogic;

        public AddStockCommand(IDatabase database)
        {
            _database = database;
            stockLogic = new StockLogic(_database);
        }

        public void Execute(InventarioEntity entity)
        {
            try
            {
                stockLogic.ValidateAdd(entity);

                command = "insert into inventario(IdEquipo, Cant,Username, FechaUpdate) " +
                    "values ('" + entity.Equipo.Id + "', "+entity.Cantidad+", '"+entity.Username+ "', CURRENT_TIMESTAMP)";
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
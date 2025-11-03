using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Implementation.Stock.Commands;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.Commands.Implementation.DeviceType.Commands
{
    public class AddDeviceTypeCommand : ICommand<TipoEquipoEntity>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly ICommand<InventarioEntity> commandStock;
        private readonly DeviceTypeLogic deviceTypeLogic;

        public AddDeviceTypeCommand(IDatabase database)
        {
            _database = database;
            commandStock = new AddStockCommand(_database);
            deviceTypeLogic = new DeviceTypeLogic(_database);
        }

        public void Execute(TipoEquipoEntity entity)
        {
            try
            {

                deviceTypeLogic.ValidateAdd(entity);

                command = "insert into tipoequipo(Nombre,Marca) " +
                "values ('" + entity.Nombre + "', '" + entity.Marca + "')";
                _database.insert(command);

                var cod = deviceTypeLogic.GetCod(entity);

                var entityStock = StockMapper.TextToEntity(0, "victor.lara", cod);

                commandStock.Execute(entityStock);

            }
            catch(CustomException ex)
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
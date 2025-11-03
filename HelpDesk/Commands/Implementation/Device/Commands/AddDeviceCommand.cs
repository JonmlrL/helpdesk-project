using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Implementation.Stock.Commands;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.Commands.Implementation.Device.Commands
{
    public class AddDeviceCommand : ICommand<EquipoEntity>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly DeviceTypeLogic deviceTypeLogic;
        private readonly DeviceLogic deviceLogic;
        private readonly ICommand<InventarioEntity> commandStock;

        public AddDeviceCommand(IDatabase database)
        {
            _database = database;
            deviceTypeLogic = new DeviceTypeLogic(_database);
            deviceLogic = new DeviceLogic(_database);
        }

        public void Execute(EquipoEntity entity)
        {
            try
            {
                var cod = deviceTypeLogic.GetCod(entity.TipoEquipo);

                deviceLogic.ValidateAdd(entity);

                command = "insert into equipo(TIPOEQUIPO, serial, Comentarios, Estado, Modelo, UsernameCreador) " +
                    "values (" + cod + ", '"+entity.Serial+"','"+entity.Comentarios+ "', "+(int)entity.Estatus+", '"+entity.Modelo+"', '"+ entity.User.Username + "')";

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
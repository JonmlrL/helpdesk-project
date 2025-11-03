using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HelpDesk.Commands.Implementation.DeviceType.Commands
{
    public class UpdateDeviceTypeCommand : ICommand<TipoEquipoEntity>
    {
        private IDatabase _database;
        private string command = string.Empty;
        private DeviceTypeLogic deviceLogic;

        public UpdateDeviceTypeCommand(IDatabase database)
        {
            _database = database;
            deviceLogic = new DeviceTypeLogic(_database);
        }

        public void Execute(TipoEquipoEntity entity)
        {
            try
            {
                command = "update TipoEquipo set Nombre = '" + entity.Nombre + "', Marca = '" + entity.Marca + "' where id = " + entity.Id;
                _database.update(command);
            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}
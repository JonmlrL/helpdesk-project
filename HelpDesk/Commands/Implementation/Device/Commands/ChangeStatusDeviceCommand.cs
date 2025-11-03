using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Implementation.Stock.Commands;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Enums;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.Commands.Implementation.Device.Commands
{
    public class ChangeStatusDeviceCommand : ICommand<EquipoEntity>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly DeviceLogic deviceLogic;

        public ChangeStatusDeviceCommand(IDatabase database)
        {
            _database = database;
            deviceLogic = new DeviceLogic(_database);
        }

        public void Execute(EquipoEntity entity)
        {
            try
            {
                deviceLogic.ValidateChangeEstatus(entity);

                command = "update equipo set Estado = " + (int)entity.Estatus + " where Serial = '" + entity.Serial +"'";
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
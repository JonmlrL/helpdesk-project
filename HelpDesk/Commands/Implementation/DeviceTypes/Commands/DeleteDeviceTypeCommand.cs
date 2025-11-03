using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Enums;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.Commands.Implementation.DeviceType.Commands
{
    public class DeleteDeviceTypeCommand : ICommand<TipoEquipoEntity>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly DeviceTypeLogic deviceLogic;

        public DeleteDeviceTypeCommand(IDatabase database)
        {
            _database = database;
            deviceLogic = new DeviceTypeLogic(_database);
        }

        public void Execute(TipoEquipoEntity entity)
        {
            try
            {
                deviceLogic.ValidateEliminar(entity);

                command = "update tipoequipo set estado = "+(int)Estatus.Inactivo+" where id = '"+ entity.Id + "'";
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
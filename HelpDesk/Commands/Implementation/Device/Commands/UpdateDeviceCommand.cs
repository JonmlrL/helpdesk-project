using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.Commands.Implementation.Device.Commands
{
    public class UpdateDeviceCommand : ICommand<EquipoEntity>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly DeviceTypeLogic deviceLogic;

        public UpdateDeviceCommand(IDatabase database)
        {
            _database = database;
            deviceLogic = new DeviceTypeLogic(_database);
        }

        public void Execute(EquipoEntity entity)
        {
            try
            {
                var cod = deviceLogic.GetCod(entity.TipoEquipo);

                command = "update equipo" +
                    " set TipoEquipo = " + cod + ", Comentarios = '"+entity.Comentarios+"', Modelo = '"+entity.Modelo+"'" +
                    " where Serial = '" + entity.Serial +"'";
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
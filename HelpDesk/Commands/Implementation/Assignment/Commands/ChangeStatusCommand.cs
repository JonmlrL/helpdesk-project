using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Implementation.Device.Commands;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Enums;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HelpDesk.Commands.Implementation.Request.Commands
{
    public class ChangeStatusCommand : ICommand<AsignacionEntity>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly ICommand<EquipoEntity> commandEquipo;
        public ChangeStatusCommand(IDatabase database)
        {
            _database = database;
            commandEquipo = new ChangeStatusDeviceCommand(database);
        }

        public void Execute(AsignacionEntity entity)
        {
            try
            {
                command = "update asignacion set estatus = " + (int)Estatus.Inactivo + ", FechaFin = CURRENT_TIMESTAMP where id = "+entity.Id +" ";
                _database.update(command);

                entity.Equipo.Estatus = EstatusEquipo.Disponible;
                commandEquipo.Execute(entity.Equipo);

            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}
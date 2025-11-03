using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Implementation.Device.Commands;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Enums;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.Commands.Implementation.Assignment.Commands
{
    public class AddAssignmentCommand : ICommand<SolicitudEquipoEntity>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly ICommand<SolicitudEquipoEntity> commandRequest;

        public AddAssignmentCommand(IDatabase database)
        {
            _database = database;
            commandRequest = new SendAssignmentMailCommand(database);
        }

        public void Execute(SolicitudEquipoEntity entity)
        {
            try
            {
                var serial = entity.Asignacion.Equipo.Serial.Split(',');

                command = "insert into asignacion(FechaAsig,Tipo,Estatus,Username,Serial,IdSolicitud) " +
               "values (CURRENT_TIMESTAMP, " + (int)entity.Asignacion.Tipo + ", " +
                (int)entity.Asignacion.Estatus + ", '" + entity.Asignacion.User.Username + "', '" + serial[0] + "', " + entity.Id + ")";
                _database.insert(command);

                command = "update equipo set Estado = " + (int)EstatusEquipo.Asignado + " where Serial = '" + serial[0] + "'";
                _database.update(command);


                command = "update solicitud set Estado = " + (int)EstatusSolicitud.Finalizado + " where Id = " + entity.Id + "";
                _database.update(command);

                commandRequest.Execute(entity);
            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}
using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Implementation.Request.Commands;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Enums;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;

namespace HelpDesk.Commands.Implementation.Activity.Commands
{
    public class ChangeStatusActivityCommand : ICommand<ActividadEntity>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly string _fecha;
        private readonly Dictionary<Estatus, Estatus> busquedas = new Dictionary<Estatus, Estatus>()
        {
            {Estatus.Activo, Estatus.Inactivo},
            {Estatus.Inactivo, Estatus.Activo}
        };

        public ChangeStatusActivityCommand(IDatabase database, string fecha)
        {
            _database = database;
            _fecha = fecha;
        }

        public void Execute(ActividadEntity entity)
        {
            try
            {
                if (busquedas.TryGetValue(entity.Estatus, out Estatus status))
                {
                    command = "update actividad set estado = " + (int)status + ", fechaculminacion = CURRENT_TIMESTAMP " +
                        "where CONVERT(VARCHAR(10), fecha, 23) <= replace(convert(varchar,'" + _fecha + "',101),'/','-') " +
                        "and nombre = '"+entity.Nombre+"' and Username = '"+entity.Usuario.Username+"'";
                    _database.update(command);

                    command = "select * from actividad where Estado = "+(int)Estatus.Activo+" " +
                        "and SolicitudSistemaFisico = " + entity.Solicitud.Id;

                    var result = _database.select(command, "actividad");

                    if (result.Tables[0].Rows.Count == 0)
                    {
                        var entityRequest = new SolicitudSistemaEntity() { Id = entity.Solicitud.Id };

                        ICommand<SolicitudSistemaEntity> commandRequest = new ChangeStatusRequestCommand(_database, EstatusSolicitud.Finalizado);

                        commandRequest.Execute(entityRequest);
                    }
                }
            
            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}
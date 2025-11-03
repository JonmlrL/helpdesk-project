using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Implementation.Parameters.Queries;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Entities.Auxiliar;
using HelpDesk.Enums;
using HelpDesk.Services.Database.Interface;
using HelpDesk.Services.Email;
using System;

namespace HelpDesk.Commands.Implementation.Request.Commands
{
    public class CloseRequestCommand : ICommand<SolicitudSistemaEntity>
    {
        private IDatabase _database;
        private string command = string.Empty;
        private readonly Hotmail hotmail;
        private readonly ICommandQueries<ParametrosEntity> querie;

        public CloseRequestCommand(IDatabase database)
        {
            _database = database;
            hotmail = new Hotmail(database);
            querie = new QuerieEmailCommand(database, "Cuenta Correo");
        }

        public void Execute(SolicitudSistemaEntity entity)
        {
            try
            {
                command = "update Solicitud " +
                    "set estado = " + (int)EstatusSolicitud.Cerrado + ", FechaFin = CURRENT_TIMESTAMP, " +
                    "Calificacion = "+ entity.Calificacion + 
                    " where id = "+entity.Id +" ";
                _database.update(command);

                var correoCuenta = querie.Execute();

                var message = "Su solicitud ha sido asctualizada a el estatus de " + EstatusSolicitud.Revisión +
                    " debido a " + entity.Comentarios;
                var subject = "Actualización en estatus de su solicitud Nº" + entity.Id;

                hotmail.SendMail(correoCuenta.Valor, message, subject);
            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}
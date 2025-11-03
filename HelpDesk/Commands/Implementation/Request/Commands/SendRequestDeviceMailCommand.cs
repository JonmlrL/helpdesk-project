using HelpDesk.Commands.Implementation.Parameters.Queries;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Entities.Auxiliar;
using HelpDesk.Services.Database.Interface;
using HelpDesk.Services.Email;
using System;

namespace HelpDesk.Commands.Implementation.Request.Commands
{
    public class SendRequestDeviceMailCommand : ICommand<SolicitudEntity>
    {
        private readonly Hotmail hotmail;
        private readonly ICommandQueries<ParametrosEntity> command;

        public SendRequestDeviceMailCommand(IDatabase database)
        {
            hotmail = new Hotmail(database);
            command = new QuerieEmailCommand(database, "Cuenta Correo");
        }

        public void Execute(SolicitudEntity entity)
        {
            try
            {
                var correoCuenta = command.Execute();

                var message = "Ha sido añadida una nueva solicitud la cual notifica '"+ entity.Titulo +
                    "'. Para más información diríjase a la aplicación Helpdesk al módulo de Solicitudes para poder dar solución al caso.";
                var subject = "Nueva Solicitud";

                hotmail.SendMail(correoCuenta.Valor, message, subject);
            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error al enviar el correo, pero la solcitud ha sido registrada");
            }
        }
    }
}
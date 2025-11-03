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
    public class SendRequestSistemMailCommand : ICommand<SolicitudSistemaEntity>
    {
        private readonly Hotmail hotmail;
        private readonly ICommandQueries<ParametrosEntity> command;

        public SendRequestSistemMailCommand(IDatabase database)
        {
            hotmail = new Hotmail(database);
            command = new QuerieEmailCommand(database, "Cuenta Correo");
        }

        public void Execute(SolicitudSistemaEntity entity)
        {
            try
            {
                var correoCuenta = command.Execute();

                var message = "Ha sido añadida una nueva solicitud de tipo " + entity.Tipo + " la cual notifica '"+ entity.Titulo +
                    "' sobre el sistema "+ entity.Sistema.Descripcion+"para más información diríjase a la aplicación Helpdesk " +
                    "al módulo de Solicitudes para poder dar solución al caso.";
                var subject = "Nueva Solicitud sobre el sistema "+ entity.Sistema.Descripcion;

                hotmail.SendMail(correoCuenta.Valor, message, subject);
            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error al enviar el correo, pero la solcitud ha sido registrada");
            }
        }
    }
}
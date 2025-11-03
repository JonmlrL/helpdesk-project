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
    public class SendDeclineRequestMailCommand : ICommand<SolicitudEquipoEntity>
    {
        private readonly Hotmail hotmail;
        private readonly ICommandQueries<ParametrosEntity> command;

        public SendDeclineRequestMailCommand(IDatabase database)
        {
            hotmail = new Hotmail(database);
            command = new QuerieEmailCommand(database, "Cuenta Correo");
        }

        public void Execute(SolicitudEquipoEntity entity)
        {
            try
            {
                var correoCuenta = command.Execute();

                var message = "Su solicitud ha sido asctualizada a el estatus de " + entity.Estatus + " debido a "+ entity.Comentarios;
                var subject = "Actualización en estatus de su solicitud Nº"+ entity.Id;

                hotmail.SendMail(entity.Asignacion.User.Username + "@vivax.com.ve", message, subject);
            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error al enviar el correo, pero la solcitud ha sido registrada");
            }
        }
    }
}
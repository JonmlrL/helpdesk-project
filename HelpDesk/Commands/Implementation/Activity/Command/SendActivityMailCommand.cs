using HelpDesk.Commands.Implementation.Parameters.Queries;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Entities.Auxiliar;
using HelpDesk.Services.Database.Interface;
using HelpDesk.Services.Email;
using System;

namespace HelpDesk.Commands.Implementation.Activity.Commands
{
    public class SendActivityMailCommand : ICommand<ActividadEntity>
    {
        private readonly Hotmail hotmail;

        public SendActivityMailCommand(IDatabase database)
        {
            hotmail = new Hotmail(database);
        }

        public void Execute(ActividadEntity entity)
        {
            try
            {
                var messageResponsable = "Se le ha sido asignada una actividad en la solicitud Nº" + entity.Solicitud.Id + " " +
                    "la cual fue realizada el día "+ entity.Fecha + " sobre "+ entity.Nombre+ " con un tiempo estimado de "
                    + entity.TiempoCulminacion + " horas. Para más información diríjase diríjase a la aplicación Helpdesk en el módulo de Solicitudes \n" +
                    "Muchas gracias, Gerencia de Tecnología.";
                var subject = "Nueva Actividad Asignada";

                hotmail.SendMail(entity.Usuario.Username + "@vivax.com.ve", messageResponsable, subject);

                var message = "Ha sido asignada una actividad a "+ entity.Usuario.Username + " en su solicitud Nº" + entity.Solicitud.Id + " " +
                    "la cual fue realizada el día " + entity.Fecha + " sobre " + entity.Nombre + " con un tiempo estimado de "
                    + entity.TiempoCulminacion + " horas. Para más información diríjase diríjase a la aplicación Helpdesk en el módulo de Solicitudes \n" +
                    "Muchas gracias, Gerencia de Tecnología.";

                hotmail.SendMail(entity.Solicitud.Usuario.Username + "@vivax.com.ve", message, subject);
            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error al enviar el correo, pero la solcitud ha sido registrada");
            }
        }
    }
}
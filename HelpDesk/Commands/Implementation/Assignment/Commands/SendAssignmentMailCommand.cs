using HelpDesk.Commands.Implementation.Parameters.Queries;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Entities.Auxiliar;
using HelpDesk.Services.Database.Interface;
using HelpDesk.Services.Email;
using System;

namespace HelpDesk.Commands.Implementation.Assignment.Commands
{
    public class SendAssignmentMailCommand : ICommand<SolicitudEquipoEntity>
    {
        private readonly Hotmail hotmail;

        public SendAssignmentMailCommand(IDatabase database)
        {
            hotmail = new Hotmail(database);
        }

        public void Execute(SolicitudEquipoEntity entity)
        {
            try
            {
                var message = "Se le ha sido asignado el equipo con el serial " + entity.Asignacion.Equipo.Serial + 
                    " el cual fue solicitado el día " +  entity.FechaSolicitud.ToShortDateString() + " por " + entity.Usuario.Username + " dando " +
                    "respuesta a la solicitud " + entity.Id  + ".\n Esperamos que haya cumplido con los requerimientos específicados, lo invitamos" +
                    " a finalizar la solicitud indicando si necesita ser verificada o ser cerrada, en dicho caso por favor haga click " +
                    "en el link que se le muestra a continuación para culminar el proceso y dar su calificación al soporte ofrecido.\n" +
                    "Muchas gracias, Gerencia de Tecnología.";
                var subject = "Nueva Asignación de Equipo";

                hotmail.SendMail(entity.Asignacion.User.Username + "@vivax.com.ve", message, subject);
            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error al enviar el correo, pero la solcitud ha sido registrada");
            }
        }
    }
}
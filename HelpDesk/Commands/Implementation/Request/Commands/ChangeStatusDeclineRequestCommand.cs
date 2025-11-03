using HelpDesk.BussinessLogic;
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
    public class ChangeStatusDeclineRequestCommand : ICommand<SolicitudEquipoEntity>
    {
        private IDatabase _database;
        private string command = string.Empty;
        private readonly EstatusSolicitud _estatus;
        private readonly ICommand<SolicitudEquipoEntity> commandMail;

        public ChangeStatusDeclineRequestCommand(IDatabase database, EstatusSolicitud estatus)
        {
            _database = database;
            _estatus = estatus;
            commandMail = new SendDeclineRequestMailCommand(database);
        }

        public void Execute(SolicitudEquipoEntity entity)
        {
            try
            {
                command = "update Solicitud set estado = " + (int)_estatus + ", FechaFin = CURRENT_TIMESTAMP where id = " + entity.Id +" ";
                _database.update(command);

                entity.Estatus = _estatus;

                commandMail.Execute(entity);
            }
            catch(CustomException ex)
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
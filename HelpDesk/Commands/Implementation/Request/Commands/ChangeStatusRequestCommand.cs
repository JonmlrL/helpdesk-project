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
    public class ChangeStatusRequestCommand : ICommand<SolicitudSistemaEntity>
    {
        private IDatabase _database;
        private string command = string.Empty;
        private readonly EstatusSolicitud _estatus;

        public ChangeStatusRequestCommand(IDatabase database, EstatusSolicitud estatus)
        {
            _database = database;
            _estatus = estatus;
        }

        public void Execute(SolicitudSistemaEntity entity)
        {
            try
            {
                command = "update Solicitud set estado = " + (int)_estatus + " where id = "+entity.Id +" ";
                _database.update(command);
            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}
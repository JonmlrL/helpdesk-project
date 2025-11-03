using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Enums;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;

namespace HelpDesk.Commands.Implementation.Request.Queries
{
    public class QuerieRequestEspecificUserCommand : ICommandQueries<List<SolicitudSistemaEntity>>
    {
        private IDatabase _database;
        private string command = string.Empty;
        public readonly EstatusSolicitud _field;
        public readonly string _person;

        public QuerieRequestEspecificUserCommand(IDatabase database , EstatusSolicitud filed, string person)
        {
            _database = database;
            _field = filed;
            _person = person;
        }


        List<SolicitudSistemaEntity> ICommandQueries<List<SolicitudSistemaEntity>>.Execute()
        {
            try
            {

                command = "select * from " +
                    "(select so.Comentarios, so.Detalle, so.FechaSolicitud, so.Estado, so.Id, so.Titulo, u.CodEmpleado, u.Username, soSF.IdSistema " +
                    "from solicitud so, usuario u, SOLICITUDSISTEMA_FISICO soSF where so.Username = u.Username  " +
                    "and Estado = " + (int)_field + " and soSF.IdSolicitud = so.Id "+ _person + ") " +
                    "as consulta left join sistema s on consulta.IdSistema = s.Id";

                var result = _database.select(command, "solicitud");

                return RequestMapper.TableToList(result);
            }
            catch (CustomException ex)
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
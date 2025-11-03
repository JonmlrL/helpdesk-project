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
    public class QuerieRequestAssignmentEspecificUserCommand : ICommandQueries<List<SolicitudEquipoEntity>>
    {
        private IDatabase _database;
        private string command = string.Empty;
        public readonly EstatusSolicitud _field;
        public readonly string _person;

        public QuerieRequestAssignmentEspecificUserCommand(IDatabase database , EstatusSolicitud filed, string person)
        {
            _database = database;
            _person = person;
            _field = filed;
        }


        List<SolicitudEquipoEntity> ICommandQueries<List<SolicitudEquipoEntity>>.Execute()
        {
            try
            {
                command = "select so.Comentarios, so.Detalle, so.FechaSolicitud, so.Estado, so.Id, so.Titulo, soSF.Username as UserAsig," +
                    " u.CodEmpleado, u.Username from solicitud so, usuario u, SOLICITUDEQUIPO soSF where so.Username = u.Username  " +
                    "and Estado = " + (int)_field + " and soSF.IdSolicitud = so.Id "+_person;

                var result = _database.select(command, "solicitud");

                return RequestMapper.TableToListDevice(result);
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
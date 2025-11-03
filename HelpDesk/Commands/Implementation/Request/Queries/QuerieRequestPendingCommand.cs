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
    public class QuerieRequestPendingCommand : ICommandQueries<int>
    {
        private IDatabase _database;
        private string command = string.Empty;

        public QuerieRequestPendingCommand(IDatabase database)
        {
            _database = database;
        }


        int ICommandQueries<int>.Execute()
        {
            try
            {
                command = "select * from solicitud s, usuario u where s.Estado <> "+(int)EstatusSolicitud.Finalizado+
                    " and u.Username = s.Username and s.Estado <>  " + (int)EstatusSolicitud.Cerrado
                    + "and s.Estado <> " + (int)EstatusSolicitud.Rechazado;

                var result = _database.select(command, "solicitud");
                var count = RequestMapper.TableToListHardware(result);

                return count.Count;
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
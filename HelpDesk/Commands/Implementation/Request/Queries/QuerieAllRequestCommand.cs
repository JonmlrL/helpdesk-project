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
    public class QuerieAllRequestCommand : ICommandQueries<int>
    {
        private IDatabase _database;
        private string command = string.Empty;
        private readonly EstatusSolicitud _estatus;
        public QuerieAllRequestCommand(IDatabase database)
        {
            _database = database;
        }


        int ICommandQueries<int>.Execute()
        {
            try
            {
                command = "select * from solicitud s, usuario u where u.Username = s.Username ";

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
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;

namespace HelpDesk.Commands.Implementation.DeviceType.Queries
{
    public class QuerieDeviceTypeCommand : ICommandQueries<List<TipoEquipoEntity>>
    {
        private IDatabase _database;
        private string command = string.Empty;

        public QuerieDeviceTypeCommand(IDatabase database)
        {
            _database = database;
        }


        List<TipoEquipoEntity> ICommandQueries<List<TipoEquipoEntity>>.Execute()
        {
            try
            {
                command = "select * from tipoequipo";
                var result = _database.select(command, "tipoequipo");

                return DeviceTypeMapper.TableToList(result);
            }
            catch(Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}
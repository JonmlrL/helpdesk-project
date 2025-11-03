using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;

namespace HelpDesk.Commands.Implementation.Device.Queries
{
    public class QuerieDeviceCommand : ICommandQueries<List<EquipoEntity>>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;

        public QuerieDeviceCommand(IDatabase database)
        {
            _database = database;
        }


        List<EquipoEntity> ICommandQueries<List<EquipoEntity>>.Execute()
        {
            try
            {
                command = "select e.Serial, e.TipoEquipo, e.Comentarios, e.Estado, e.Modelo, t.Marca, t.Id, t.Nombre" +
                    " from tipoequipo t, equipo e left join COMPUTADORA c" +
                    " on e.Serial = c.Serial" +
                    " where c.Serial is null and id = TipoEquipo";
                var result = _database.select(command, "tipoequipo");

                return DeviceMapper.TableToList(result);
            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}
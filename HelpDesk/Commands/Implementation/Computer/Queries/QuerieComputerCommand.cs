using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;

namespace HelpDesk.Commands.Implementation.Computer.Queries
{
    public class QuerieComputerCommand : ICommandQueries<List<ComputadoraEntity>>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;

        public QuerieComputerCommand(IDatabase database)
        {
            _database = database;
        }


        List<ComputadoraEntity> ICommandQueries<List<ComputadoraEntity>>.Execute()
        {
            try
            {
                command = "select * from equipo e, TIPOEQUIPO, Computadora c where Id = TipoEquipo and e.Serial = c.Serial";
                var result = _database.select(command, "equipo");

                return ComputerMapper.TableToList(result);
            }
            catch (Exception ex)
            {
                var hola = ex.Message;
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Enums;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;

namespace HelpDesk.Commands.Implementation.Stock.Queries
{
    public class QuerieStockCommand : ICommandQueries<List<InventarioEntity>>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;

        public QuerieStockCommand(IDatabase database)
        {
            _database = database;
        }


        List<InventarioEntity> ICommandQueries<List<InventarioEntity>>.Execute()
        {
            try
            {
                command = "select count(id) as cant, nombre, marca from TIPOEQUIPO, EQUIPO " +
                    "where Id = TipoEquipo and Estado <> "+(int)EstatusEquipo.Desincorporado+" group by nombre, marca";
                var result = _database.select(command, "TIPOEQUIPO");

                return StockMapper.TableToList(result);
            }
            catch(Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}
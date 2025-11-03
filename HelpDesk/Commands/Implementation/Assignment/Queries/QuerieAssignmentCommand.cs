using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Enums;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;

namespace HelpDesk.Commands.Implementation.Assignment.Queries
{
    public class QuerieAssignmentCommand : ICommandQueries<List<AsignacionEntity>>
    {
        private IDatabase _database;
        private string command = string.Empty;

        public QuerieAssignmentCommand(IDatabase database)
        {
            _database = database;
        }


        List<AsignacionEntity> ICommandQueries<List<AsignacionEntity>>.Execute()
        {
            try
            {

                command = "select a.Id, e.Estado as EstatusEquipo,a.Username, a.Estatus as EstatusAsig, a.Tipo, " +
                    "a.Serial, a.FechaAsig, e.Modelo, Nombre, Marca, a.FechaFin, t.Id as IdTipo " +
                    "from asignacion a join equipo e " +
                    "on a.Serial = e.Serial join TIPOEQUIPO t " +
                    "on e.TipoEquipo = t.Id where a.Estatus = "+ (int)Estatus.Activo;

                var result = _database.select(command, "asignacion");

                return AssignmentMapper.TableToJustList(result);
            }
            catch(Exception ex)
            {
                var hola = ex.Message;
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}
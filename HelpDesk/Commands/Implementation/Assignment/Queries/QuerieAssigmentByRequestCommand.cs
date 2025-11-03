using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;

namespace HelpDesk.Commands.Implementation.Assignment.Commands
{
    public class QuerieAssigmentByRequestCommand : ICommand<List<SolicitudEquipoEntity>>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;

        public QuerieAssigmentByRequestCommand(IDatabase database)
        {
            _database = database;        
        }

        public void Execute(List<SolicitudEquipoEntity> entity)
        {
            try
            {
                foreach (var request in entity)
                {
                    command = "select t.Id as IdTipo, t.Nombre, t.Marca, e.Modelo, e.Serial, a.Estatus as EstadoAsig," +
                        " a.FechaAsig, a.FechaFin, a.Id as IdAsig, a.Tipo as TipoAsig, a.Username, s.Id as Idsoli, " +
                        "s.Comentarios, s.Detalle, s.Titulo, s.FechaSolicitud, e.Estado as EstatusEqui, s.Estado as EstatusSoli" +
                        " from TIPOEQUIPO t join EQUIPO e" +
                        " on Id = TipoEquipo join ASIGNACION a" +
                        " on a.Serial = e.Serial join Solicitud s" +
                        " on a.IdSolicitud = s.Id and s.Id = "+request.Id+"";

                    var result = _database.select(command, "TIPOEQUIPO");

                    if (result.Tables[0].Rows.Count > 0)
                    {
                        var list = AssignmentMapper.TableToList(result);

                        request.Asignacion = list[0];
                    }
                }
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
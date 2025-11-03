using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;

namespace HelpDesk.Commands.Implementation.Activity.Commands
{
    public class QuerieActivityCommand : ICommand<List<SolicitudSistemaEntity>>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;

        public QuerieActivityCommand(IDatabase database)
        {
            _database = database;        
        }

        public void Execute(List<SolicitudSistemaEntity> entity)
        {
            try
            {
                foreach (var request in entity)
                {
                    command = "select * from actividad where SolicitudSistemaFisico = " + request.Id + "";

                    var result = _database.select(command, "actividad");

                    if (result.Tables[0].Rows.Count > 0)
                    {
                        var list = ActivityMapper.TableToList(result);

                        request.Actividades = list;
                    }
                }
            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}
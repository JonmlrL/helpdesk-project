using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;

namespace HelpDesk.Commands.Implementation.Files.Commands
{
    public class AddFileToRequestCommand: ICommand<List<SolicitudEntity>>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;

        public AddFileToRequestCommand(IDatabase database)
        {
            _database = database;        
        }

        public void Execute(List<SolicitudEntity> entity)
        {
            try
            {
                foreach (var request in entity)
                {
                    command = "select * from adjunto where IdSolicitud = " + request.Id + "";

                    var result = _database.select(command, "adjunto");

                    if (result.Tables[0].Rows.Count > 0)
                    {
                        var list = FileMapper.TableToList(result);

                        request.Adjunto = list[0];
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
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HelpDesk.BussinessLogic
{
    public class AssignmentLogic
    {
        private IDatabase _database;
        private string command = string.Empty;
        private readonly RequestLogic requestLogic;

        public AssignmentLogic(IDatabase database)
        {
            _database = database;
            requestLogic = new RequestLogic(_database);
        }

        public int GetCod(SolicitudEntity entity)
        {
            try
            {
                var id = requestLogic.GetCod(entity);

                command = "select * from Asignacion where Idsolicitud = "+ id;
                var result = _database.select(command, "Asignacion");

                if (result.Tables[0].Rows.Count <= 0)
                {
                    throw new CustomException("La asignación no existe, por favor intente nuevamente");
                }

                var entityList = AssignmentMapper.TableToList (result);

                return entityList[0].Id;
            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}
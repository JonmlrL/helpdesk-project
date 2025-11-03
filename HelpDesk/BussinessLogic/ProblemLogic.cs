using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.BussinessLogic
{
    public class ProblemLogic
    {
        private IDatabase _database;
        private string command = string.Empty;

        public ProblemLogic(IDatabase database)
        {
            _database = database;
        }

        public int GetCod(ProblemaFrecuenteEntity entity)
        {
            try
            {
                command = "select * from PROBLEMAFRECUENTE where Nombre = '"+entity.Nombre+"' " +
                    "and Descripcion = '"+entity.Descripcion+"'" +
                    "and Solucion = '" + entity.Solucion + "'";
                var result = _database.select(command, "PROBLEMAFRECUENTE");

                var entityList = ProblemMapper.TableToList(result);

                return entityList[0].Id;
            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}
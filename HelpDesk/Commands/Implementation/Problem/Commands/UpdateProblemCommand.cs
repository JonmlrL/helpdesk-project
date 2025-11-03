using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HelpDesk.Commands.Implementation.Problem.Commands
{
    public class UpdateProblemCommand : ICommand<ProblemaFrecuenteEntity>
    {
        private IDatabase _database;
        private string command = string.Empty;
        private ProblemLogic problemLogic;
        private ProblemaFrecuenteEntity actualAplication;

        //, ProblemaFrecuenteEntity aplicacionEntity
        public UpdateProblemCommand(IDatabase database)
        {
            _database = database;
            problemLogic = new ProblemLogic(_database);
            //actualAplication = aplicacionEntity;
        }

        public void Execute(ProblemaFrecuenteEntity entity)
        {
            try
            {
                var cod = problemLogic.GetCod(actualAplication);

                command = "update PROBLEMAFRECUENTE set Nombre = '" + entity.Nombre + "', Descripcion = '" + entity.Descripcion + "', " +
                    "Solucion = '" + entity.Solucion + "' where id = " + cod;
                _database.update(command);
            }
            catch (Exception)
            {
                throw new CustomException("Disculpe ha ocurrido un error conectando con el servidor, intente más tarde");
            }
        }
    }
}
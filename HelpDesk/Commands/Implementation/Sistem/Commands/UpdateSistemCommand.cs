using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Services.Database.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HelpDesk.Commands.Implementation.Sistem.Commands
{
    public class UpdateSistemCommand : ICommand<SistemaEntity>
    {
        private IDatabase _database;
        private string command = string.Empty;
        private SistemLogic sistemLogic;
        private SistemaEntity _actualSistem;

        public UpdateSistemCommand(IDatabase database, SistemaEntity actualSistem)
        {
            _database = database;
            sistemLogic = new SistemLogic(_database);
            _actualSistem = actualSistem;
        }

        public void Execute(SistemaEntity entity)
        {
            try
            {
                var cod = sistemLogic.GetCod(_actualSistem);

                command = "update sistema set descripcion = '" + entity.Descripcion + "' where id = " + cod;
                _database.update(command);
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
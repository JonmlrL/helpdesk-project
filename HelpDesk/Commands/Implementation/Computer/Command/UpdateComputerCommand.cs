using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.Commands.Implementation.Computer.Commands
{
    public class UpdateComputerCommand : ICommand<ComputadoraEntity>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly DeviceTypeLogic deviceTypeLogic;
        private readonly DeviceLogic deviceLogic;

        public UpdateComputerCommand(IDatabase database)
        {
            _database = database;
            deviceTypeLogic = new DeviceTypeLogic(_database);
            deviceLogic = new DeviceLogic(_database);
        }
        public void Execute(ComputadoraEntity entity)
        {
            try
            {
                var cod = deviceTypeLogic.GetCod(entity.TipoEquipo);

                command = "update equipo set TipoEquipo = " + cod + ", Comentarios = '" + entity.Comentarios + "'" +
                    ", Estado = " + (int)entity.Estatus + " ,Modelo = '" + entity.Modelo + "' where serial = '" + entity.Serial + "' ";

                _database.update(command);

                var fechaCompra = DateTime.Parse(entity.FechaCompra).ToShortDateString();

                command = "update computadora set SO = '" + entity.SO + "',VelocidadCPU = " + entity.VelocidadCPU + "" +
                    ",MemoriaRam = " + entity.MemoriaRam + ",HDD = '" + entity.HDD + "',FechaCompra = '" + fechaCompra + "'" +
                    ",Fecha = CURRENT_TIMESTAMP, Office = '" + entity.Office + "', " +
                    "MSProject =  " + Convert.ToInt32(entity.MSProject) + " ,MSVisio =" + Convert.ToInt32(entity.MSVisio) + "" +
                    " ,Tipo = " + (int)entity.Tipo + " ,SDD =  " + entity.SDD + ",CPU = '" + entity.CPU + "'" +
                    " where serial = '" + entity.Serial + "'";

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
using HelpDesk.BussinessLogic;
using HelpDesk.Commands.Implementation.Stock.Commands;
using HelpDesk.Commands.Interface;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using System;

namespace HelpDesk.Commands.Implementation.Computer.Commands
{
    public class AddComputerCommand : ICommand<ComputadoraEntity>
    {
        private readonly IDatabase _database;
        private string command = string.Empty;
        private readonly DeviceTypeLogic deviceTypeLogic;
        private readonly DeviceLogic deviceLogic;
        private readonly ICommand<InventarioEntity> commandStock;

        public AddComputerCommand(IDatabase database)
        {
            _database = database;
            deviceTypeLogic = new DeviceTypeLogic(_database);
            deviceLogic = new DeviceLogic(_database);
        }

        public void Execute(ComputadoraEntity entity)
        {
            try
            {
                deviceLogic.ValidateAdd(entity);

                var cod = deviceTypeLogic.GetCod(entity.TipoEquipo);

                command = "insert into equipo(TipoEquipo, serial, Comentarios, Estado, UsernameCreador,Modelo) " +
                    "values (" + cod + ", '"+entity.Serial+"','"+entity.Comentarios+ "', "+(int)entity.Estatus+", '"+entity.User.Username+"', '"+entity.Modelo+"')";

                _database.insert(command);

                var fechaCompra = DateTime.Parse(entity.FechaCompra).ToShortDateString();

                command = "insert into computadora(Serial,SO,VelocidadCPU,MemoriaRam,HDD,FechaCompra,Fecha," +
                    "Office,MSProject,MSVisio,Tipo,SDD,CPU) " +
                    "values ('" + entity.Serial + "', '" + entity.SO + "'," + entity.VelocidadCPU + ", " +
                    entity.MemoriaRam + ", '"+ entity.HDD+ "', '"+fechaCompra+"', CURRENT_TIMESTAMP, '"+entity.Office+"', " +
                    Convert.ToInt32(entity.MSProject)+", "+ Convert.ToInt32(entity.MSVisio) +", "+(int)entity.Tipo+", "+entity.SDD+", '"+entity.CPU+"')";

                _database.insert(command);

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
using HelpDesk.Entities;
using HelpDesk.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace HelpDesk.Mappers
{
    public class ComputerMapper
    {
        public static List<ComputadoraEntity> TableToList(DataSet table)
        {
            var list = table.Tables[0].AsEnumerable()
                                          .Select(dataRow => new ComputadoraEntity
                                          {
                                              Serial = dataRow.Field<string>("Serial"),
                                              Comentarios = dataRow.Field<string>("Comentarios"),
                                              Estatus = (EstatusEquipo)dataRow.Field<int>("Estado"),
                                              TipoEquipo = new TipoEquipoEntity()
                                              {
                                                  Id = dataRow.Field<int>("TipoEquipo"),
                                                  Nombre = dataRow.Field<string>("Nombre"),
                                                  Marca = dataRow.Field<string>("Marca"),

                                              },
                                              SO = dataRow.Field<string>("SO"),
                                              CPU = dataRow.Field<string>("CPU"),
                                              Modelo = dataRow.Field<string>("Modelo"),
                                              VelocidadCPU = dataRow.Field<double>("VelocidadCPU"),
                                              MemoriaRam = dataRow.Field<int>("MemoriaRam"),
                                              SDD = dataRow.Field<int>("SDD"),
                                              HDD = dataRow.Field<string>("HDD"),
                                              FechaCompra = dataRow.Field<DateTime>("FechaCompra").ToShortDateString(),
                                              Office = dataRow.Field<string>("Office"),
                                              MSProject = dataRow.Field<int>("MSProject"),
                                              MSVisio = dataRow.Field<int>("MSVisio"),
                                              Tipo = (TipoComputadora)dataRow.Field<int>("Tipo"),
                                          }).ToList();
            return list;
        }

        public static ComputadoraEntity TextToEntity(string serial, string usernmae, string comentario, string nombre, string so, double velo, int ram, int sdd, string hdd,string compra, string office, bool project, bool visio, string cpu, string modelo)
        {
            var equipo = nombre.Split(',');
            TipoComputadora tipoComputadora;
            Enum.TryParse(equipo[0], out tipoComputadora);

            return new ComputadoraEntity()
            {
                Serial = serial,
                Comentarios = comentario,
                Estatus = EstatusEquipo.Disponible,
                TipoEquipo = new TipoEquipoEntity()
                {
                    Nombre = equipo[0],
                    Marca = equipo[1]

                },
                User = new UserEntity()
                {
                    Username = usernmae,
                },
                SO = so,
                VelocidadCPU = velo,
                MemoriaRam = ram,
                SDD = sdd,
                HDD = hdd,
                FechaCompra = compra,
                Office = office,
                MSProject = Convert.ToInt32(project),
                MSVisio = Convert.ToInt32(visio),
                Tipo = tipoComputadora,
                CPU = cpu,
                Modelo = modelo,
            };
        }
    }
}
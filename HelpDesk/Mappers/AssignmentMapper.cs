using HelpDesk.Entities;
using HelpDesk.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace HelpDesk.Mappers
{
    public static class AssignmentMapper
    {
        public static List<AsignacionEntity> TableToList(DataSet table)
        {
            var list = table.Tables[0].AsEnumerable()
                                          .Select(dataRow => new AsignacionEntity
                                          {
                                              Id = dataRow.Field<int>("IdAsig"),
                                              Estatus = (Estatus)dataRow.Field<int>("EstadoAsig"),
                                              Tipo = (EstatusEquipo)dataRow.Field<int>("TipoAsig"),
                                              Fecha = dataRow.Field<DateTime>("FechaAsig"),
                                              User = new UserEntity()
                                              {
                                                  Username = dataRow.Field<string>("Username"),
                                              },
                                              Equipo = new EquipoEntity()
                                              {
                                                  Serial = dataRow.Field<string>("Serial"),
                                                  Estatus = (EstatusEquipo)dataRow.Field<int>("EstatusEqui"),
                                                  TipoEquipo = new TipoEquipoEntity()
                                                  {
                                                      Id = dataRow.Field<int>("IdTipo"),
                                                      Nombre = dataRow.Field<string>("Nombre"),
                                                      Marca = dataRow.Field<string>("Marca"),
                                                  },
                                                  Modelo = dataRow.Field<string>("Modelo"),
                                              },
                                             
                                          }).ToList();
            return list;
        }

        public static List<AsignacionEntity> TableToJustList(DataSet table)
        {
            var list = table.Tables[0].AsEnumerable()
                                          .Select(dataRow => new AsignacionEntity
                                          {
                                              Id = dataRow.Field<int>("Id"),
                                              Estatus = (Estatus)dataRow.Field<int>("EstatusAsig"),
                                              Tipo = (EstatusEquipo)dataRow.Field<int>("Tipo"),
                                              Fecha = dataRow.Field<DateTime>("FechaAsig"),
                                              User = new UserEntity()
                                              {
                                                  Username = dataRow.Field<string>("Username"),
                                              },
                                              Equipo = new EquipoEntity()
                                              {
                                                  Serial = dataRow.Field<string>("Serial"),
                                                  Estatus = (EstatusEquipo)dataRow.Field<int>("EstatusEquipo"),
                                                  TipoEquipo = new TipoEquipoEntity()
                                                  {
                                                      Id = dataRow.Field<int>("IdTipo"),
                                                      Nombre = dataRow.Field<string>("Nombre"),
                                                      Marca = dataRow.Field<string>("Marca"),
                                                  },
                                                  Modelo = dataRow.Field<string>("Modelo"),
                                              },
                                          }).ToList();
            return list;
        }


        public static List<AsignacionEntity> TableToOFFList(DataSet table)
        {
            var list = table.Tables[0].AsEnumerable()
                                          .Select(dataRow => new AsignacionEntity
                                          {
                                              Id = dataRow.Field<int>("Id"),
                                              Estatus = (Estatus)dataRow.Field<int>("EstatusAsig"),
                                              Tipo = (EstatusEquipo)dataRow.Field<int>("Tipo"),
                                              Fecha = dataRow.Field<DateTime>("FechaAsig"),
                                              User = new UserEntity()
                                              {
                                                  Username = dataRow.Field<string>("Username"),
                                              },
                                              Equipo = new EquipoEntity()
                                              {
                                                  Serial = dataRow.Field<string>("Serial"),
                                                  Estatus = (EstatusEquipo)dataRow.Field<int>("EstatusEquipo"),
                                                  TipoEquipo = new TipoEquipoEntity()
                                                  {
                                                      Id = dataRow.Field<int>("IdTipo"),
                                                      Nombre = dataRow.Field<string>("Nombre"),
                                                      Marca = dataRow.Field<string>("Marca"),
                                                  },
                                                  Modelo = dataRow.Field<string>("Modelo"),
                                              },
                                              FechaFin = dataRow.Field<DateTime>("FechaFin"),
                                          }).ToList();
            return list;
        }


        public static AsignacionEntity TextToEntity(string tipo, string user, string serial)
        {
            EstatusEquipo tipoAssignment;
            Enum.TryParse(tipo, out tipoAssignment);

            return new AsignacionEntity()
            {
                Estatus = Estatus.Activo,
                Tipo = tipoAssignment,
                Fecha = DateTime.Now,
                User = new UserEntity()
                {
                    Username = user,
                },
                Equipo = new EquipoEntity()
                {
                    Serial = serial
                },
            };
        }

        public static AsignacionEntity TextToEntityStatus(string serial, string id)
        {

            return new AsignacionEntity()
            {
                Id = Int32.Parse(id),
                Estatus = Estatus.Inactivo,
                FechaFin = DateTime.Now,
                Equipo = new EquipoEntity()
                {
                    Serial = serial
                },
            };
        }
    }
}
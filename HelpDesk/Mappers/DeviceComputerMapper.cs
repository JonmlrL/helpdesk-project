using HelpDesk.Entities;
using HelpDesk.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace HelpDesk.Mappers
{
    public static class DeviceComputerMapper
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
                                                  Id = dataRow.Field<int>("IdEquipo"),
                                                  Nombre = dataRow.Field<string>("Nombre"),
                                                  Marca = dataRow.Field<string>("Marca"),

                                              }
                                          }).ToList();
            return list;
        }


        public static EquipoEntity TextToEntity(string serial, string usernmae, string comentario, string nombre, string marca, string modelo)
        {
            return new EquipoEntity()
            {
                Serial = serial,
                Comentarios = comentario,
                Estatus = EstatusEquipo.Disponible,
                TipoEquipo = new TipoEquipoEntity()
                {
                    Id = 0,
                    Nombre = nombre,
                    Marca = marca,

                },
                User = new UserEntity()
                {
                    Username = usernmae,
                }
            };
        }
    }
}
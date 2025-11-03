using HelpDesk.Entities;
using HelpDesk.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace HelpDesk.Mappers
{
    public class SpaceMapper
    {
        public static List<EspacioEntity> TableToList(DataSet table)
        {
            var list = table.Tables[0].AsEnumerable()
                                          .Select(dataRow => new EspacioEntity
                                          {
                                              Empresa = (Empresa)dataRow.Field<int>("Empresa"),
                                              Id = dataRow.Field<int>("Id"),
                                              Nombre = dataRow.Field<string>("Nombre"),
                                              
                                          }).ToList();
            return list;
        }
        public static EspacioEntity TextToEntity(string name, string empresa)
        {
            Empresa empresaTipo;
            Enum.TryParse(empresa, out empresaTipo);

            return new EspacioEntity()
            {
                Nombre = name,
                Empresa = empresaTipo,
            };
        }
    }
}
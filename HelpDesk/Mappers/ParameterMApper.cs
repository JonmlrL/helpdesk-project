using HelpDesk.Entities.Auxiliar;
using System.Data;

namespace HelpDesk.Mappers
{
    public static class ParameterMapper
    {
        public static ParametrosEntity TableToList(DataSet table)
        {
            return new ParametrosEntity()
            {
                Valor = table.Tables[0].Rows[0].Field<string>("valor"),
            };
           
        }
    }
}
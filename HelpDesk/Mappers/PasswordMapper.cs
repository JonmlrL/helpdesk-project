using HelpDesk.Entities;
using HelpDesk.Entities.Auxiliar;

namespace HelpDesk.Mappers
{
    public static class PasswordMapper
    {
        public static CambioClaveEntity TextToEntity(string newPas, string oldPas, string user, string repeat)
        {
            return new CambioClaveEntity()
            {
                User = new UserEntity()
                {
                    Username = user
                },
                ClaveActual = oldPas,
                ClaveNueva = newPas,
                ClaveRepetir = repeat
            };
        }
    }
}
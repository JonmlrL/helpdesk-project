using FluentValidation.Results;
using HelpDesk.Commands.Implementation.Users.Command;
using HelpDesk.Commands.Interface;
using HelpDesk.Config;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities.Auxiliar;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using HelpDesk.Validators;
using System;
using System.Web.UI;

namespace HelpDesk.View
{
    public partial class CambiarContraseña : Page
    {
        private string user;
        private ICommand<CambioClaveEntity> command;
        private IDatabase database;

        protected void Page_Load(object sender, EventArgs e)
        {
            user = (string)Session["User"];
            database = DependencyConfig.Resolve<IDatabase>();
        } 
        
        protected void CambiarPassword(object sender, EventArgs e)
        {
            try
            {
                var entity = PasswordMapper.TextToEntity(nueva.Text,actual.Text, user, repetida.Text);

                var validator = new PasswordValidator();

                ValidationResult result = validator.Validate(entity);

                if (result.IsValid)
                {
                    command = new ChangePasswordCommand(database);

                    command.Execute(entity);

                    popupSuccess.Style["display"] = "block";
                    textSuccess.InnerText = "Su clave ha sido cambiada con exito";
                    popupError.Style["display"] = "none";
                }
                else
                {
                    throw new ValidatorException(result);
                }

            }
            catch (ValidatorException ex)
            {
                popupError.Style["display"] = "block";
                textError.InnerText = ex._errorMessage;
            }
            catch (CustomException ex)
            {
                popupError.Style["display"] = "block";
                textError.InnerText = ex._errorMessage;
            }
            catch (Exception)
            {
                popupError.Style["display"] = "block";
                textError.InnerText = "Disculpe ha ocurrido un error por favor intente más tarde";
            }
        }
    }
}
using HelpDesk.Commands.Implementation.Login.Commands;
using HelpDesk.Commands.Implementation.Login.Queries;
using HelpDesk.Commands.Implementation.Users.Command;
using HelpDesk.Commands.Interface;
using HelpDesk.Config;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using HelpDesk.Utils;
using System;
using System.Web.UI;

namespace HelpDesk
{
    public partial class _Default : Page
    {
        private IDatabase database;
        private ICommandQueries<UserEntity> queries;
        private ICommand<UserEntity> command;

        protected void Page_Load(object sender, EventArgs e)
        {
            database = DependencyConfig.Resolve<IDatabase>();
        }

        protected void LogInClave(object sender, EventArgs e)
        {
            try
            {
                var entity = UserMapper.TextToEntity(txtUsername.Value, txtPassword.Value);

                queries = new LoginUserPassCommand(database, entity);

                entity = queries.Execute();

                Session["User"] = entity.Username;
                Session["Tipo"] = entity.TipoUsuario;

                var access = new Access(database);
                var permisos = access.SetAccess(entity.Username);
                Session["Permiso"] = permisos.ToLower();

                Response.Redirect("~/View/Inicio.aspx");
                popupError.Style["display"] = "none";
            }
            catch (CustomException ex)
            {
                popupError.Style["display"] = "block";
                textError.InnerText = ex._errorMessage;
            }
            catch (Exception ex)
            {
                popupError.Style["display"] = "block";
                textError.InnerText = "Disculpe ha ocurrido un error " + ex.Message;
            }
        }

        protected void LogInWindows(object sender, EventArgs e)
        {
            try
            {
                var userWindows = System.Security.Principal.WindowsIdentity.GetCurrent().Name;
                var usernameWindows = userWindows.Split('\\');

                var entity = UserMapper.TextToEntity(usernameWindows[1], "");

                queries = new LoginWindowsCommand(database, entity);

                entity = queries.Execute();

                Session["User"] = entity.Username;
                Session["Tipo"] = entity.TipoUsuario;

                var access = new Access(database);
                var permisos = access.SetAccess(entity.Username);
                Session["Permiso"] = permisos.ToLower();

                Response.Redirect("~/View/Inicio.aspx");
                popupError.Style["display"] = "none";
            }
            catch (CustomException ex)
            {
                popupError.Style["display"] = "block";
                textError.InnerText = ex._errorMessage;
            }
            catch (Exception ex)
            {
                popupError.Style["display"] = "block";
                textError.InnerText = "Disculpe ha ocurrido un error " + ex.Message;
            }
        }

        /// <summary>
        ///    Login, verifica que se pueda realizar la recuperación de clave
        /// </summary>
        /// <returns>
        ///     ## Success
        ///         Muestra popup de éxito
        ///     ## Failed
        ///         Muestra en popup de error mensaje 
        /// </returns>
        /// 
        protected void RecuperarClave(object sender, EventArgs e)
        {
            try
            {
                var entity = UserMapper.TextToEntity(txtUsernameRecuperar.Value, "");

                command = new ForgotPasswordCommand(database);

                command.Execute(entity);

                popupSuccess.Style["display"] = "block";
                textSuccess.InnerText = "Su clave ha sido enviada con exito";
                popupError.Style["display"] = "none";
            }
            catch (CustomException ex)
            {
                popupError.Style["display"] = "block";
                textError.InnerText = ex._errorMessage;
            }
            catch (Exception ex)
            {
                popupError.Style["display"] = "block";
                textError.InnerText = "Disculpe ha ocurrido un error " + ex.Message;
            }
        }
    }
}
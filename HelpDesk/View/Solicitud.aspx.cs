using FluentValidation.Results;
using HelpDesk.Commands.Implementation.Activity.Commands;
using HelpDesk.Commands.Implementation.Request.Commands;
using HelpDesk.Commands.Implementation.Request.Queries;
using HelpDesk.Commands.Implementation.Sistem.Commands;
using HelpDesk.Commands.Implementation.Users.Commands;
using HelpDesk.Commands.Interface;
using HelpDesk.Config;
using HelpDesk.CustomExceptions;
using HelpDesk.Entities;
using HelpDesk.Enums;
using HelpDesk.Mappers;
using HelpDesk.Services.Database.Interface;
using HelpDesk.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk.View
{
    public partial class Solicitud : Page
    {
        private ICommandQueries<List<SolicitudSistemaEntity>> querie;
        private ICommand<SolicitudSistemaEntity> command;
        private ICommand<ActividadEntity> commandActivity;
        private IDatabase database;
        private ICommand<List<SolicitudSistemaEntity>> commandList;
        public string tooltip;
        public string message;
        public string permissions;

        private readonly Dictionary<string, EstatusSolicitud> busquedas = new Dictionary<string, EstatusSolicitud>()
        {
            {"EnEspera", EstatusSolicitud.Asignado},
            {"Asignado",  EstatusSolicitud.EnEspera}
        };

        protected void Page_Load(object sender, EventArgs e)
        {
            database = DependencyConfig.Resolve<IDatabase>();

            if(Session["Permiso"].ToString().Contains("ver todas las solicitudes"))
            {
                querie = new QuerieRequestCommand(database, EstatusSolicitud.PorAsignar);
            }

            else
            {
                var completeCommand = " and LOWER(so.Username) = LOWER('"+Session["User"].ToString()+"')";
                querie = new QuerieRequestEspecificUserCommand(database, EstatusSolicitud.PorAsignar, completeCommand);
            }
            var result = querie.Execute();

            if (!IsPostBack)
            {
                var commandsistem = new FillDropdownCommand(database, Sistema, "Descripcion");
                commandsistem.Execute(string.Empty);

                var commanduser = new FillUserDropdownCommand(database, Users, "Username");
                commanduser.Execute(string.Empty);
            }

            commandList = new QuerieActivityCommand(database);
            commandList.Execute(result);

            Cards.DataSource = result;
            Cards.DataBind();
            tooltip = "Poner en espera";
            message = "¿Está seguro que desea cambiar la solicitud a espera?";
            popupError.Style["display"] = "none";
            permissions = (string)Session["Permiso"];
        }

        protected void AddRequest(object sender, EventArgs e)
        {
            try
            {
                var entity = RequestMapper.TextToEntity(Titulo.Text,Detalle.Text, (string)Session["User"], Comentarios.Text);
                entity.Sistema = new SistemaEntity() { Descripcion = Sistema.SelectedValue };

                var validator = new RequestValidator();
                ValidationResult result = validator.Validate(entity);

                if (result.IsValid)
                {
                    command = new AddRequestCommand(database);

                    command.Execute(entity);

                    popupSuccess.Style["display"] = "block";
                    textSuccess.InnerText = "Su solicitud ha sido registrada con éxito";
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


        protected void AddActivity(object sender, EventArgs e)
        {
            try
            {
                var entity = ActivityMapper.TextToEntity(Descripcion.Text, Estatus.Activo, Users.SelectedValue, Nombre.Text, Int32.Parse(IdSolicitud.Value), tiempoEstimado.Value);
                var entityRequest = new SolicitudSistemaEntity() { Id = Int32.Parse(IdSolicitud.Value), Usuario = new UserEntity() { Username = UsuarioSolicitud.Value } };
                entity.Solicitud = entityRequest;

                var validator = new ActivityValidator();
                ValidationResult result = validator.Validate(entity);

                if (result.IsValid)
                {

                    commandActivity = new AddActivityCommand(database);

                    commandActivity.Execute(entity);

                    command = new ChangeStatusRequestCommand(database, EstatusSolicitud.Asignado);

                    command.Execute(entityRequest);

                    popupSuccess.Style["display"] = "block";
                    textSuccess.InnerText = "Su actividad ha sido registrada con exito";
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


        protected void ShowAsignados(object sender, EventArgs e)
        {
            try
            {

                if (Session["Permiso"].ToString().Contains("ver todas las solicitudes"))
                {
                    querie = new QuerieRequestCommand(database, EstatusSolicitud.Asignado);
                }
                else
                {
                    var completeCommand = " and LOWER(so.Username) = LOWER('" + Session["User"].ToString() + "')";
                    querie = new QuerieRequestEspecificUserCommand(database, EstatusSolicitud.Asignado, completeCommand);
                }

                var result = querie.Execute();

                commandList = new QuerieActivityCommand(database);
                commandList.Execute(result);

                Cards.DataSource = null;
                Cards.DataSource = result;
                Cards.DataBind();
                popupError.Style["display"] = "none";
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

        protected void Calificar(object sender, EventArgs e)
        {
            try
            {
                var botonElegido = StarsPanel.Controls.OfType<RadioButton>().FirstOrDefault(r => r.Checked);
                var entity = new SolicitudSistemaEntity()
                {
                    Id = Int32.Parse(IdSolicitud.Value),
                    Calificacion = Int32.Parse(botonElegido.Text)
                };

                command = new CloseRequestCommand(database);

                command.Execute(entity);

                popupSuccess.Style["display"] = "block";
                textSuccess.InnerText = "Su solicitud ha sido registrada con exito";
                popupError.Style["display"] = "none";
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

        protected void Check(object sender, EventArgs e)
        {
            try
            {
                var entity = new SolicitudSistemaEntity()
                {
                    Id = Int32.Parse(IdSolicitud.Value),
                    Comentarios = ComentarioCheckBox.Text,
                };

                command = new CheckRequestCommand(database);

                command.Execute(entity);

                popupSuccess.Style["display"] = "block";
                textSuccess.InnerText = "Su solicitud ha sido actualizada con exito";
                popupError.Style["display"] = "none";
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


        protected void ShowEnEspera(object sender, EventArgs e)
        {
            try
            {
                if (Session["Permiso"].ToString().Contains("ver todas las solicitudes"))
                {
                    querie = new QuerieRequestCommand(database, EstatusSolicitud.EnEspera);
                }
                else
                {
                    var completeCommand = " and LOWER(so.Username) = LOWER('" + Session["User"].ToString() + "')";
                    querie = new QuerieRequestEspecificUserCommand(database, EstatusSolicitud.EnEspera, completeCommand);
                }

                var result = querie.Execute();

                commandList = new QuerieActivityCommand(database);
                commandList.Execute(result);

                Cards.DataSource = null;
                Cards.DataSource = result;
                Cards.DataBind();
                tooltip = "Poner en asignado";
                message = "¿Está seguro que desea cambiar la solicitud a asignado?";
                popupError.Style["display"] = "none";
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

        protected void ShowFinalizado(object sender, EventArgs e)
        {
            try
            {
                if (Session["Permiso"].ToString().Contains("ver todas las solicitudes"))
                {
                    querie = new QuerieRequestCommand(database, EstatusSolicitud.Finalizado);
                }
                else
                {
                    var completeCommand = " and LOWER(so.Username) = LOWER('" + Session["User"].ToString() + "')";
                    querie = new QuerieRequestEspecificUserCommand(database, EstatusSolicitud.Finalizado, completeCommand);
                }

                var result = querie.Execute();

                commandList = new QuerieActivityCommand(database);
                commandList.Execute(result);

                Cards.DataSource = null;
                Cards.DataSource = result;
                Cards.DataBind();   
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
                textError.InnerText = "Disculpe ha ocurrido un error por favor intente más tarde" + ex.Message;
            }
        }

        protected void ShowCerrado(object sender, EventArgs e)
        {
            try
            {
                if (Session["Permiso"].ToString().Contains("ver todas las solicitudes"))
                {
                    querie = new QuerieRequestCommand(database, EstatusSolicitud.Cerrado);
                }
                else
                {
                    var completeCommand = " and LOWER(so.Username) = LOWER('" + Session["User"].ToString() + "')";
                    querie = new QuerieRequestEspecificUserCommand(database, EstatusSolicitud.Cerrado, completeCommand);
                }

                var result = querie.Execute();

                commandList = new QuerieActivityCommand(database);
                commandList.Execute(result);

                Cards.DataSource = null;
                Cards.DataSource = result;
                Cards.DataBind();
                popupError.Style["display"] = "none";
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

        protected void ShowRevision(object sender, EventArgs e)
        {
            try
            {
                if (Session["Permiso"].ToString().Contains("ver todas las solicitudes"))
                {
                    querie = new QuerieRequestCommand(database, EstatusSolicitud.Revisión);
                }
                else
                {
                    var completeCommand = " and LOWER(so.Username) = LOWER('" + Session["User"].ToString() + "')";
                    querie = new QuerieRequestEspecificUserCommand(database, EstatusSolicitud.Revisión, completeCommand);
                }

                var result = querie.Execute();

                commandList = new QuerieActivityCommand(database);
                commandList.Execute(result);

                Cards.DataSource = null;
                Cards.DataSource = result;
                Cards.DataBind();
                popupError.Style["display"] = "none";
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

        protected void ChangeStatusActivity(object sender, EventArgs e)
        {
            try
            {
                var entity = ActivityMapper.TextToEntity("", (Estatus)Enum.Parse(typeof(Estatus), EstatusChange.Value), UsernameChange.Value, NombreChange.Value, Int32.Parse(IdChange.Value),"1");
                var date = DateTime.Parse(FechaChange.Value);


                commandActivity = new ChangeStatusActivityCommand(database, date.ToString("yyyy/MM/dd"));

                commandActivity.Execute(entity);

                popupSuccess.Style["display"] = "block";
                textSuccess.InnerText = "Su actividad ha sido modificada con exito";
                popupError.Style["display"] = "none";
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


        protected void AddRequestDevice(object sender, EventArgs e)
        {
            try
            {
                var entity = RequestMapper.TextToEntity(TituloDevice.Text, DetalleDevice.Text, (string)Session["User"], ComentariosDevice.Text);

                var validator = new RequestValidator();
                ValidationResult result = validator.Validate(entity);

                if (result.IsValid)
                {
                    command = new AddRequestDeviceCommand(database);

                    command.Execute(entity);

                    popupSuccess.Style["display"] = "block";
                    textSuccess.InnerText = "Su solicitud ha sido registrada con exito";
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
        
        protected void ChangeStatus(object sender, EventArgs e)
        {
            try
            {
               var entityRequest = new SolicitudSistemaEntity() { Id = Int32.Parse(id.Value) };

                if (busquedas.TryGetValue(status.Value, out EstatusSolicitud estatus))
                {
                    command = new ChangeStatusRequestCommand(database, estatus);

                    command.Execute(entityRequest);
                }

                popupSuccess.Style["display"] = "block";
                textSuccess.InnerText = "Su solicitud ha cambiado de estatus con exito";
                popupError.Style["display"] = "none";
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
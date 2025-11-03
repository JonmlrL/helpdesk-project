using FluentValidation.Results;
using HelpDesk.Commands.Implementation.Computer.Commands;
using HelpDesk.Commands.Implementation.Computer.Queries;
using HelpDesk.Commands.Implementation.Device.Commands;
using HelpDesk.Commands.Implementation.DeviceType.Commands;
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
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk.View
{
    public partial class Computadora : Page
    {
        private ICommandQueries<List<ComputadoraEntity>> querie;
        private ICommand<ComputadoraEntity> command;
        private ICommand<EquipoEntity> commandDevice;
        private IDatabase database;

        protected void Page_Load(object sender, EventArgs e)
        {

            database = DependencyConfig.Resolve<IDatabase>();
            querie = new QuerieComputerCommand(database);

            var result = querie.Execute();

            if (!IsPostBack)
            {
                var commandDropdown = new FillDropdownCommand(database, NombreEquipo, "Nombre");
                commandDropdown.Execute(string.Empty);

                commandDropdown = new FillDropdownCommand(database, NombreEquipoUpdate, "Nombre");
                commandDropdown.Execute(string.Empty);
                NombreEquipoUpdate.Items.Insert(0, new ListItem("Elija una Opcion", "0"));

                EstatusList.DataSource = Enum.GetNames(typeof(EstatusEquipo));
                EstatusList.DataBind();
            }

            deviceTable.DataSource = result;
            deviceTable.DataBind();
        }

        protected void AddDevice(object sender, EventArgs e)
        {
            try
            {
                var entity = ComputerMapper.TextToEntity(txtSerial.Text, (string)Session["User"], txtComentarios.Text, NombreEquipo.SelectedValue,txtSO.Text, Convert.ToDouble(txtVelo.Value), Int32.Parse(txtMemoria.Value), Int32.Parse(txtSSD.Value),txtHDD.Text, txtFecha.Text,txtOffice.Text, ProjectBox.Checked, VisioBox.Checked,txtCPU.Text, txtModelo.Text);

                var validator = new DeviceValidator();
                ValidationResult result = validator.Validate(entity);

                if (result.IsValid)
                {

                    command = new AddComputerCommand(database);

                    command.Execute(entity);

                    popupSuccess.Style["display"] = "block";
                    textSuccess.InnerText = "Su equipo ha sido registrada con exito";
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

        protected void UpdateDevice(object sender, EventArgs e)
        {
            try
            {
                var entity = ComputerMapper.TextToEntity(Request.Form[serialUpdate.UniqueID], (string)Session["User"], comentariosUpdate.Text, NombreEquipoUpdate.SelectedValue, soUpdate.Text, Convert.ToDouble(veloUpdate.Value), Int32.Parse(ramUpdate.Value), Int32.Parse(ssdUpdate.Value), hddUpdate.Text, fechaUpdate.Text, officeUpdate.Text, projectUpdate.Checked, visioUpdate.Checked, cpuUpdate.Text, modeloUpdate.Text);


                var validator = new DeviceValidator();
                ValidationResult result = validator.Validate(entity);

                if (result.IsValid)
                {
                    command = new UpdateComputerCommand(database);

                    command.Execute(entity);

                    popupSuccess.Style["display"] = "block";
                    textSuccess.InnerText = "Su equipo ha sido actualizada con exito";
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

        protected void ChangeStatusDevice(object sender, EventArgs e)
        {
            try
            {
                var entity = ComputerMapper.TextToEntity(Request.Form[txtSerialDelete.UniqueID], "", "", Tipo.Value, "", 0, 0, 0, "", "", "", false,false, "","");
                entity.TipoEquipo.Id = Int32.Parse(IdEquipo.Value);
                EstatusEquipo estatus;
                Enum.TryParse(EstatusList.SelectedValue, out estatus);
                entity.Estatus = estatus;

                commandDevice = new ChangeStatusDeviceCommand(database);

                commandDevice.Execute(entity);

                popupSuccess.Style["display"] = "block";
                textSuccess.InnerText = "Su equipo ha sido eliminada con exito";
                popupError.Style["display"] = "none";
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
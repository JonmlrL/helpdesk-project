<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SolicitudAsignacion.aspx.cs" Inherits="HelpDesk.View.SolicitudAsignacion" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        body {
            background: rgb(144,180,206);
            background: linear-gradient(90deg, rgba(144,180,206,1) 0%, rgba(216,238,254,1) 85%);
        }
    </style>

    <p id="permissions" style="display:none"><%: permissions  %></p>

    <section class="title">
        <h2>solicitudes de equipos</h2>
    </section>


      <section class="filter-request">
          <asp:Button ID="PorAsignar" runat="server" CssClass="no-button title-request" Text="Por Asignar" />
          <asp:Button ID="EnEspera" runat="server" CssClass="no-button title-request" Text="EnEspera"  OnClick="ShowEnEspera"/>
          <asp:Button ID="Finalizado" runat="server" CssClass="no-button title-request" Text="Finalizado"  OnClick="ShowFinalizado"/>
          <asp:Button ID="Rechazado" runat="server" CssClass="no-button title-request" Text="Rechazado"  OnClick="ShowRechazado"/>
    </section>

    <div class="add">
        <div class="no-button" onclick="active()">
            <figure class="add-btn" data-toggle="tooltip" data-placement="left" title="Hacer una solicitud">
                <div class="first-add" id="first-add"></div>
                <div class="second-add rotate-second-open" id="second-add"></div>
            </figure>
        </div>
    </div>

    <section class="section-device-cards row">
        <article id="card" class="article-cards  col-md-12 d-flex flex-row align-items-center">
            <asp:Repeater runat="server" ID="Cards">
                <ItemTemplate>
                    <div class="list list-inline mt-3 card-device">
                        <div class="icon-device">
                            <i class="fa fa-check-circle checkicon"></i>
                        </div>
                        <div class="ml-2 content-device-card">
                            <div>
                                <div class="title-device-cards btnAsignar"  >
                                    <h6 class="mb-0 h6-device-cards card-device-title-cursor request-card-title" onclick="activeAsing(this)"><%#Eval("Titulo") %></h6>
                                </div>
                                <div class="d-flex flex-row mt-1 text-black-50 date-time">
                                    <div class="info-card-device">
                                        <div class="info-device">
                                            <i class="fa fa-calendar-o"></i><span class="ml-2 text-card-device" id="FechaSolicitud"><%#Eval("FechaSolicitud") %></span>
                                        </div>
                                        <div class="info-device">
                                            <i class="fa fa-filter"></i><span class="ml-2 text-card-device" id="Titulo"><%#Eval("Estatus") %></span>
                                            <p id="Id" class="hidden-request"><%#Eval("Id") %></p>
                                        </div>
                                    </div>
                                    <p id="Detalle" class="hidden-request"><%#Eval("Detalle") %></p>
                                    <p id="Comentarios" class="hidden-request"><%#Eval("Comentarios") %></p>
                                    <p id="UserAsig" class="hidden-request"><%#Eval("UsuarioAsig.Username") %></p>
                                    <p id="Estatus" class="hidden-request"><%#Eval("Estatus") %></p>
                                    <p id="Tipo" class="hidden-request"><%#Eval("Asignacion.Tipo") %></p>
                                    <p id="Fecha" class="hidden-request"><%#Eval("Asignacion.Fecha") %></p>
                                    <p id="FechaFin" class="hidden-request"><%#Eval("Asignacion.FechaFin") %></p>
                                    <p id="User" class="hidden-request"><%#Eval("Asignacion.User.Username") %></p>
                                    <p id="EquipoSerial" class="hidden-request"><%#Eval("Asignacion.Equipo.Serial") %></p>
                                    <p id="EquipoEstatus" class="hidden-request"><%#Eval("Asignacion.Equipo.Estatus") %></p>
                                    <p id="TipoEquipoNombre" class="hidden-request"><%#Eval("Asignacion.Equipo.TipoEquipo.Nombre") %></p>
                                    <p id="TipoEquipoMarca" class="hidden-request"><%#Eval("Asignacion.Equipo.TipoEquipo.Marca") %></p>
                                    <p id="TipoEquipoModelo" class="hidden-request"><%#Eval("Asignacion.Equipo.Modelo") %></p>
                                </div>
                            </div>
                            <div class="user-card-device">
                                <div class="img-device-card img-request">
                                    <figure class="figure-request">
                                        <img width="30" height="30" src="https://img.icons8.com/ios-glyphs/30/user--v1.png" alt="user--v1" />
                                    </figure>
                                    <p id="Username" class="ml-2 text-card-device"><%#Eval("Usuario.Username") %></p>
                                    <div class="action-btn-request">
                                        <div id="btnStatusWait" class="no-button add-Task btnStatusWait" onclick="wait(this)" data-toggle="tooltip" data-placement="left" title="Poner en espera">
                                            <img class="figure-change-status" src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAB4AAAAeCAYAAAA7MK6iAAAACXBIWXMAAAsTAAALEwEAmpwYAAAAiklEQVR4nGPgdEj/TyreceLyfxjYevQiyfo5HdL/M5Cj6dzNh/87Fm8DYxCbrhZn9ywB41GLOUeD2mE0caWPZqf00QLk/2iRyTlaSfSMVovpo9Xi/+HR2Nty9CK8eQti081iTipghiFlcWb34v9zNx8C47SOBfSz+NzNh/+PXLwNxnRv0HcM1VQNAEdKj3JMEf9cAAAAAElFTkSuQmCC">
                                        </div>
                                        <div id="btnStatusDecline" class="no-button add-Task btnStatusDecline" onclick="decline(this)" data-toggle="tooltip" data-placement="right" title="Rechazar">
                                            <img class="figure-add-task" src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAB4AAAAeCAYAAAA7MK6iAAAACXBIWXMAAAsTAAALEwEAmpwYAAACpUlEQVR4nMWWz2sTQRTH88+ZEOvR9mS9mZiAYhMPVuulhYZWTxYlUM9NWzwJtWkh0oNKc2stQpsqRKQR6mE37mZ/dJM8+Q7d3ZnsZrObDfhgIAz75pN5830/EtKNe/Q/ViLsh/KtPKnP18jY3iOzVifra4Mt/MaeurBG0lR+cuD27DyZ+1+orxs0yvANvoXP+OCbOTLe7RNZFkW2K4tFQUrnooHlmSJZ3757zuue/yS98oHUxTIpc6ukFFapU1onfWOHus0Lz/fWyTnJ04VwYHmmSL3ff8QDjk5JeVgaGb6/D5bJOj4TfHutS194YjC8gzfFLaVUNpJitdcVom6Pu3nDE3YBzN7Ux8zqJ5KSmUhwqJyHG9tVf3D77lNBSLhpXLj2ZlMQXPvOEy8YacC/KcILWFw4wuz4730WwSgOfJ46QkpmYsNxlm19zXCKDAOjIgli4p0nAO82W46vuvDKBSPZbdMru17nmHDk/qDIGNj8WHf/0WLZ/4AYcBQZx6dWd8F80itzK8MPSWbIeH8QGa48fikK1wEfnbrg4ovgG4wBx5m+YD7UneX10e8WMezqUtk/1IK4NnbCqTUC3NiquuLa4sTFytu1ocuETZOw8O6PX654n3HphKRGctuGLjMpuPJoxdnvazprRMNL5vFZeHAQPJVl45Gw52kSs/OskNuG1hYXzjeavnnl3yQGRYaWxga4mHBHVJu7AYNAOsfGFR6O1hYJnsp6WirCLaXvB4DRqaYLbFwRHE8aoUYfCIl/U1jv4pLk26NGHw4u3NwOQLPFCn6n9JZVIwx8KA7ITT5l+Jv6QaXA8TadY52EF1xYg5DYm0YdbyVuQYmYHPg8HwrUdCYuXr1jgyV7TeVZE0cUzNohy3Us/MYeq0jXxSHMCg+e8PoH/gG4owLP7eIAAAAASUVORK5CYII=">
                                            
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </article>
    </section>


    <div class="modal" id="asignarModal" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header header-asig">
                    <button type="button" class="btn btn-secondary close-modal close-modal-header" data-dismiss="modal">X</button>
                </div>
                <div class="modal-body">
                    <div class="title-modal-asig">
                         <h4 class="modal-title w-100 modal-tittle-actions">Asignar Equipo</h4>
                    </div>
                     <article class="article-tab-btn">
                        <div class="no-button tab-btn active-tab" id="btn-tab1" onclick="previousInfo()">
                            <h5 class="no-button">Info de la Solicitud</h5>
                        </div>
                        <div class="no-button tab-btn" id="btn-tab2" onclick="nextInfo()">
                            <h5 class="no-button">Asignación de Equipo</h5>
                        </div>
                    </article>
                    <article id="tab1Info" class="input-modal">
                         <div>
                             <p class="title-text">Código: </p>
                             <asp:TextBox ID="CodigoInfo" runat="server" ReadOnly="true" CssClass="text-info-card"></asp:TextBox>
                         </div>
                         <div>
                             <p class="title-text">Título:</p>
                              <asp:TextBox id="TituloInfo" runat="server" ReadOnly="true" CssClass="text-info-card"></asp:TextBox>
                         </div>
                        <div>
                             <p class="title-text">Detalle: </p>
                            <asp:TextBox id="DetalleInfo" runat="server" ReadOnly="true" CssClass="text-info-card"></asp:TextBox>
                        </div>
                         <div>
                             <p class="title-text">Comentarios: </p>
                             <asp:TextBox id="ComentariosInfo" runat="server" ReadOnly="true" CssClass="text-info-card"></asp:TextBox>
                         </div>                     
                         <div>
                             <p class="title-text">Estatus: </p>
                             <asp:TextBox id="EstatusInfo" runat="server" ReadOnly="true" CssClass="text-info-card"></asp:TextBox>
                         </div>
                        <div>
                            <p class="title-text">Usuario que realizó la solicitud:</p>
                                <asp:TextBox ID="UserInfo" runat="server" ReadOnly="true" CssClass="text-info-card"></asp:TextBox>
                        </div>
                          <div>
                            <p class="title-text">Usuario para asignar:</p>
                                <asp:TextBox ID="UserAsigInfo" runat="server" ReadOnly="true" CssClass="text-info-card"></asp:TextBox>
                        </div>
                    </article>
                    <article id="tab2Info" class="equipo input-modal">
                        <div>
                            <p class="title-text">Tipo</p>
                            <asp:Panel ID="TipoAssigPanel" runat="server">
                                <asp:RadioButton ID="RadioButton1" Text="Prestamo" GroupName="TipoGroup" runat="server" />
                                <asp:RadioButton ID="RadioButton2" Text="Asignado" GroupName="TipoGroup" runat="server" />
                            </asp:Panel>
                        </div>
                        <div>
                            <p class="title-text">Equipos Disponibles</p>
                            <asp:CheckBoxList ID="DeviceDropDown" runat="server"></asp:CheckBoxList>
                        </div>
                    </article>
                </div>
                <div class="modal-footer">
                     <asp:Button ID="Button1" runat="server" Text="OK" OnClick="AddAssignment" CssClass="btn-modal"/>
                </div>
            </div>
        </div>
    </div>

        <div class="modal" id="declineModal" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <div class="icon-box">
                        <div class="material-icons">
                            <img class="img-add-app" runat="server" src="~/img/app-img.jpg" />
                        </div>
                    </div>
                    <h4 class="modal-title w-100 modal-tittle-actions">Rechazar Solicitud</h4>
                </div>
                <div class="modal-body input-modal">
                    <div>
                        <p class="title-text">Comentario de Rechazo</p>
                        <asp:TextBox ID="ComentariosRechazo" runat="server" CssClass="text-info-card"></asp:TextBox>
                    </div>
                    <asp:HiddenField ID="DeclineId" runat="server" />
                    <asp:HiddenField ID="DeclineUser" runat="server" />
                </div>
                <div class="modal-footer">
                    <asp:Button ID="Button3" runat="server" Text="Rechazar" OnClick="Rechazar" CssClass="btn-modal" />
                    <button type="button" class="btn btn-secondary close-modal" data-dismiss="modal">Cerrar</button>
                </div>
            </div>
        </div>
    </div>


       <div class="modal" id="waitModal" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <div class="icon-box">
                        <div class="material-icons">
                            <img class="img-add-app" runat="server" src="~/img/app-img.jpg" />
                        </div>
                    </div>
                    <h4 class="modal-title w-100 modal-tittle-actions">Poner en espera la Solicitud</h4>
                </div>
                <div class="modal-body input-modal">
                    <div>
                        <p class="title-text">Comentario</p>
                        <asp:TextBox ID="ComentariosWait" runat="server" CssClass="text-info-card"></asp:TextBox>
                    </div>
                    <asp:HiddenField ID="IdWait" runat="server" />
                    <asp:HiddenField ID="UserWait" runat="server" />
                </div>
                <div class="modal-footer">
                    <asp:Button ID="Button2" runat="server" Text="OK" OnClick="Wait" CssClass="btn-modal" />
                    <button type="button" class="btn btn-secondary close-modal" data-dismiss="modal">Cerrar</button>
                </div>
            </div>
        </div>
    </div>



    <div class="modal" id="addModal" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <div class="icon-box">
                        <div class="material-icons">
                            <img class="img-add-app" runat="server" src="~/img/app-img.jpg" />
                        </div>
                    </div>
                    <h4 class="modal-title w-100 modal-tittle-actions">Añadir Aplicación</h4>
                </div>
                <div class="modal-body input-modal">
                    <article class="article-tab-btn">
                        <div class="no-button tab-btn" onclick="tab1()">
                            <h5  class="no-button">Solicitud</h5>
                        </div>
                        <div class="no-button tab-btn" onclick="tab2()">
                            <h5  class="no-button">Equipo</h5>
                        </div>
                    </article>
                    <article id="tab1" class="solicitud">
                        <div>
                            <p>Titulo</p>
                            <asp:TextBox ID="TituloDevice" CssClass="input-text" runat="server"></asp:TextBox>
                        </div>
                        <div>
                            <p>Detalle</p>
                            <asp:TextBox ID="DetalleDevice" CssClass="input-text" runat="server"></asp:TextBox>
                        </div>
                    </article>
                    <article id="tab2" class="equipo">
                        <div>
                            <p>Tipo</p>
                            <asp:Panel ID="TipoGroupPanel" runat="server">
                                <asp:RadioButton ID="PrestamoTipo" Text="Prestamo" GroupName="TipoGroup" runat="server" />
                                <asp:RadioButton ID="AsignadoTipo" Text="Asignado" GroupName="TipoGroup" runat="server" />
                            </asp:Panel>
                        </div>
                        <div>
                            <p>Equipo</p>
                             <asp:CheckBoxList ID="Device" runat="server"></asp:CheckBoxList>
                        </div>
                        <div>
                            <p>Usuario</p>
                             <asp:DropDownList ID="Users" runat="server"></asp:DropDownList>
                        </div>
                    </article>
                </div>
                <div class="modal-footer">
                    <asp:Button ID="Button5" runat="server" Text="OK" OnClick="AddRequest" CssClass="btn-modal" />
                    <button type="button" class="btn btn-secondary close-modal" data-dismiss="modal">Cerrar</button>
                </div>
            </div>
        </div>
    </div>

    <div class="modal" id="showModal" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <div class="icon-box">
                        <div class="material-icons">
                            <img class="img-add-app" runat="server" src="~/img/app-img.jpg" />
                        </div>
                    </div>
                    <h4 class="modal-title w-100 modal-tittle-actions">Ver Aplicación</h4>
                </div>
                <div class="modal-body input-modal">

                    <div>
                        <p>Titulo</p>
                        <asp:TextBox ID="Titulo" CssClass="input-text" runat="server" ReadOnly="true"></asp:TextBox>
                    </div>
                    <div>
                        <p>Detalle</p>
                        <asp:TextBox ID="Detalle" CssClass="input-text" runat="server"></asp:TextBox>
                    </div>
                    <div>
                        <p>Fecha</p>
                        <asp:TextBox ID="Fecha" CssClass="input-text" runat="server"></asp:TextBox>
                    </div>
                    <div>
                        <p>Comentarios</p>
                        <asp:TextBox ID="Comentarios" CssClass="input-text" runat="server"></asp:TextBox>
                    </div>
                    <div>
                        <p>Fecha de Asignación</p>
                        <asp:TextBox ID="FechaAsig" CssClass="input-text" runat="server"></asp:TextBox>
                    </div>
                    <div>
                        <p>Serial de Equipo</p>
                        <asp:TextBox ID="Serial" CssClass="input-text" runat="server"></asp:TextBox>
                    </div>
                    <div>
                        <p>Nombre de Equipo</p>
                        <asp:TextBox ID="Nombre" CssClass="input-text" runat="server"></asp:TextBox>
                    </div>
                    <div>
                        <p>Marca</p>
                        <asp:TextBox ID="Marca" CssClass="input-text" runat="server"></asp:TextBox>
                    </div>
                    <div>
                        <p>Modelo</p>
                        <asp:TextBox ID="Modelo" CssClass="input-text" runat="server"></asp:TextBox>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary close-modal" data-dismiss="modal">Cerrar</button>
                </div>
            </div>
        </div>
    </div>



    <div class="modal modal-confirm" tabindex="-1" role="dialog" id="popupSuccess" runat="server">
        <div class="modal-dialog modal-dialog-confirm" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <div class="icon-box">
                        <div class="material-icons">
                            <svg xmlns="http://www.w3.org/2000/svg" x="0px" y="0px" width="50" height="50" viewBox="0,0,256,256"
                                style="fill: #000000;">
                                <g fill="#82ce34" fill-rule="nonzero" stroke="none" stroke-width="1" stroke-linecap="butt" stroke-linejoin="miter" stroke-miterlimit="10" stroke-dasharray="" stroke-dashoffset="0" font-family="none" font-weight="none" font-size="none" text-anchor="none" style="mix-blend-mode: normal">
                                    <path d="M0,256v-256h256v256z" id="bgRectangle"></path>
                                </g><g fill="#ffffff" fill-rule="nonzero" stroke="none" stroke-width="1" stroke-linecap="butt" stroke-linejoin="miter" stroke-miterlimit="10" stroke-dasharray="" stroke-dashoffset="0" font-family="none" font-weight="none" font-size="none" text-anchor="none" style="mix-blend-mode: normal"><g transform="scale(10.66667,10.66667)"><path d="M20.29297,5.29297l-11.29297,11.29297l-4.29297,-4.29297l-1.41406,1.41406l5.70703,5.70703l12.70703,-12.70703z"></path>
                                </g>
                                </g>
                            </svg>
                        </div>
                    </div>
                    <h4 class="modal-title w-100">¡Operación Exitosa!</h4>
                </div>
                <div class="modal-body">
                    <p class="text-center" id="textSuccess" runat="server"></p>
                </div>
                <div class="modal-footer">
                    <a class="btn btn-success btn-block" runat="server" href="~/View/SolicitudAsignacion">OK</a>
                </div>
            </div>
        </div>
    </div>


    <div class="modal modal-error" tabindex="-1" role="dialog" id="popupError" runat="server">
        <div class="modal-dialog modal-dialog-confirm" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <div class="icon-box">
                        <div class="material-icons">
                            <img src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAADwAAAA8CAYAAAA6/NlyAAAACXBIWXMAAAsTAAALEwEAmpwYAAADh0lEQVR4nO2b/UvUYBzA7+9Ky5CiJAzne4ZXloKJlBD2RoEhhVChidALhVb+lGVBqQi+leYblb0oaEmZ+W6y7Xbb3e1uzzee/ZLXTvZs95zbzn3ggWO757vvhz377tmzOw/L7IKd1DxWJ+AKM+4ZBndIM+41DLYsWnxFAcjD/YB8nNrk4T51W1JWab6iQJX8H8RzwFfkJ5+w/GEEtgLvSyph//Vq0MN/rTpJhPPSQFmc1xVWlheAzU9zvrD0qAlIkVqanC3MHT8ESBSIhZEkAn8i07nCod7XYJRQzytnCvvOlgAgxbAw7uM7V+ow4ewUCE99ArOEp7+qMRwjLDZchXgR62ucIcwVpoOyvhK3sLKxBtyRdPsLB9pagBaBp832FubLGEDBADVhJIeAL8+xr7A8MgC0wU9XthQWrlRCohBqzthMOCcVInPfdRNX1lch/Hk8quFteuDY+Bi2EZbu3yI6U6HuF5q+oe6XRH2lezftIcwVH1Af4omE+zq1wv2dRH2RwAPnzbBeONjxDEiRh3o0/eWhXuL+wY42a4V9p4sAImFy4bG3WuHxQeL+oCjgqyq2Tjg8MWpsjjwxGiPGmLEYX95bI+yvu2goUTXZyY9a4akJw3H8dRe2WTgvDZSleePCM5OaWJGZKcNxlJVFYPP3bp9woPUumCHy45tW+Kf+/TsWgdY72yPMl2QCEv3mhBfmNPGUhV+mYqGABPzJw4kXDg10gVmU1SWt8Nqy6Xj4Hp5QYeF8GQBC5oXZP5qYiN0wHQ/nIlwqT5BwdoqpAhOVn1/QChtY1YxFZHYa2OxU+sJiYy3ETVgG/43LUQ1vixfxdi1dYa5oHygb62BX8GXBHd1PTzjY/gTsTuD5YzrC/Kk8ADn+YZdwwjLRu2aP3hfwhJ8muHDhmLjhzzSJ9XDCGhHGSys0wZMMrvjgv9rgzSB6s0hzOciz5c7c3RCZm6WajNTcGNfbRRIiv38Cm7vHuLD0sAFosx3C6nEe1BsT5o5lABJ81BPBc+nNyzSJGNIYnDt2YEmFg13t1JOIKlrjg2qjXbQ2gx1YEmFflVddSnE86nKQV19Yfke+qGZ35KFefeFEXLtWgQSeQFgSIVlAokAwpEffwI4a0nxlYVIMa/wzR740i+y2xJdlqcXL7NqVleCc8ZmNJcu6fwFgkr95rE7AFWbcMwzukGbcaxjcosXErtJ/AaCrqG0sT8NaAAAAAElFTkSuQmCC">
                        </div>
                    </div>
                    <h4 class="modal-title w-100">¡Ha Ocurrido un error!</h4>
                </div>
                <div class="modal-body">
                    <p class="text-center" id="textError" runat="server"></p>
                </div>
                <div class="modal-footer">
                    <button class="btn btn-danger btn-block" type="button" onclick="closeModal()">OK</button>
                </div>
            </div>
        </div>
    </div>


    <script src="../Scripts/script.js"></script>
    <script src="../Scripts/permissionsAssigment.js"></script>
    <script>


        function activeAsing(elemento) {

            elemento = elemento.parentNode.parentNode.parentNode;

            var id = elemento.querySelector("#Id");
            var titulo = elemento.querySelector("#Titulo");
            var detalle = elemento.querySelector("#Detalle");
            var comentario = elemento.querySelector("#Comentarios");
            var estatus = elemento.querySelector("#Estatus");
            var user = elemento.querySelector("#Username");
            var userAsig = elemento.querySelector("#UserAsig");
            var fecha = elemento.querySelector("#Fecha");
            var fechaSolicitud = elemento.querySelector("#FechaSolicitud");
            var serial = elemento.querySelector("#EquipoSerial");
            var nombre = elemento.querySelector("#TipoEquipoNombre");
            var marca = elemento.querySelector("#TipoEquipoMarca");
            var modelo = elemento.querySelector("#TipoEquipoModelo");

            var idInput = document.getElementById("<%=CodigoInfo.ClientID %>");
            var tituloInput = document.getElementById("<%=TituloInfo.ClientID %>");
            var detalleInput = document.getElementById("<%=DetalleInfo.ClientID %>");
            var estatusInput = document.getElementById("<%=EstatusInfo.ClientID %>");
            var comentarioInput = document.getElementById("<%=ComentariosInfo.ClientID %>");
            var userInput = document.getElementById("<%=UserInfo.ClientID %>");
            var userAsigInput = document.getElementById("<%=UserAsigInfo.ClientID %>");
            var tituloshowInput = document.getElementById("<%=Titulo.ClientID %>");
            var detalleshowInput = document.getElementById("<%=Detalle.ClientID %>");
            var fechaInput = document.getElementById("<%=FechaAsig.ClientID %>");
            var nombreInput = document.getElementById("<%=Nombre.ClientID %>");
            var marcaInput = document.getElementById("<%=Marca.ClientID %>");
            var modeloInput = document.getElementById("<%=Modelo.ClientID %>");
            var serialInput = document.getElementById("<%=Serial.ClientID %>");
            var comentarioshowInput = document.getElementById("<%=Comentarios.ClientID %>");
            var fechaSolicitudInput = document.getElementById("<%=Fecha.ClientID %>");

            idInput.value = id.innerHTML;
            tituloInput.value = titulo.innerHTML;
            detalleInput.value = detalle.innerHTML;
            estatusInput.value = estatus.innerHTML;
            comentarioInput.value = comentario.innerHTML;
            userInput.value = user.innerHTML;
            userAsigInput.value = userAsig.innerHTML;
            tituloshowInput.value = titulo.innerHTML;
            detalleshowInput.value = detalle.innerHTML;
            fechaInput.value = fecha.innerHTML;
            nombreInput.value = nombre.innerHTML;
            marcaInput.value = marca.innerHTML;
            modeloInput.value = modelo.innerHTML;
            serialInput.value = serial.innerHTML;
            comentarioshowInput.value = comentario.innerHTML;
            fechaSolicitudInput.value = fechaSolicitud.innerHTML;

            if (estatus.innerHTML === "PorAsignar") {
                $('#asignarModal').modal('show');
            } else {
                $('#showModal').modal('show');
            }
            
        }


        function closeModal() {
            var popup = document.getElementById("<%= popupError.ClientID %>");
            popup.style["display"] = "none";
        }


        function wait(elemento) {
            elemento = elemento.parentNode.parentNode.parentNode.parentNode;

            var id = elemento.querySelector("#Id");
            var userAsig = elemento.querySelector("#UserAsig");
            var estatus = elemento.querySelector("#Estatus");

            var idInput = document.getElementById("<%=IdWait.ClientID %>");
            var userInput = document.getElementById("<%=UserWait.ClientID %>");

            idInput.value = id.innerHTML;
            userInput.value = userAsig.innerHTML;

            if (estatus.innerHTML === "PorAsignar") {
                $('#waitModal').modal('show');
            } 
            
        }

        function decline(elemento) {
            elemento = elemento.parentNode.parentNode.parentNode.parentNode;

            var id = elemento.querySelector("#Id");
            var userAsig = elemento.querySelector("#UserAsig");
            var estatus = elemento.querySelector("#Estatus");

            var idInput = document.getElementById("<%=DeclineId.ClientID %>");
            var userInput = document.getElementById("<%=DeclineUser.ClientID %>");

            idInput.value = id.innerHTML;
            userInput.value = userAsig.innerHTML;

            if ((estatus.innerHTML === "PorAsignar") || (estatus.innerHTML === "EnEspera")) {
                $('#declineModal').modal('show');
            } 
        }
    </script>
</asp:Content>

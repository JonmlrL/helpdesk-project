<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Inicio.aspx.cs" Inherits="HelpDesk.View.Inicio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <link href="../Content/Home.css" rel="stylesheet">

  <section class="title">
        <h2>INFORMACIÓN DE SOLICITUDES DEL MES ACTUAL</h2>
    </section>

    <div class="container">
        <!-- Tarjetas -->
        <section class="articles">
            <!-- Tarjeta que muestra cantidad de registros totales en departamentos y envia a la página de departamentos-->
            <article>
                <div class="article-wrapper">
                    <figure>
                        <img src="~/img/card1Home.jpg" runat="server" alt="" />
                    </figure>
                    <div class="article-body">
                        <h2>Solicitudes Finalizadas</h2>
                        <div class="number">
                            <p runat="server" id="finalizados"></p>
                        </div>
                        <asp:UpdateProgress ID="bar1" runat="server" style="display:block">
                            <ProgressTemplate>
                                <div class="progress">
                                    <div class="progress-bar bg-success" style="width:<%: progressfinished  %>%" role="progressbar" aria-valuemin="0" aria-valuemax="100">
                                        <%: progressfinished  %>%
                                    </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>
                    </div>
                </div>
            </article>
            <!-- Tarjeta que muestra cantidad de registros totales en eempleados y envia a la página de empleados activos-->
            <article>
                <div class="article-wrapper">
                    <figure>
                        <img src="~/img/card2Home.jpg" runat="server" alt="" />
                    </figure>
                    <div class="article-body">
                        <h2>Solicitudes Pendientes</h2>
                        <div class="number">
                            <p runat="server" id="pendientes">
                            </p>
                        </div>
                         <asp:UpdateProgress ID="UpdateProgress1" runat="server" style="display:block">
                            <ProgressTemplate>
                                <div class="progress">
                                    <div class="progress-bar bg-success" style="width:<%: progresspending  %>%" role="progressbar" aria-valuemin="0" aria-valuemax="100">
                                        <%: progresspending  %>%
                                    </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>
                    </div>
                </div>
            </article>
            <!-- Tarjeta que muestra cantidad de registros totales en cargos y envia a la página de cargos-->
            <article>
                <div class="article-wrapper">
                    <figure>
                        <img src="~/img/card3Home.jpg" runat="server" alt="" />
                    </figure>
                    <div class="article-body">
                        <h2>Solicitudes en revisión</h2>
                        <div class="number">
                            <p runat="server" id="revision">
                            </p>
                        </div>
                        <asp:UpdateProgress ID="UpdateProgress2" runat="server" style="display:block">
                            <ProgressTemplate>
                                <div class="progress">
                                    <div class="progress-bar bg-success" style="width:<%: progressreview  %>%" role="progressbar" aria-valuemin="0" aria-valuemax="100">
                                        <%: progressreview  %>%
                                    </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>
                    </div>
                </div>
            </article>
            <!-- Tarjeta que muestra cantidad de registros totales en cargos y envia a la página de cargos-->
            <article>
                <div class="article-wrapper">
                    <figure>
                        <img src="~/img/card4Home.jpg" runat="server" alt="" />
                    </figure>
                    <div class="article-body">
                        <h2>Solicitudes cerradas</h2>
                        <div class="number">
                            <p runat="server" id="cerradas">
                            </p>
                        </div>
                          <asp:UpdateProgress ID="UpdateProgress3" runat="server" style="display:block">
                            <ProgressTemplate>
                                <div class="progress">
                                    <div class="progress-bar bg-success" style="width:<%: progressclose  %>%" role="progressbar" aria-valuemin="0" aria-valuemax="100">
                                        <%: progressclose  %>%
                                    </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>
                    </div>
                </div>
            </article>
            <!-- Tarjeta que muestra cantidad de registros totales en cargos y envia a la página de cargos-->
            <article>
                <div class="article-wrapper">
                    <figure>
                        <img src="~/img/card5Home.jpg" runat="server" alt="" />
                    </figure>
                    <div class="article-body">
                        <h2>Solicitudes en espera</h2>
                        <div class="number">
                            <p runat="server" id="espera">
                            </p>
                        </div>
                         <asp:UpdateProgress ID="UpdateProgress5" runat="server" style="display:block">
                            <ProgressTemplate>
                                <div class="progress">
                                    <div class="progress-bar bg-success" style="width:<%: progresswait  %>%" role="progressbar" aria-valuemin="0" aria-valuemax="100">
                                        <%: progresswait  %>%
                                    </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>
                    </div>
                </div>
            </article>
            <!-- Tarjeta que muestra cantidad de registros totales en cargos y envia a la página de cargos-->
            <article>
                <div class="article-wrapper">
                    <figure>
                        <img src="~/img/card6Home.jpg" runat="server" alt="" />
                    </figure>
                    <div class="article-body">
                        <h2>Solicitudes de asignación rechazadas</h2>
                        <div class="number">
                            <p runat="server" id="rechazadas">
                            </p>
                        </div>
                         <asp:UpdateProgress ID="UpdateProgress4" runat="server" style="display:block">
                            <ProgressTemplate>
                                <div class="progress">
                                    <div class="progress-bar bg-success" style="width:<%: progressdiscard  %>%" role="progressbar" aria-valuemin="0" aria-valuemax="100">
                                        <%: progressdiscard  %>%
                                    </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>
                    </div>
                </div>
            </article>
        </section>
    </div>
</asp:Content>

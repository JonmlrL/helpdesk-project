<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Solicitud.aspx.cs" Inherits="HelpDesk.View.Solicitud" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        body 
        {
            background: rgb(144,180,206);
            background: linear-gradient(90deg, rgba(144,180,206,1) 0%, rgba(216,238,254,1) 85%);
        }
    </style>

    <p id="permissions" style="display:none"><%: permissions  %></p>
   
    <section class="filter-request">
        <asp:Button ID="PorAsignar" runat="server" CssClass="no-button title-request" Text="Por Asignar" />
        <asp:Button ID="Asignado" runat="server" CssClass="no-button title-request" OnClick="ShowAsignados" Text="Asignado" />
        <asp:Button ID="EnEspera" runat="server" CssClass="no-button title-request" OnClick="ShowEnEspera" Text="En Espera" />
        <asp:Button ID="Finalizado" runat="server" CssClass="no-button title-request" OnClick="ShowFinalizado" Text="Finalizado" />
        <asp:Button ID="EnProceso" runat="server" CssClass="no-button title-request" OnClick="ShowCerrado" Text="Cerrado" />
        <asp:Button ID="Revision" runat="server" CssClass="no-button title-request" OnClick="ShowRevision" Text="En Revisión" />
    </section>


    <section class="request-cards">
        <article>

            <div class="add">
                <div class="no-button" onclick="activeAdd()">
                    <figure class="add-btn" data-toggle="tooltip" data-placement="left" title="Hacer una solicitud">
                        <div class="first-add" id="first-add"></div>
                        <div class="second-add rotate-second-open" id="second-add"></div>
                    </figure>
                </div>
            </div>


            <div class="container-request">
                <div class="content-request" >

<%--                            <button class="no-button card-button" type="button" onclick="showInfo(this)">--%>

<%--                                    <div class="header-request-info">
                                        <div class="estatus-request">
                                            <p id="Status" runat="server" class="title-request-pink"><%#Eval("Estatus") %></p>
                                        </div>

                                        <div class="estatus-request estatus-info img-request">
                                            <figure class="figure-request">
                                                <img width="30" height="30" src="https://img.icons8.com/ios-glyphs/30/user--v1.png" alt="user--v1" />
                                            </figure>
                                            <p id="Username" class="request-card-title username"><%#Eval("Usuario.Username") %></p>
                                        </div>
                                    </div>--%>



                         <article class="request-card">
                               <asp:Repeater runat="server" ID="Cards">
                                     <ItemTemplate>

                                        <div class="table-responsive">

                                                <HeaderTemplate>
                                                    <table class="table table-sm" id="myTable">
                                                        <tr class="title-table">
                                                            <th scope="col">TÍTULO</th>
                                                            <th scope="col">FECHA</th>
                                                          
                                                            <!-- Operaciones que pueda realizar con el registro -->
                                                            <th scope="col">ACCIONES</th>
                                                        </tr>
                                                </HeaderTemplate>



                                                <ItemTemplate>
                                                    <tr id="fila" runat="server" class="content-table">

                                                        <td class="item-table hidden-request"><p id="Id" class="hidden-request"><%#Eval("Id") %></p></td>
                                                        <td id="Nombre" class="item-table"><%#Eval("Titulo") %></td>
                                                        <td id="FechaSolicitud" class="item-table"><%#Eval("FechaSolicitud") %></td>
                                                        <td id="Sistema" class="item-table hidden-request"><%#Eval("Sistema.Descripcion") %></td>
                                                        <td id="CodEmpleado" class="item-table hidden-request"><%#Eval("Usuario.CodEmpleado") %></td>
                                                        <td id="Descripcion" class="item-table hidden-request"><%#Eval("Detalle") %></td>
                                                        <td id="Comentarios" class="item-table hidden-request"><%#Eval("Comentarios") %></td>
                                                        <td class="item-table hidden-request"><p id="Estatus" class="hidden-request"><%#Eval("Estatus") %></p></td>
                                                        <td id="Adjunto" class="item-table hidden-request"><%#Eval("Adjunto.NombreDoc") %></td>

                                                        <td class="acciones">
                                                          <div class="action-btn-request">
                                                            <div class ="no-button add-Task" onclick="check(this)" data-toggle="tooltip" data-placement="left" title="Mandar a Revisión">
                                                                <img class="figure-check" src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAB4AAAAeCAYAAAA7MK6iAAAACXBIWXMAAAsTAAALEwEAmpwYAAACkklEQVR4nGOwXfH7n+3KP//pilf8/scwsi22Wfrtv4x/2X82Qan/DAwMYMyrak6ywbwqpnD9ILNkA8rBZuO0GKQApgGG+dQsSbdY1RzDHNnAStwWswlJgxXpNx+mWrDqNx0Cm8kuLIPbYgZGJrAi2xW/qRmfEF8zMg1Ci/nUrfDGqUHr8f+Sbhn/ueX1/jNz8oExiA0SM2g7gTfO+TVscFuMC5tOuvlf0MAdI8GgYwFth//GfVdIz062WLBm8er/TOxccMO5pDX+q2fP/28y8QYYq2XN+88ppQ6XZ2bn/q9VvIYyi1VSp8HjHYQF9Vz/Wy/6hKEOJAaSg/uekem/aup08izWyF+KYikLt+B/y7mv4PI2y76DMYwPkgOpQbZco2A5aRYbdV9ACV4QlvLIgcur5y4Cy4OCVSNvCVxcyiMbRQ9IjVHPReIt5lU2wUg4aplz4PKs/GJwcVZ+cbg4SA26Ph4lY+It5lEywrQ4YzZcnkNcGS7OKamKsDhjNmUW6zcf+c/IzIJigKRbJkK+6RDYcSAMUgsTB+VnZD0gMwxaj5GWuBQiW1AMARUWFrOf40ypFrOegdUg61GM7iAvO0m6pqMYxK9l/99qwXsMdSAxkByuECK9AFnx+79cSO1/BkZGuIEc4krg/G3ccwmMQWyQGCIbMf6XC6nDX96vILLI1GvY/59LRotgkQlSA1JLyDxbdItBLQdQVsKu+Nd/3Zqd/8Ud4v9zSqr9Z+bgAWMQGyQGkgOpwaYXlAhRWjKDplpkGCiL2YVlwIqIiicisV79PmjTRxa3xXJB1RgJBmec48HYSj65kFrcFoNqG7ngmv/sInKIvIvcciASg1oyMP3sovLg7GWDVJMNnga97UiwGADg6Jyk8cvm9gAAAABJRU5ErkJggg==">
                                                            </div>

                                                            <div class="no-button add-Task" onclick="calificar(this)" data-toggle="tooltip" data-placement="top" title="Calificar solicitud">
                                                                <img class="figure-score" src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAB4AAAAeCAYAAAA7MK6iAAAACXBIWXMAAAsTAAALEwEAmpwYAAABqElEQVR4nOWW20sCQRTG/f+fekjpSgRFb0aStIkl2YsX1PWWke2aKaTilqbmbdcT34Rd3F1lR8aIPjgwzOw5v9m5fLuutdMk/Ua4/hx44zzNYqXgvcs8Dcc6C7RXBpZLDZoK7ZWAPZLM3nQqtD1SWjw4lKvQrNAnHPzc6ZvAL92BWLA3WiQ7eSNFcWCl1rIFY4wb7JFkOggX2JtJqQe6ylcpVqxR7rHJCk8mE1swxvAMnkUOclEDtVATtS3Bh+ECjXWDRGmsG2wCJrAvrpBoncQU66VOqnVh0KRan3+4gpkyGXP20qmw91b33PJUH0fvf7gTr0a6wbbQ0XXCQej0R9zQ7mBER9e3fPd49yJHmoVTLRJykLuUgRSqmmPwTUVb3rnavaFjcKs3WA68HcwSr3aCWX6wP1HiBvsTKj84pX79acyq/TZkYSfkcoPrrZ6pIMwlVWqQW5Jp/UymyN0T6YbZcJDLBXZLssnByo1X2g+Zf+7Qh7HZCaKGY/BWIENTLoxk0Z59nAn103RglZuBDN9S++IK89l5M7daKeR8/xI5BosM178DvwPmXdONz/kp2QAAAABJRU5ErkJggg==">
                                                            </div>

                                                            <div id="statusBtn" class="no-button add-Task btnStatus" onclick="status(this)" data-toggle="tooltip" data-placement="top" title="<%: tooltip  %>">
                                                                <img class="figure-change-status" src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAB4AAAAeCAYAAAA7MK6iAAAACXBIWXMAAAsTAAALEwEAmpwYAAAAiklEQVR4nGPgdEj/TyreceLyfxjYevQiyfo5HdL/M5Cj6dzNh/87Fm8DYxCbrhZn9ywB41GLOUeD2mE0caWPZqf00QLk/2iRyTlaSfSMVovpo9Xi/+HR2Nty9CK8eQti081iTipghiFlcWb34v9zNx8C47SOBfSz+NzNh/+PXLwNxnRv0HcM1VQNAEdKj3JMEf9cAAAAAElFTkSuQmCC">
                                                            </div>

                                                            <di6v id="taskBtn" class="no-button add-Task btnTask" onclick="activeTask(this)" data-toggle="tooltip" data-placement="top" title="Actividad">
                                                                <img class="figure-add-task" src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAB4AAAAeCAYAAAA7MK6iAAAACXBIWXMAAAsTAAALEwEAmpwYAAABWUlEQVR4nO3WsU7DMBAA0PwcQ76BCBYYOsFGFCQWBmCDCRYYGAhdQEKC8jWoCNpCk2BMK9wh1lVnZCcqtLEjOwNw0kmW1eTpzo56HllaB6P0WzBp3wPP3oGnBFjcEXum7/FMH5hcdmA2WHznHuYpEdhoYx9GmwdijXt2YL9o57xAVMI/RdUxeLrtrBvzjsFb3M69Yi95q0T4MFO/x6OQlWvDMsp74+hoIY7oODqsfA8xhevkP0xst5oGIeTdHvCnAdDV7eZa/XncVs/kj333MA1Ckbhm5zdf8MOzW5gGIfCXVKTEsXK5dgLT5S3g/WHxDb9mQFcit58TnUEbgSmig0QLtQZTQ9Qa/LG2Iy6SQkuXyilM8I9i9+TbTXYKs7NrBWHlOqgVOO/2gJ1eaWFOWk1+LcxLk2RdVE2gicHow2KLw97FrT5M/JbAZeV1AisVqMl4SxpI78/BU0qbT4qsg+VuAAAAAElFTkSuQmCC">
                                                            </di6v>

                                                            <button class="no-button card-button" type="button" onclick="showInfo(this)" data-toggle="tooltip" data-placement="bottom" title="Detalles"></button>

                                                            <div id="passinfoBtn" class="no-button add-Task btnStatus" onclick="showInfo(this)" data-toggle="tooltip" data-placement="bottom" title="Detalles">
                                                                <img class="figure-pass-info" src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAB4AAAAeCAYAAAA7MK6iAAAACXBIWXMAAAsTAAALEwEAmpwYAAAAIGNIUk0AAHolAACAgwAA+f8AAIDpAAB1MAAA6mAAADqYAAAXb5JfxUYAAAJHSURBVHjaYkh81vB/IDDDqMWjFtPcYglLhf8cQlz/OYS5UbC4mdz/8PPFKJp0s6wx1Qpx/edVEPrvuTaBNItVwgz+MzAwYMUi+lL/o66WwTVZdfrgVMsuyPXfZ2sq8RbHP6r7r+ivg9NACQv5/zG3q+AaTWvdcKrlEOb+77s9jfg4jrtf81/WRQ2ngdKOKiiWG1c641TLJcH3P/BANvGJK+Z21X9pe2WcBsq6qP2Pe1ADV69fYIdTLa+C0P+Q4/nEp+qYm5X/JSzkcRqo6K/zP+FxHVy9VrI5TrUC6mL/Q08VEJ+doq6W/RcxkMZpoFqk0f/Ep/Vw9RpxJjjVCmqKY+QMvPk4/HzxfwF1MZwGqseaoFiOL2eIGsv8j7pWTnwBEnGh5L+QlgROA/VybOBqE57U/1cK1MWpVtJGkXiLo66V/xfWlcRpmHaaJYp61XDcvhYzkSXO4sjLpXgtVQnV/x//qI6oeBbSlvgfcbGEsMXRNyr+i5nI4jRIOVgPJWVrp1rgVMuvLPI/7Ewh4cQVd68ab16Wc9f4H/+wFlF2Z9vgVMunIPQ/+Egu4ewUd6/6v6wr7tJLyk75f+wdROllWOqIUy23NP//oMM5hAuQ+Ed1/xV8tHCX11YK/6NvVMDVmzd54C6vRbj/++1KJ1xkJjypJ5gPo68j8qFFiydOtWz8nP+9NyYRV0mox+IveZBTpE1/AE61rLzs/z3XJRJfLYqZykEqdzQsaiiNUdZqp1n+ZxfEVMsjK/DfbVnMaJtr1OIRajFgAHyJ6T88v5QPAAAAAElFTkSuQmCC">
                                                            </div>
                                                        </div>
                                                      </td>
                                                        <%--<td class="acciones">
                                                            <!-- Botón que abre el modal y llena los campos para actualizar el registro -->
                                                            <button id="updateBtn" type="button" onclick="actualizar(this)" class="btn  btn-secondary btn-actualizar" data-toggle="tooltip" data-placement="top" title="Modificar equipo">
                                                                <img width="30" height="30" src="https://img.icons8.com/ios-glyphs/30/pencil--v1.png" alt="pencil--v1" /></button>
                                                            <!-- Botón que abre el modal y desactiva el registro -->
                                                            <button id="eliminarBtn" type="button" onclick="eliminar(this)" class="btn  btn-secondary btn-eliminar" data-toggle="tooltip" data-placement="top" title="Eliminar equipo">
                                                                 <img width="30" height="30" src="https://img.icons8.com/ios-glyphs/30/trash--v1.png" alt="trash--v1"/></button>
                                                        </td>--%>
<%--                                                        <td class="hidden-request"><%#Eval("TIPOEQUIPO.Id") %></td>--%>
                                                    </tr>
                                                </ItemTemplate>

                                                <FooterTemplate>
                                                    </table>
                                                </FooterTemplate>
                                        </div>


<%--
                                    <table id="mainactividades">
                                            <ItemTemplate>
                                                <tr>
                                                    <td>
                                                        <p id="FechaSolicitud" class="request-card-text"><%#Eval("FechaSolicitud") %></p>
                                                    </td>

                                                    <td>
                                                        <p id="Nombre" class="request-card-text"><%#Eval("Titulo") %></p>
                                                    </td>
                                                </tr>
                                            </ItemTemplate>
                                    </table>--%>



<%--                                    <p class="request-card-title">Asunto</p>--%>
<%--                                    <p id="Id" class="hidden-request"><%#Eval("Id") %></p>--%>
<%--                                    <p id="Nombre" class="request-card-text"><%#Eval("Titulo") %></p>--%>
<%--                                    <p class="request-card-title">Fecha de Solicitud</p>--%>
<%--                                    <p id="FechaSolicitud" class="request-card-text"><%#Eval("FechaSolicitud") %></p>--%>
<%--                                    <p id="Sistema" class="hidden-request"><%#Eval("Sistema.Descripcion") %></p>--%>
<%--                                    <p id="CodEmpleado" class="hidden-request"><%#Eval("Usuario.CodEmpleado") %></p>--%>
<%--                                    <p id="Descripcion" class="hidden-request"><%#Eval("Detalle") %></p>--%>
<%--                                    <p id="Comentarios" class="hidden-request"><%#Eval("Comentarios") %></p>--%>
<%--                                    <p id="Estatus" class="hidden-request"><%#Eval("Estatus") %></p>--%>
<%--                                    <a id="Adjunto" class="hidden-request" style="display: none;" href="<%#Eval("Adjunto.NombreDoc") %>"><%#Eval("Adjunto.NombreDoc") %></a>--%>
                                    
                                    <div class="action-btn-request">
                                        <div class ="no-button add-Task" onclick="check(this)" data-toggle="tooltip" data-placement="left" title="Mandar a Revisión">
                                            <img class="figure-check" src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAB4AAAAeCAYAAAA7MK6iAAAACXBIWXMAAAsTAAALEwEAmpwYAAACkklEQVR4nGOwXfH7n+3KP//pilf8/scwsi22Wfrtv4x/2X82Qan/DAwMYMyrak6ywbwqpnD9ILNkA8rBZuO0GKQApgGG+dQsSbdY1RzDHNnAStwWswlJgxXpNx+mWrDqNx0Cm8kuLIPbYgZGJrAi2xW/qRmfEF8zMg1Ci/nUrfDGqUHr8f+Sbhn/ueX1/jNz8oExiA0SM2g7gTfO+TVscFuMC5tOuvlf0MAdI8GgYwFth//GfVdIz062WLBm8er/TOxccMO5pDX+q2fP/28y8QYYq2XN+88ppQ6XZ2bn/q9VvIYyi1VSp8HjHYQF9Vz/Wy/6hKEOJAaSg/uekem/aup08izWyF+KYikLt+B/y7mv4PI2y76DMYwPkgOpQbZco2A5aRYbdV9ACV4QlvLIgcur5y4Cy4OCVSNvCVxcyiMbRQ9IjVHPReIt5lU2wUg4aplz4PKs/GJwcVZ+cbg4SA26Ph4lY+It5lEywrQ4YzZcnkNcGS7OKamKsDhjNmUW6zcf+c/IzIJigKRbJkK+6RDYcSAMUgsTB+VnZD0gMwxaj5GWuBQiW1AMARUWFrOf40ypFrOegdUg61GM7iAvO0m6pqMYxK9l/99qwXsMdSAxkByuECK9AFnx+79cSO1/BkZGuIEc4krg/G3ccwmMQWyQGCIbMf6XC6nDX96vILLI1GvY/59LRotgkQlSA1JLyDxbdItBLQdQVsKu+Nd/3Zqd/8Ud4v9zSqr9Z+bgAWMQGyQGkgOpwaYXlAhRWjKDplpkGCiL2YVlwIqIiicisV79PmjTRxa3xXJB1RgJBmec48HYSj65kFrcFoNqG7ngmv/sInKIvIvcciASg1oyMP3sovLg7GWDVJMNnga97UiwGADg6Jyk8cvm9gAAAABJRU5ErkJggg==">
                                        </div>

                                        <div class="no-button add-Task" onclick="calificar(this)" data-toggle="tooltip" data-placement="top" title="Calificar solicitud">
                                            <img class="figure-score" src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAB4AAAAeCAYAAAA7MK6iAAAACXBIWXMAAAsTAAALEwEAmpwYAAABqElEQVR4nOWW20sCQRTG/f+fekjpSgRFb0aStIkl2YsX1PWWke2aKaTilqbmbdcT34Rd3F1lR8aIPjgwzOw5v9m5fLuutdMk/Ua4/hx44zzNYqXgvcs8Dcc6C7RXBpZLDZoK7ZWAPZLM3nQqtD1SWjw4lKvQrNAnHPzc6ZvAL92BWLA3WiQ7eSNFcWCl1rIFY4wb7JFkOggX2JtJqQe6ylcpVqxR7rHJCk8mE1swxvAMnkUOclEDtVATtS3Bh+ECjXWDRGmsG2wCJrAvrpBoncQU66VOqnVh0KRan3+4gpkyGXP20qmw91b33PJUH0fvf7gTr0a6wbbQ0XXCQej0R9zQ7mBER9e3fPd49yJHmoVTLRJykLuUgRSqmmPwTUVb3rnavaFjcKs3WA68HcwSr3aCWX6wP1HiBvsTKj84pX79acyq/TZkYSfkcoPrrZ6pIMwlVWqQW5Jp/UymyN0T6YbZcJDLBXZLssnByo1X2g+Zf+7Qh7HZCaKGY/BWIENTLoxk0Z59nAn103RglZuBDN9S++IK89l5M7daKeR8/xI5BosM178DvwPmXdONz/kp2QAAAABJRU5ErkJggg==">
                                        </div>

                                        <div id="statusBtn" class="no-button add-Task btnStatus" onclick="status(this)" data-toggle="tooltip" data-placement="top" title="<%: tooltip  %>">
                                            <img class="figure-change-status" src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAB4AAAAeCAYAAAA7MK6iAAAACXBIWXMAAAsTAAALEwEAmpwYAAAAiklEQVR4nGPgdEj/TyreceLyfxjYevQiyfo5HdL/M5Cj6dzNh/87Fm8DYxCbrhZn9ywB41GLOUeD2mE0caWPZqf00QLk/2iRyTlaSfSMVovpo9Xi/+HR2Nty9CK8eQti081iTipghiFlcWb34v9zNx8C47SOBfSz+NzNh/+PXLwNxnRv0HcM1VQNAEdKj3JMEf9cAAAAAElFTkSuQmCC">
                                        </div>

                                        <di6v id="taskBtn" class="no-button add-Task btnTask" onclick="activeTask(this)" data-toggle="tooltip" data-placement="top" title="Actividad">
                                            <img class="figure-add-task" src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAB4AAAAeCAYAAAA7MK6iAAAACXBIWXMAAAsTAAALEwEAmpwYAAABWUlEQVR4nO3WsU7DMBAA0PwcQ76BCBYYOsFGFCQWBmCDCRYYGAhdQEKC8jWoCNpCk2BMK9wh1lVnZCcqtLEjOwNw0kmW1eTpzo56HllaB6P0WzBp3wPP3oGnBFjcEXum7/FMH5hcdmA2WHznHuYpEdhoYx9GmwdijXt2YL9o57xAVMI/RdUxeLrtrBvzjsFb3M69Yi95q0T4MFO/x6OQlWvDMsp74+hoIY7oODqsfA8xhevkP0xst5oGIeTdHvCnAdDV7eZa/XncVs/kj333MA1Ckbhm5zdf8MOzW5gGIfCXVKTEsXK5dgLT5S3g/WHxDb9mQFcit58TnUEbgSmig0QLtQZTQ9Qa/LG2Iy6SQkuXyilM8I9i9+TbTXYKs7NrBWHlOqgVOO/2gJ1eaWFOWk1+LcxLk2RdVE2gicHow2KLw97FrT5M/JbAZeV1AisVqMl4SxpI78/BU0qbT4qsg+VuAAAAAElFTkSuQmCC">
                                        </di6v>

                                                            <div id="passinfoBtn" class="no-button add-Task btnStatus" onclick="showInfo(this)" data-toggle="tooltip" data-placement="bottom" title="Detalles">
                                                                <img class="figure-pass-info" src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAB4AAAAeCAYAAAA7MK6iAAAACXBIWXMAAAsTAAALEwEAmpwYAAAAIGNIUk0AAHolAACAgwAA+f8AAIDpAAB1MAAA6mAAADqYAAAXb5JfxUYAAAJHSURBVHjaYkh81vB/IDDDqMWjFtPcYglLhf8cQlz/OYS5UbC4mdz/8PPFKJp0s6wx1Qpx/edVEPrvuTaBNItVwgz+MzAwYMUi+lL/o66WwTVZdfrgVMsuyPXfZ2sq8RbHP6r7r+ivg9NACQv5/zG3q+AaTWvdcKrlEOb+77s9jfg4jrtf81/WRQ2ngdKOKiiWG1c641TLJcH3P/BANvGJK+Z21X9pe2WcBsq6qP2Pe1ADV69fYIdTLa+C0P+Q4/nEp+qYm5X/JSzkcRqo6K/zP+FxHVy9VrI5TrUC6mL/Q08VEJ+doq6W/RcxkMZpoFqk0f/Ep/Vw9RpxJjjVCmqKY+QMvPk4/HzxfwF1MZwGqseaoFiOL2eIGsv8j7pWTnwBEnGh5L+QlgROA/VybOBqE57U/1cK1MWpVtJGkXiLo66V/xfWlcRpmHaaJYp61XDcvhYzkSXO4sjLpXgtVQnV/x//qI6oeBbSlvgfcbGEsMXRNyr+i5nI4jRIOVgPJWVrp1rgVMuvLPI/7Ewh4cQVd68ab16Wc9f4H/+wFlF2Z9vgVMunIPQ/+Egu4ewUd6/6v6wr7tJLyk75f+wdROllWOqIUy23NP//oMM5hAuQ+Ed1/xV8tHCX11YK/6NvVMDVmzd54C6vRbj/++1KJ1xkJjypJ5gPo68j8qFFiydOtWz8nP+9NyYRV0mox+IveZBTpE1/AE61rLzs/z3XJRJfLYqZykEqdzQsaiiNUdZqp1n+ZxfEVMsjK/DfbVnMaJtr1OIRajFgAHyJ6T88v5QPAAAAAElFTkSuQmCC">
                                                            </div>
                                    </div>



                                    <table id="actividades">
                                        <asp:Repeater ID="ActivitiesList" runat="server" DataSource='<%#Eval("Actividades")%>'>
                                            <ItemTemplate>
                                                <tr>
                                                    <td>
                                                        <p id="FechaActividad" class="hidden-request tableactivity"><%#Eval("Fecha") %></p>
                                                    </td>

                                                    <td>
                                                        <p id="EstatusActividad" class="hidden-request tableactivity"><%#Eval("Estatus") %></p>
                                                    </td>

                                                    <td>
                                                        <p id="NombreActividad" class="hidden-request tableactivity"><%#Eval("Nombre") %></p>
                                                    </td>

                                                    <td>
                                                        <p id="DescripcionActividad" class="hidden-request tableactivity"><%#Eval("Descripcion") %></p>
                                                    </td>

                                                    <td>
                                                        <p id="UsuarioActividad" class="hidden-request tableactivity"><%#Eval("Usuario.Username") %></p>
                                                    </td>

                                                    <td>
                                                        <p id="TiempoCulminacion" class="hidden-request tableactivity"><%#Eval("TiempoCulminacion") %></p>
                                                    </td>
                                                </tr>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </table>


<%--                            </button>--%>
                        </ItemTemplate>
                    </asp:Repeater>
                </article>
             </div>
          </div>
      </article>





        
        <article class="article-request-info">
            <div class="request-info">
                
                <div class="header-request-info">
                    <h4 id="NombreInfo" class="request-info-title">Información</h4>
                    <div class="estatus-request estatus-info">
                        <p id="EstatusInfo" class="title-request-pink"></p>
                    </div>
                </div>

                <div class="info-request">
                    <div>
                        <p id="UsuarioInfo" class="hidden-request"></p>
                        <p id="CodigoInfo"></p>
                        <p id="FechaSolicitudInfo"></p>
                        <p id="DescripcionInfo"></p>
                        <p id="ComentariosInfo"></p>
                        <p id="SistemaInfo"></p>
                        <a id="LinkAdjunto" href="#" target="_blank" class="link-file">Archivo</a>
                    </div>

                    <div class="table-activity">
                        <h4 class="request-info-title" id="activities-title"></h4>
                        <table class="table table-sm" id="ActivitiesShow">
                            <thead id="header-info">
                            </thead>
                            <tbody id="info-body">
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>

        </article>
    </section>

    <div class="modal modal-delete" id="statusRequest" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <div class="icon-box">
                        <div class="material-icons">
                            <svg xmlns="http://www.w3.org/2000/svg" x="0px" y="0px" width="96" height="96" viewBox="0,0,256,256"
                                style="fill: #000000;">
                                <g fill="#ffffff" fill-rule="nonzero" stroke="none" stroke-width="1" stroke-linecap="butt" stroke-linejoin="miter" stroke-miterlimit="10" stroke-dasharray="" stroke-dashoffset="0" font-family="none" font-weight="none" font-size="none" text-anchor="none" style="mix-blend-mode: normal">
                                    <path d="M0,256v-256h256v256z" id="bgRectangle"></path>
                                </g><g fill="#f15e5e" fill-rule="nonzero" stroke="none" stroke-width="1" stroke-linecap="butt" stroke-linejoin="miter" stroke-miterlimit="10" stroke-dasharray="" stroke-dashoffset="0" font-family="none" font-weight="none" font-size="none" text-anchor="none" style="mix-blend-mode: normal"><g transform="scale(4,4)"><path d="M32,10c-12.15,0 -22,9.85 -22,22c0,12.15 9.85,22 22,22c12.15,0 22,-9.85 22,-22c0,-12.15 -9.85,-22 -22,-22zM32,14c9.941,0 18,8.059 18,18c0,9.941 -8.059,18 -18,18c-9.941,0 -18,-8.059 -18,-18c0,-9.941 8.059,-18 18,-18zM25.63672,23.63672c-0.51175,0 -1.02356,0.19544 -1.41406,0.58594c-0.781,0.781 -0.781,2.04712 0,2.82813l4.94922,4.94922l-4.94922,4.94922c-0.781,0.781 -0.781,2.04713 0,2.82813c0.781,0.781 2.04712,0.781 2.82813,0l4.94922,-4.94922l4.94922,4.94922c0.781,0.781 2.04713,0.781 2.82813,0c0.781,-0.781 0.781,-2.04713 0,-2.82812l-4.94922,-4.94922l4.94922,-4.94922c0.781,-0.781 0.781,-2.04713 0,-2.82812c-0.781,-0.781 -2.04713,-0.781 -2.82812,0l-4.94922,4.94922l-4.94922,-4.94922c-0.3905,-0.3905 -0.90231,-0.58594 -1.41406,-0.58594z"></path>
                                </g>
                                </g>
                            </svg>
                        </div>
                    </div>
                    <h4 class="modal-title w-100"><%: message  %></h4>
                </div>
                <div class="modal-body">
                    <p class="text-center">Una vez que cambie el estado, será público para todos</p>
                    <asp:HiddenField ID="id" runat="server" />
                    <asp:HiddenField ID="status" runat="server" />
                </div>
                <div class="modal-footer">
                    <asp:Button ID="Button6" runat="server" CssClass="btn btn-danger" Text="OK" OnClick="ChangeStatus" />
                    <button type="button" class="btn btn-secondary btn-close" data-dismiss="modal">Cerrar</button>
                </div>
            </div>
        </div>
    </div>

    <div class="modal" id="reporteModal" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                
                <div class="modal-header">
                    <h4 class="modal-title w-100 title-rquest-type">¿Qué está reportando?</h4>
                </div>

                <div class="modal-body input-modal reporteModal">
                    <div class="type-card" onclick="activeAddDevice()">
                        <img src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAGQAAABkCAYAAABw4pVUAAAACXBIWXMAAAsTAAALEwEAmpwYAAAD+UlEQVR4nO2dOYgUQRSGW0E00ETxQDFYQUwEBfGaqnE3EDxSTdVAEdntV/3erosGwkYaaGqiIAaKioJnYqCYaWKqKAYKiq54oAse4LHSCjs1PTvTPXY785z5P+isaqr6ffVeHzPUBAEAAAAAAAAAKKQcDvUYJ1ct8Zh1Mo5DsseAeMyQXIljWIgMy7zEOP4ACZJrIcYxLESKIb4BGVJMVSC+lj9DUKbGC1yQH/NniJPvlbST77k/sMswRccPQvIBIcqAEGVAiDIgRBkQogwIUQaEKANClAEhyoAQZUCIMiBEGRCiDAhRBoQoA0KUASHKgBBlQIgyIEQZEKIMCFEGhCgDQpQBIcqAEGVAiDIgRBkQogwIUQaEKANClAEhyoAQZUCIMiBEGRCiDAhRBoQoA0KUASHKgBBlQIgyIEQZEKIMCFEGhCgDQjpdiCV+hz0XpZAt/gzxmyIMX4IQKWoTzIv5hZDchBApKEPkZi4ZlmhuVQ0k/gY50myZmojZ71gSzf1rIWXiPYmU29GofbyDc2JFcNBhGBJOxORyw/aR7KzeUFl2F7KJcmx69cDAnLqNR0amWidv/cFLUbQy6DBKUbQyIeRdfO712q8TmZ2oLNf/auDe/v6ZxvEXT8itIif63zJSu/BMKCsadTFObnsZ8rU0PDyr6XEt8fZEqoXNpHJcvoIOxSRLs+OoUXtLTH77spNtTQ9qnZz1PuRneXBwcTOT7KqDGl9H1oksimPoVZszTclYtXfvNOv4fWVQvp8qkGS0e4XIaGp8HN/34vk+jnFmITbkjf6AJpRDGQZ81vbAuPYchuRpWnziGFb1C3ljdiFOjvud1zu3PLUPyebulMLPylG0KS0+cQwTfY9n9THFOHk+0ZH4SdaOoDHG8WMvri/iWGf4eyNZU5WOjo+mdgKZsE6OJSrP6gyd+IjfqUyDpaDNmCjqy13no6iv3edhQzaJa8/h1E6G5GElrWRUw8OdJbmTu9aT3Gn3ecSxNI5fedXnQcP2G5xbmjiRE0EHZIdVlCWG+KQ/p1IULavf2PHBqhMIoy1BJ2SH05MlJSdbE3M6ULexdXzPuwsY6901MqOls+0CNhNNj/8czBNyd9KGvf37F1jiH5ULDp9v+Wy7BEt8wVv4P0oDwwtrGhnigepU4s9/Xp/gsEXH4Hdsq8ppf+OHFhzjLY0ByaPaNHLyCSKkXYvxU5qQnyhV/I/LdeV1fBYhtQ1AoaTGG0JaC4QoA0L+NyH+Sy9c1LkFz1/+d+zycjIhp3HbK+267T1VI2Stc/Ot49eQIi2VEWfH+n1D8yata+VwqMc4OffnFyR4ZWL/ZQxIRuOfA8WJUNBlCQAAAAAABPX4BV8kV/2O9po9AAAAAElFTkSuQmCC" />
                        <p>Fallas en equipos físicos, red, entre otros.</p>
                    </div>

                    <div class="type-card" onclick="activeAddSistema()">
                        <img src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAFoAAABaCAYAAAA4qEECAAAACXBIWXMAAAsTAAALEwEAmpwYAAADV0lEQVR4nO2aT27UMBSHUwQUWCAOwAnYVoIyNpoFEswt2M2K9+LHBljlAoAoINQWzgHcALorR6jUJf9KW9g1yNNuaJNpnLiOx/P7pC5jO988/+LazjIAAAAAAAAAAACAOWL4oLik2OSKzYYis6dZSvxJaV0oki/6ofCIaLGbZKLriuQrxMopxWU2rav2lQzJZfMiM5utKtvGBSpZ3GKSDLURvQHR4vg9Mp9biJZdiBYn0daZs2hIllarK4jmMMtSiGaILlOKKVQ0Q3TZdxWiorl/cYgO7l8qMpohuuy74lDR3L8kRAfPYUY7N5QoGqLDANGBgOhAQHQg5k90UZzro9u5EH2jKC4qNm8ndyvY/NVk3i+Nx1dCjmEuRGuSlxVjWws6htRFL43HFzTLTsXYdkKOI2rRI6JFO+U1y74m80eRWXed8opkuWpciuRn3TO2D8XyzvY56ZvlTddrXFGL1mxWT7ZpVl3aUGyeVIpm83HKu6x17XdmRA/I3NMsB13vQiiST5VjI3lc/0zl5cwDO6akRN8kuqpJtmoq8VeWZQtN87n2Yk+e36p5bKEm0+2Ps2XHloxoRWa9rj3FZqVrPmsyv4dFcb72OTYrtf2TWU9CtOZHd6si40jQ9jDPrzVtS5E8rRnXh7YzajI2ktFMi/b9gqpFPp/FDx6d6MmSqqYd7fgPho0GGxGO+dw8whwjJBrRvitokOe3qzNedu1HMvQMi0L0WWSiapnPZ1UAUYj2GRk+8tklQpqOr3fRviPDVz77nnFJih54yGcX0Xfy/P5sRIfHr7vPfG4Wbc32QKIQHdP6OemPoc8XGnrMZx+REZ1oXxEy8JjPPldDUYn2ESEqsvVzlKJ9vKDykM/Jbyp13SZdarf/fLJ/llddIyzpjX/Vcv/5GAu1H9PUNv7bHmW1OR+s4uhANv2jrGmHs9Omrq/1c3V0JXo4a7FH/Pao/6jC9q2AZZHLWQ32CkHXfP7vusFhn3uazGt72ylLVfQxTj2Q1Wx+VIxhxyGfnftMUfSpKJIXFR/CZ1kEJCV6ZG82Hcr+psl8V2yed53yvkhKdMxAdCAgOhAQHQiIDgREpyIafzLVAURzmCKBaIboMqU4QkUzRJdzXdEAAAAAAAAAAAAA2ezxDwhf7oyW5xnJAAAAAElFTkSuQmCC" />
                        <p>Fallas en sistema.</p>
                    </div>
                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary close-modal" data-dismiss="modal" onclick="active()">Cerrar</button>
                </div>
            </div>
        </div>
    </div>


    <div class="modal" id="addModalSistema" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <div class="icon-box">
                        <div class="material-icons">
                            <img class="img-add-app" runat="server" src="~/img/add-img.jpg" />
                        </div>
                    </div>
                    <h4 class="modal-title w-100 modal-tittle-actions">Realizar Solicitud</h4>
                </div>

                <div class="modal-body input-modal">
                    <div>
                        <p class="title-text">Titulo</p>
                        <asp:TextBox ID="Titulo" CssClass="input-text" runat="server"></asp:TextBox>
                    </div>
                    
                    <div>
                        <p class="title-text">Detalle</p>
                        <asp:TextBox ID="Detalle" CssClass="input-text" runat="server"></asp:TextBox>
                    </div>

                    <div>
                        <p class="title-text">Comentarios</p>
                        <asp:TextBox ID="Comentarios" CssClass="input-text" Text="Ninguno" runat="server"></asp:TextBox>
                    </div>

                    <div>
                        <p class="title-text">Sistema</p>
                        <asp:DropDownList ID="Sistema" runat="server" CssClass="input-text"></asp:DropDownList>
                    </div>
                </div>

                <div class="modal-footer">
                    <asp:Button ID="Button1" runat="server" Text="OK" OnClick="AddRequest" CssClass="btn-modal" />
                    <button type="button" class="btn btn-secondary close-modal" data-dismiss="modal" onclick="active()">Regresar</button>
                </div>
            </div>
        </div>
    </div>

    <div class="modal" id="addModalDevice" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <div class="icon-box">
                        <div class="material-icons">
                            <img class="img-add-app" runat="server" src="~/img/app-img.jpg" />
                        </div>
                    </div>
                    <h4 class="modal-title w-100 modal-tittle-actions">Realizar Solicitud</h4>
                </div>

                <div class="modal-body input-modal">
                    <div>
                        <p class="title-text">Titulo</p>
                        <asp:TextBox ID="TituloDevice" CssClass="input-text" runat="server"></asp:TextBox>
                    </div>

                    <div>
                        <p class="title-text">Detalle</p>
                        <asp:TextBox ID="DetalleDevice" CssClass="input-text" runat="server"></asp:TextBox>
                    </div>

                    <div>
                        <p class="title-text">Comentarios</p>
                        <asp:TextBox ID="ComentariosDevice" CssClass="input-text" Text="Ninguno" runat="server"></asp:TextBox>
                    </div>
                </div>

                <div class="modal-footer">
                    <asp:Button ID="Button5" runat="server" Text="OK" OnClick="AddRequestDevice" CssClass="btn-modal" />
                    <button type="button" class="btn btn-secondary close-modal" data-dismiss="modal" onclick="active()">Regresar</button>
                </div>
            </div>
        </div>
    </div>


    <div class="modal" id="addTaskModal" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <div class="icon-box">
                        <div class="material-icons">
                            <img class="img-add-app" runat="server" src="~/img/app-img.jpg" />
                        </div>
                    </div>
                    <h4 class="modal-title w-100 modal-tittle-actions">Añadir Actividad</h4>
                </div>

                <div class="modal-body input-modal">
                    <div>
                        <p class="title-text">Nombre</p>
                        <asp:TextBox ID="Nombre" CssClass="input-text" runat="server"></asp:TextBox>
                    </div>

                    <div>
                        <p class="title-text">Descripción</p>
                        <asp:TextBox ID="Descripcion" CssClass="input-text" runat="server"></asp:TextBox>
                    </div>

                    <div>
                        <p class="title-text">Tiempo estimado de espera en horas</p>
                        <input id="tiempoEstimado" type="number" class="input-text" runat="server" />
                    </div>

                    <div>
                        <p class="title-text">Responsable</p>
                        <asp:DropDownList ID="Users" runat="server" CssClass="input-text"></asp:DropDownList>
                    </div>
                    <asp:HiddenField ID="IdSolicitud" runat="server" />
                    <asp:HiddenField ID="UsuarioSolicitud" runat="server" />
                </div>

                <div class="modal-footer">
                    <asp:Button ID="Button2" runat="server" Text="OK" OnClick="AddActivity" CssClass="btn-modal" />
                    <button type="button" class="btn btn-secondary close-modal" data-dismiss="modal">Cerrar</button>
                </div>
            </div>
        </div>
    </div>

     <div class="modal" id="starsModal" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <div class="icon-box">
                        <div class="material-icons">
                            <img class="img-add-app" runat="server" src="~/img/app-img.jpg" />
                        </div>
                    </div>
                    <h4 class="modal-title w-100 modal-tittle-actions">Calificar Solicitud</h4>
                </div>

                <div class="modal-body input-modal">
                    <asp:Panel ID="StarsPanel" runat="server" CssClass="stars">
                        <asp:RadioButton ID="star5" GroupName="starsGroup" runat="server" class="star input-radio" Text="5"/>
                        <asp:Label ID="Labelstar5" AssociatedControlID="star5" CssClass="star star5" runat="server" Text="☆" />
                        <asp:RadioButton ID="star4" GroupName="starsGroup" runat="server" class="star input-radio" Text="4"/>
                        <asp:Label ID="Labelstar4" AssociatedControlID="star4" CssClass="star star" runat="server" Text="☆"/>
                        <asp:RadioButton ID="star3" GroupName="starsGroup" runat="server" class="star input-radio" Text="3"/>
                        <asp:Label ID="Labelstar3" AssociatedControlID="star3" CssClass="star star3" runat="server" Text="☆" />
                        <asp:RadioButton ID="star2" GroupName="starsGroup" runat="server" class="star input-radio" Text="2"/>
                        <asp:Label ID="Labelstar2" AssociatedControlID="star2" CssClass="star star2" runat="server" Text="☆"/>
                        <asp:RadioButton ID="star1" GroupName="starsGroup" runat="server" class="star input-radio" Text="1"/>
                        <asp:Label ID="Labelstar1" AssociatedControlID="star1" CssClass="star star1" runat="server" Text="☆"/>
                    </asp:Panel>
                </div>

                <div class="modal-footer">
                    <asp:Button ID="Button4" runat="server" Text="OK" OnClick="Calificar" CssClass="btn-modal" />
                    <button type="button" class="btn btn-secondary close-modal" data-dismiss="modal">Cerrar</button>
                </div>
            </div>
        </div>
    </div>

      <div class="modal" id="checkModal" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">

                <div class="modal-header">
                    <div class="icon-box">
                        <div class="material-icons">
                            <img class="img-add-app" runat="server" src="~/img/app-img.jpg" />
                        </div>
                    </div>
                    <h4 class="modal-title w-100 modal-tittle-actions">Revisar Solicitud</h4>
                </div>

                <div class="modal-body input-modal">
                    <div id="ComentarioCheck">
                        <p class="title-text">Comentarios</p>
                        <asp:TextBox ID="ComentarioCheckBox" CssClass="input-text" runat="server"></asp:TextBox>
                    </div>
                </div>

                <div class="modal-footer">
                    <asp:Button ID="Button7" runat="server" Text="OK" OnClick="Check" CssClass="btn-modal" />
                    <button type="button" class="btn btn-secondary close-modal" data-dismiss="modal">Cerrar</button>
                </div>
            </div>
        </div>
    </div>


    <div class="modal modal-delete" id="deleteModal" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                
                <div class="modal-header">
                    <div class="icon-box">
                        <div class="material-icons">
                            <svg xmlns="http://www.w3.org/2000/svg" x="0px" y="0px" width="96" height="96" viewBox="0,0,256,256"
                                style="fill: #000000;">
                                <g fill="#ffffff" fill-rule="nonzero" stroke="none" stroke-width="1" stroke-linecap="butt" stroke-linejoin="miter" stroke-miterlimit="10" stroke-dasharray="" stroke-dashoffset="0" font-family="none" font-weight="none" font-size="none" text-anchor="none" style="mix-blend-mode: normal">
                                    <path d="M0,256v-256h256v256z" id="bgRectangle"></path>
                                </g>
                                <g fill="#f15e5e" fill-rule="nonzero" stroke="none" stroke-width="1" stroke-linecap="butt" stroke-linejoin="miter" stroke-miterlimit="10" stroke-dasharray="" stroke-dashoffset="0" font-family="none" font-weight="none" font-size="none" text-anchor="none" style="mix-blend-mode: normal">
                                    <g transform="scale(4,4)">
                                        <path d="M32,10c-12.15,0 -22,9.85 -22,22c0,12.15 9.85,22 22,22c12.15,0 22,-9.85 22,-22c0,-12.15 -9.85,-22 -22,-22zM32,14c9.941,0 18,8.059 18,18c0,9.941 -8.059,18 -18,18c-9.941,0 -18,-8.059 -18,-18c0,-9.941 8.059,-18 18,-18zM25.63672,23.63672c-0.51175,0 -1.02356,0.19544 -1.41406,0.58594c-0.781,0.781 -0.781,2.04712 0,2.82813l4.94922,4.94922l-4.94922,4.94922c-0.781,0.781 -0.781,2.04713 0,2.82813c0.781,0.781 2.04712,0.781 2.82813,0l4.94922,-4.94922l4.94922,4.94922c0.781,0.781 2.04713,0.781 2.82813,0c0.781,-0.781 0.781,-2.04713 0,-2.82812l-4.94922,-4.94922l4.94922,-4.94922c0.781,-0.781 0.781,-2.04713 0,-2.82812c-0.781,-0.781 -2.04713,-0.781 -2.82812,0l-4.94922,4.94922l-4.94922,-4.94922c-0.3905,-0.3905 -0.90231,-0.58594 -1.41406,-0.58594z">

                                        </path>
                                </g>
                                </g>
                            </svg>
                        </div>
                    </div>
                    <h4 class="modal-title w-100">¿Está seguro que desea cambiar el estatus de la actividad?</h4>
                </div>

                <div class="modal-body">
                    <p class="text-center">Una vez que cambie el estatus será publico para todos</p>

                    <div id="Comentario">
                        <p class="title-text">Comentarios</p>
                        <asp:TextBox ID="ComentarioChange" CssClass="input-text" runat="server"></asp:TextBox>
                    </div>

                    <asp:HiddenField ID="NombreChange" runat="server" />
                    <asp:HiddenField ID="UsernameChange" runat="server" />
                    <asp:HiddenField ID="FechaChange" runat="server" />
                    <asp:HiddenField ID="EstatusChange" runat="server" />
                    <asp:HiddenField ID="IdChange" runat="server" />
                </div>

                <div class="modal-footer">
                    <asp:Button ID="Button3" runat="server" CssClass="btn btn-danger" Text="OK" OnClick="ChangeStatusActivity" />
                    <button type="button" class="btn btn-secondary btn-close" data-dismiss="modal">Cerrar</button>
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
                    <a class="btn btn-success btn-block" runat="server" href="~/View/Solicitud">OK</a>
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

    <div class="modal modal-error" tabindex="-1" role="dialog" id="notificationModal">
        <div class="modal-dialog modal-dialog-confirm" role="document">
            <div class="modal-content">
                
                <div class="modal-header">
                    <div class="icon-box">
                        <div class="material-icons">
                            <img src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAADwAAAA8CAYAAAA6/NlyAAAACXBIWXMAAAsTAAALEwEAmpwYAAADh0lEQVR4nO2b/UvUYBzA7+9Ky5CiJAzne4ZXloKJlBD2RoEhhVChidALhVb+lGVBqQi+leYblb0oaEmZ+W6y7Xbb3e1uzzee/ZLXTvZs95zbzn3ggWO757vvhz377tmzOw/L7IKd1DxWJ+AKM+4ZBndIM+41DLYsWnxFAcjD/YB8nNrk4T51W1JWab6iQJX8H8RzwFfkJ5+w/GEEtgLvSyph//Vq0MN/rTpJhPPSQFmc1xVWlheAzU9zvrD0qAlIkVqanC3MHT8ESBSIhZEkAn8i07nCod7XYJRQzytnCvvOlgAgxbAw7uM7V+ow4ewUCE99ArOEp7+qMRwjLDZchXgR62ucIcwVpoOyvhK3sLKxBtyRdPsLB9pagBaBp832FubLGEDBADVhJIeAL8+xr7A8MgC0wU9XthQWrlRCohBqzthMOCcVInPfdRNX1lch/Hk8quFteuDY+Bi2EZbu3yI6U6HuF5q+oe6XRH2lezftIcwVH1Af4omE+zq1wv2dRH2RwAPnzbBeONjxDEiRh3o0/eWhXuL+wY42a4V9p4sAImFy4bG3WuHxQeL+oCjgqyq2Tjg8MWpsjjwxGiPGmLEYX95bI+yvu2goUTXZyY9a4akJw3H8dRe2WTgvDZSleePCM5OaWJGZKcNxlJVFYPP3bp9woPUumCHy45tW+Kf+/TsWgdY72yPMl2QCEv3mhBfmNPGUhV+mYqGABPzJw4kXDg10gVmU1SWt8Nqy6Xj4Hp5QYeF8GQBC5oXZP5qYiN0wHQ/nIlwqT5BwdoqpAhOVn1/QChtY1YxFZHYa2OxU+sJiYy3ETVgG/43LUQ1vixfxdi1dYa5oHygb62BX8GXBHd1PTzjY/gTsTuD5YzrC/Kk8ADn+YZdwwjLRu2aP3hfwhJ8muHDhmLjhzzSJ9XDCGhHGSys0wZMMrvjgv9rgzSB6s0hzOciz5c7c3RCZm6WajNTcGNfbRRIiv38Cm7vHuLD0sAFosx3C6nEe1BsT5o5lABJ81BPBc+nNyzSJGNIYnDt2YEmFg13t1JOIKlrjg2qjXbQ2gx1YEmFflVddSnE86nKQV19Yfke+qGZ35KFefeFEXLtWgQSeQFgSIVlAokAwpEffwI4a0nxlYVIMa/wzR740i+y2xJdlqcXL7NqVleCc8ZmNJcu6fwFgkr95rE7AFWbcMwzukGbcaxjcosXErtJ/AaCrqG0sT8NaAAAAAElFTkSuQmCC">
                        </div>
                    </div>
                    <h4 class="modal-title w-100">¡Disculpe!</h4>
                </div>

                <div class="modal-body">
                    <p class="text-center" id="text">Solo puede realizar esta operación en solicitudes con estatus de "Asignado" o "En Espera"</p>
                </div>

                <div class="modal-footer">
                    <button class="btn btn-danger btn-block" type="button" onclick="closeNotification()">OK</button>
                </div>
            </div>
        </div>
    </div>

    <script src="../Scripts/script.js"></script>
    <script src="../Scripts/Request.js"></script>
    <script src="../Scripts/permissionsRequest.js"></script>
    <script>
        var table = document.getElementById("myTable");
        tr = table.getElementsByTagName("tr");
        //for (i = 1; i <= table.childElementCount; i++) {
        //    var status = tr[i].getElementsByClassName("item-table")[4].innerHTML;
        //    var btnstatus = tr[i].getElementsByClassName("btn-eliminar")[0];
        //    if (status === "Desincorporado") {
        //        btnstatus.disabled = true;
        //    } else {
        //        btnstatus.disabled = false;
        //    }
        //}



        function status(elemento)
        {
            var card = elemento.parentNode.parentNode;

            var id = card.querySelector("#Id");
            var estatus = card.querySelector("#Estatus");


            var idInput = document.getElementById("<%= id.ClientID %>");
            var estatusInput = document.getElementById("<%= status.ClientID %>");

            idInput.value = id.innerHTML;
            estatusInput.value = estatus.innerHTML;

            if ((estatus.innerHTML == "Asignado") || (estatus.innerHTML == "EnEspera"))
            {
                $('#statusRequest').modal('show');
            }
            else
            {
                $('#notificationModal').modal('show');
            }
        }

        document.getElementById("<%=Labelstar1.ClientID %>").addEventListener('click', star1);
        document.getElementById("<%=Labelstar2.ClientID %>").addEventListener('click', star2);
        document.getElementById("<%=Labelstar3.ClientID %>").addEventListener('click', star3);
        document.getElementById("<%=Labelstar4.ClientID %>").addEventListener('click', star4);
        document.getElementById("<%=Labelstar5.ClientID %>").addEventListener('click', star5);
        var star1 = document.getElementById("<%= Labelstar1.ClientID %>");
        var star2 = document.getElementById("<%= Labelstar2.ClientID %>");
        var star3 = document.getElementById("<%= Labelstar3.ClientID %>");
        var star4 = document.getElementById("<%= Labelstar4.ClientID %>");
        var star5 = document.getElementById("<%= Labelstar5.ClientID %>");

        function star1()
        {
            star2.innerHTML = "☆";
            star3.innerHTML = "☆";
            star4.innerHTML = "☆";
            star5.innerHTML = "☆";

            if (star1.innerHTML == "☆")
            {
                star1.innerHTML = "★";
            }
            else
            {
                star1.innerHTML = "☆";
            }
        }

        function star2()
        {
            star1.innerHTML = "☆";
            star3.innerHTML = "☆";
            star4.innerHTML = "☆";
            star5.innerHTML = "☆";

            if (star2.innerHTML == "★")
            {
                star1.innerHTML = "☆";
                star2.innerHTML = "☆";
            }
            else
            {
                star2.innerHTML = "★";
                star1.innerHTML = "★";
             }
        }

        function star3()
        {
            star1.innerHTML = "☆";
            star2.innerHTML = "☆";
            star4.innerHTML = "☆";
            star5.innerHTML = "☆";

            if (star3.innerHTML == "★")
            {
                star1.innerHTML = "☆";
                star1.innerHTML = "☆";
                star3.innerHTML = "☆";
            }
            else
            {
                star2.innerHTML = "★";
                star1.innerHTML = "★";
                star3.innerHTML = "★";
                star4.innerHTML = "☆";
                star5.innerHTML = "☆";
            }
        }

        function star4()
        {
            star1.innerHTML = "☆";
            star3.innerHTML = "☆";
            star2.innerHTML = "☆";
            star5.innerHTML = "☆";

            if (star4.innerHTML == "★")
            {
                star2.innerHTML = "☆";
                star1.innerHTML = "☆";
                star3.innerHTML = "☆";
                star4.innerHTML = "☆";
            }
            else
            {
                star2.innerHTML = "★";
                star1.innerHTML = "★";
                star3.innerHTML = "★";
                star4.innerHTML = "★";
                star5.innerHTML = "☆";
              }
          }

        function star5()
        {
            star1.innerHTML = "☆";
            star3.innerHTML = "☆";
            star4.innerHTML = "☆";
            star2.innerHTML = "☆";

            if (star5.innerHTML == "★")
            {
                star1.innerHTML = "☆";
                star2.innerHTML = "☆";
                star3.innerHTML = "☆";
                star4.innerHTML = "☆";
                star5.innerHTML = "☆";
            }
            else
            {
                star2.innerHTML = "★";
                star1.innerHTML = "★";
                star3.innerHTML = "★";
                star4.innerHTML = "★";
                star5.innerHTML = "★";
            }
        }


        function calificar(elemento)
        {
            var card = elemento.parentNode.parentNode;

            var id = card.querySelector("#Id");
            var estatus = card.querySelector("#Estatus");

            var idInput = document.getElementById("<%= IdSolicitud.ClientID %>");
            var textInput = document.getElementById("text");
            console.log(textInput);

            idInput.value = id.innerHTML;

            if (estatus.innerHTML == "Finalizado")
            {
                $('#starsModal').modal('show');
            }
            else
            {
                $('#notificationModal').modal('show');
                textInput.innerHTML = "La solicitud solo puede ser calificada mientras que esté en estatus Finalizado";
            }
        }

        function check(elemento)
        {
            var card = elemento.parentNode.parentNode;

            var id = card.querySelector("#Id");
            var estatus = card.querySelector("#Estatus");

            var idInput = document.getElementById("<%= IdSolicitud.ClientID %>");
            var textInput = document.getElementById("text");

             idInput.value = id.innerHTML;

            if (estatus.innerHTML == "Finalizado")
            {
                $('#checkModal').modal('show');
            }
            else
            {
                $('#notificationModal').modal('show');
                textInput.innerHTML = "La solicitud solo puede ser colocada en revisión mientras que esté en estatus Finalizado";
            }

         }


        function changeStatus(elemento)
        {
            var card = elemento.parentNode.parentNode;
            console.log(card.parentNode.childElementCount);
            var completeCard = card.parentNode.parentNode.parentNode.parentNode.parentNode;
            var estatusRequest = completeCard.querySelector("#EstatusInfo");

            var fecha = card.querySelector("td:nth-child(6)").textContent;
            var username = card.querySelector("td:nth-child(4)").textContent;
            var nombre = card.querySelector("td:nth-child(2)").textContent;
            var estatus = card.querySelector("td:nth-child(3)").textContent;

            var infocard = card.parentNode.parentNode.parentNode.parentNode;
            var id = infocard.querySelector("#CodigoInfo");
            var codigo = id.innerHTML.split(' ');

            var usernameInput = document.getElementById("<%= NombreChange.ClientID %>");
            var nombreInput = document.getElementById("<%= FechaChange.ClientID %>");
            var fechaInptu = document.getElementById("<%= UsernameChange.ClientID %>");
            var estatusInput = document.getElementById("<%= EstatusChange.ClientID %>");
            var idInput = document.getElementById("<%= IdChange.ClientID %>");

            usernameInput.value = username;
            nombreInput.value = nombre;
            fechaInptu.value = fecha;
            estatusInput.value = estatus;
            idInput.value = codigo[1];

            if ((estatusRequest.innerHTML == "Asignado") || (estatusRequest.innerHTML == "EnEspera") || (estatusRequest.innerHTML == "Revisión"))
            {
                $('#deleteModal').modal('show');
            }
            else
            {
                $('#notificationModal').modal('show');
            }
        }

        function closeModal()
        {
            var popup = document.getElementById("<%= popupError.ClientID %>");
            popup.style["display"] = "none";
        }

        function closeNotification()
        {
            $('#notificationModal').modal('hide')
        }

        function activeTask(elemento)
        {
            var card = elemento.parentNode.parentNode;
            var id = card.querySelector("#Id");
            var estatus = card.querySelector("#Estatus");
            var usuario = card.querySelector("#Username");

            var idInput = document.getElementById("<%= IdSolicitud.ClientID %>");
            var usuarioInput = document.getElementById("<%= UsuarioSolicitud.ClientID %>");

            idInput.value = id.innerHTML;
            usuarioInput.value = usuario.innerHTML;

            if ((estatus.innerHTML == "PorAsignar") || (estatus.innerHTML == "Asignado") || (estatus.innerHTML == "EnEspera") || (estatus.innerHTML == "Revisión"))
            {
                $('#addTaskModal').modal('show');
            }
            else
            {
                $('#notificationModal').modal('show');
            }

        }

    </script>
</asp:Content>

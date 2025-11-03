function showInfo(elemento) {

    var id = elemento.querySelector("#Id");
    var estatus = elemento.querySelector("#Estatus");
    var nombre = elemento.querySelector("#Nombre");
    var sistema = elemento.querySelector("#Sistema");
    var fecha = elemento.querySelector("#FechaSolicitud");
    var descripcion = elemento.querySelector("#Descripcion");
    var comentarios = elemento.querySelector("#Comentarios");
    var adjunto = elemento.querySelector("#Adjunto")['href'];
    var adjuntoInner = elemento.querySelector("#Adjunto");
    var activitiesList = elemento.querySelector("#actividades");
    var usuario = elemento.querySelector("#Username");

    var tr = activitiesList.getElementsByTagName("tr");

    var activityTable = document.getElementById("info-body");
    var activityHeaderTable = document.getElementById("header-info");
    var activitiesTitle = document.getElementById("activities-title");
    var activityPaginationTable = document.getElementById("pagination-table");


    activityTable.innerHTML = "";
    activitiesTitle.innerHTML = "";
    activityHeaderTable.innerHTML = "";
    activityHeaderTable.innerHTML += '<tr class="title-table">' +
                        '<td scope="col"></td>' +
                        '<td scope="col">Título</td>' +
                        '<td scope="col">Detalle</td>' +
                        '<td scope="col">Responsable</td>' +
                        '<td scope="col">Tiempo estimado</td>' +
                        '<td scope="col">Fecha</td>'+
                        '<td scope="col">Estado</td>' +
                        '</tr>';

    for (var i = 0; i < tr.length; i++) {

        var fechaSeparada = tr[i].getElementsByClassName("tableactivity")[0].innerHTML.split(' ');
        activityTable.innerHTML += '<tr class="content-table">' +
            '<td class="item-table"><button id="statusTask" type="button" class="no-button btn-activities" onclick="changeStatus(this)"> ' +
            ' <img src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABQAAAAUCAYAAACNiR0NAAAACXBIWXMAAAsTAAALEwEAmpwYAAAAsElEQVR4nGNgGAXDAxinpXFZ5xX02uYUKyLxu2yLimTJNKxwr01e4RuQgcZIfOu8PDnSDcst2GOTV/DOJq/YGJ3PQBPDrHJLlK3zCiaCFID4IGeDwgPGR/emdU6hPjqfARnYFBQoQfxfuBeiME8OmU+SYTAAkkAxFIlPsmG4DLXKz7e0ySv8R5ZhMIDiMnCAQzSDMamGoRuK5DJWm9zCu2QZBgOWWcXyyIkUnT8KaAsACeal3Mk6efsAAAAASUVORK5CYII="/> ' +
            '</button ></td > ' +
            '<td class="item-table">' + fechaSeparada[0] + '</td>' +
            '<td class="item-table">' + tr[i].getElementsByClassName("tableactivity")[1].innerHTML + '</td>' +
            '<td class="item-table">' + tr[i].getElementsByClassName("tableactivity")[2].innerHTML + '</td>' +
            '<td class="item-table">' + tr[i].getElementsByClassName("tableactivity")[3].innerHTML + " hora" + '</td>' +
            '<td class="item-table">' + tr[i].getElementsByClassName("tableactivity")[4].innerHTML + '</td>' +
            '<td class="item-table">' + tr[i].getElementsByClassName("tableactivity")[5].innerHTML + '</td>' +
            '</tr>' +
            '</table>';
    }

    //activityPaginationTable.innerHTML = '<section class="pagination">' +
    //    '<button class="no-button btn-pagination" type="button" onclick="previous()" id="btnPrevious"><</button>' +
    //    '<input class="text-pagination" id="txtPage" type="text" />' +
    //    '<button class="no-button btn-pagination" type="button" onclick="next()" id="btnNext">></button>' +
    //    '</section>';
    
    //var idInput = document.getElementById("CodigoInfo");
    //var usuarioInput = document.getElementById("UsuarioInfo");
    //var estatusInput = document.getElementById("EstatusInfo");
    //var nombreInput = document.getElementById("NombreInfo");
    //var tipoInput = document.getElementById("SistemaInfo");
    //var fechaInput = document.getElementById("FechaSolicitudInfo");
    //var descripcionInput = document.getElementById("DescripcionInfo");
    //var comentariosInput = document.getElementById("ComentariosInfo");
    //var adjuntoInput = document.getElementById("LinkAdjunto");

    //idInput.innerHTML = "Código: " + id.innerHTML;
    //estatusInput.innerHTML = estatus.innerHTML;
    //nombreInput.innerHTML = nombre.innerHTML;
    //fechaSeparada = fecha.innerHTML.split(' ');
    //fechaInput.innerHTML = "Fecha Solicitud: " + fechaSeparada[0];
    //descripcionInput.innerHTML = "Detalle: " + descripcion.innerHTML;
    //comentariosInput.innerHTML = "Comentarios: " + comentarios.innerHTML;
    //activitiesTitle.innerHTML = "Actividades";
    //usuarioInput.innerHTML = usuario.innerHTML;



    //if (sistema.innerHTML === "") {
    //    tipoInput.innerHTML = "Tipo: Falla en la red, de equipo, etc...";
    //} else {
    //    tipoInput.innerHTML = "Sistema: " + sistema.innerHTML;
    //}
   

    //if (adjuntoInner.innerHTML === "") {
    //    adjuntoInput.style.display = "none";
    //} else {
    //    adjuntoInput.style.display = "block";
    //    adjuntoInput.setAttribute('href', adjunto);
    //}

}
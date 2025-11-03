const cantVisible = 4;
const cantMove = 3;
var actualPage = 1;
var cantActual;



var table = document.getElementById("myTable");
var row = table.getElementsByTagName("tr");
var tableLenght = $("#myTable tr").length - 1;

var btnPrevious = document.getElementById("btnPrevious");
var btnNext = document.getElementById("btnNext");
var txtPage = document.getElementById("txtPage");
txtPage.disabled = true;
var totalPages = Math.ceil(tableLenght / cantMove);

for (i = cantVisible; i <= tableLenght; i++) {
    row[i].style.display = "none";
}
cantActual = cantMove;
if (cantActual <= cantVisible) {
    btnPrevious.disabled = true;
}
if (tableLenght <= cantMove) {
    btnNext.disabled = true;
}
if (totalPages <= 0) {
    totalPages = 1;
}
txtPage.value = actualPage + " de " + totalPages.toString();


function next() {
    btnPrevious.disabled = false;
    for (i = 1; i <= cantActual; i++) {
        row[i].style.display = "none";
    }
    var newCant = cantActual + cantMove;
    if (newCant >= tableLenght) {
        var restante = tableLenght - cantActual;
        newCant = cantActual + restante;
    }
    for (i = cantActual +1; i <= newCant; i++) {
        row[i].style.display = "table-row";
    }
    cantActual = newCant;
    if (cantActual >= tableLenght) {
        btnNext.disabled = true;
    }
    actualPage += 1;
    txtPage.value = actualPage + " de " + totalPages.toString();
}

function previous() {
    btnPrevious.disabled = false;
    btnNext.disabled = false;
    var actualPosition = cantActual - cantMove;
    
    var ventanas = Math.floor(tableLenght / cantMove);
    if (cantActual >= tableLenght && ventanas < totalPages) {
        var restante = tableLenght - (ventanas * cantMove);
        actualPosition = cantActual - restante;
    }
    for (i = actualPosition; i <= cantActual; i++) {
        row[i].style.display = "none";
    }

    var previousPage = actualPosition - cantMove;
    if (cantActual >= tableLenght && ventanas <= totalPages) { previousPage += 1;}

    for (i = previousPage; i <= actualPosition; i++) {
        row[i].style.display = "table-row";
    }
    cantActual = actualPosition;
    if (cantActual <= cantVisible) {
        btnPrevious.disabled = true;
    }
    actualPage -= 1;
    txtPage.value = actualPage + " de " + totalPages.toString();
}
const cantVisible = 8;
const cantMove = 7;
var actualPage = 1;
var cards = document.getElementById("cards");
var cardsLenght = document.getElementById("cards").childElementCount - 1;

var cantActual;
var btnPrevious = document.getElementById("btnPrevious");
var btnNext = document.getElementById("btnNext");
var txtPage = document.getElementById("txtPage");
txtPage.disabled = true;
var totalPages = Math.ceil((cardsLenght+1) / cantVisible);

for (i = cantVisible; i <= cardsLenght; i++) {
    cards.children[i].style.display = "none";
}
cantActual = cantMove;
if (cantActual <= cantVisible) {
    btnPrevious.disabled = true;
}
if (cardsLenght <= cantMove) {
    btnNext.disabled = true;
}
if (totalPages <= 0) {
    totalPages = 1;
}
txtPage.value = actualPage + " de " + totalPages.toString();

function next() {
    btnPrevious.disabled = false;
    for (i = 0; i <= cantActual; i++) {
        cards.children[i].style.display = "none";
    }
    var newCant = cantActual + cantVisible;
    if (newCant >= cardsLenght) {
        var restante = cardsLenght - cantActual;
        newCant = cantActual + restante;
    }
    for (i = cantActual+1; i <= newCant; i++) {
        cards.children[i].style.display = "block";
    }
    cantActual = newCant;
    if (cantActual >= cardsLenght) {
        btnNext.disabled = true;
    }
    actualPage += 1;
    txtPage.value = actualPage + " de " + totalPages.toString();
}

function previous() {
    btnPrevious.disabled = false;
    btnNext.disabled = false;
    var actualPosition = cantActual - cantVisible;
    var ventanas = Math.floor((cardsLenght + 1) / cantMove);
    if (cantActual >= cardsLenght && ventanas < totalPages) {
        var restante = (cardsLenght + 1) - (ventanas * cantVisible);
        actualPosition = cantActual - restante;
    }

    for (i = actualPosition; i <= cantActual; i++) {
        cards.children[i].style.display = "none";
    }
    var previousPage = actualPosition - cantMove;
    for (i = previousPage; i <= actualPosition; i++) {
        cards.children[i].style.display = "block";
    }
    cantActual = actualPosition;
    if (cantActual <= cantVisible) {
        btnPrevious.disabled = true;
    }
    actualPage -= 1;
    txtPage.value = actualPage + " de " + totalPages.toString();
}
var permissions = document.getElementById("permissions").innerHTML;
var cards = document.getElementById("cards");
var cardsLenght = cards.childElementCount;
var btnStatusTask = document.getElementById("statusTask");

console.log(permissions);
for (i = 0; i <= cardsLenght - 1; i++) {
    if (!permissions.includes("estatus solicitud")) {
        var btnStatus = cards.children[i].getElementsByClassName("btnStatus")[0];
        btnStatus.style["display"] = "none";
    }
    if (!permissions.includes("agregar actividad")) {
        var btnTask = cards.children[i].getElementsByClassName("btnTask")[0];
        btnTask.style["display"] = "none";
    }
}


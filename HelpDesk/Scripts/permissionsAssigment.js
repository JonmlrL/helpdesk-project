var permissions = document.getElementById("permissions").innerHTML;
var cards = document.getElementById("card");
var cardsLenght = cards.childElementCount;

for (i = 0; i <= cardsLenght - 1; i++) {

    if (!permissions.includes("estatus solicitud")) {
        var btnStatusWait = cards.children[i].getElementsByClassName("btnStatusWait")[0];
        btnStatusWait.style["display"] = "none";
        var btnStatusDecline = cards.children[i].getElementsByClassName("btnStatusDecline")[0];
        btnStatusDecline.style["display"] = "none";
    }
    if (!permissions.includes("asignar equipo")) {
        var btnAsignar = cards.children[i].getElementsByClassName("btnAsignar")[0];
        btnAsignar.style["pointerEvents"] = "none";
    }
}

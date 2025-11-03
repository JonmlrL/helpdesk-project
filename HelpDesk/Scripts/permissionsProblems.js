var cards = document.getElementById("cards");
var cardsLenght = document.getElementById("cards").childElementCount;
var permissions = document.getElementById("permissions").innerHTML;

for (i = 0; i <= cardsLenght - 1; i++) {

    if (!permissions.includes("eliminar problema")) {
        var btnDelete = cards.children[i].getElementsByClassName("eliminarBtn")[0];
        btnDelete.style["display"] = "none";
    }
    if (!permissions.includes("modificar problema")) {
        var btnUpdate = cards.children[i].getElementsByClassName("updateBtn")[0];
        btnUpdate.style["display"] = "none";
    }
}

if (!permissions.includes("agregar problema")) {
    var addBtn = document.getElementById("addBtn");
    addBtn.style["display"] = "none";
} 
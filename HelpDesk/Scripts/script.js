$('[data-toggle="tooltip"]').tooltip()


function activeAdd() {
    $('#reporteModal').modal('show');
}

function active() {
    $('#addModal').modal('show');
}

function activeAddSistema() {
    $('#addModalSistema').modal('show');
}


function activeAddDevice() {
    $('#addModalDevice').modal('show');
}


function tab2() {
    var tab1 = document.getElementById("tab1");
    var tab2 = document.getElementById("tab2");
  

    tab2.style["display"] = "block";
    tab1.style["display"] = "none";
}

function tab1() {
    var tab1 = document.getElementById("tab1");
    var tab2 = document.getElementById("tab2");

    tab1.style["display"] = "block";
    tab2.style["display"] = "none";
}

function nextInfo() {
    var tab1 = document.getElementById("tab1Info");
    var tab2 = document.getElementById("tab2Info");
    var tab1Btn = document.getElementById("btn-tab1");
    var tab2Btn = document.getElementById("btn-tab2");

    tab2.style["display"] = "block";
    tab1.style["display"] = "none";
    tab1Btn.classList.toggle("active-tab");
    tab2Btn.classList.toggle("active-tab");
}

function previousInfo() {
    var tab1 = document.getElementById("tab1Info");
    var tab2 = document.getElementById("tab2Info");
    var tab1Btn = document.getElementById("btn-tab1");
    var tab2Btn = document.getElementById("btn-tab2");

    tab1.style["display"] = "block";
    tab2.style["display"] = "none";
    tab1Btn.classList.toggle("active-tab");
    tab2Btn.classList.toggle("active-tab");
}


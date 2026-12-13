document.addEventListener("DOMContentLoaded", function () {
    const tipo = document.getElementById("TipoDato");
    const opciones = document.getElementById("Opciones");
    const grupo = document.getElementById("grupoOpciones");
    if (!(tipo instanceof HTMLSelectElement) || !(opciones instanceof HTMLTextAreaElement) || !grupo) return;
    function actualizar() {
        if (!(tipo instanceof HTMLSelectElement) || !(opciones instanceof HTMLTextAreaElement) || !grupo) return;
        const esLista = tipo.value === "LISTA";
        grupo.classList.toggle("d-none", !esLista);
        opciones.disabled = !esLista;
        opciones.required = esLista;
    }
    tipo.addEventListener("change", actualizar);
    actualizar();
});

document.addEventListener("DOMContentLoaded", function () {
    const tipo = document.getElementById("Tipo");
    const modalidad = document.getElementById("ModalidadVenta");
    const metodo = document.getElementById("MetodoConfiguracion");
    const campoMetodo = document.getElementById("campoMetodo");
    const datos = document.getElementById("datosTecnicos");
    const frame = document.getElementById("campoFrame");
    const precio = document.getElementById("campoPrecio");
    const stock = document.getElementById("campoStock");
    const aviso = document.getElementById("avisoCotizacion");
    const moneda = document.getElementById("campoMoneda");
    if (!(tipo instanceof HTMLInputElement || tipo instanceof HTMLSelectElement) ||
        !(modalidad instanceof HTMLInputElement || modalidad instanceof HTMLSelectElement) ||
        !datos || !frame || !precio || !stock || !aviso) return;

    /** @param {HTMLElement} grupo @param {boolean} visible */
    function mostrar(grupo, visible) {
        grupo.classList.toggle("d-none", !visible);
        grupo.querySelectorAll("input, select").forEach(function (control) {
            if (control instanceof HTMLInputElement || control instanceof HTMLSelectElement) {
                control.disabled = !visible;
                control.required = visible && control.dataset.required === "true";
            }
        });
    }

    function actualizar() {
        if (!(tipo instanceof HTMLInputElement || tipo instanceof HTMLSelectElement) ||
            !(modalidad instanceof HTMLInputElement || modalidad instanceof HTMLSelectElement) ||
            !datos || !frame || !precio || !stock || !aviso) return;
        const valor = tipo.value;
        const permitidas = valor === "BRIDA" ? ["COMPONENTE"] : ["DIRECTA", "CONFIGURABLE", "COTIZACION"];
        if (modalidad instanceof HTMLSelectElement) {
            Array.from(modalidad.options).forEach(function (opcion) {
                opcion.disabled = !permitidas.includes(opcion.value);
                opcion.hidden = opcion.disabled;
            });
            if (!permitidas.includes(modalidad.value)) modalidad.value = permitidas[0];
        }
        if (!(metodo instanceof HTMLInputElement || metodo instanceof HTMLSelectElement)) return;
        const configurable = modalidad.value === "CONFIGURABLE";
        const metodos = configurable ? (valor === "MOTOR" ? ["VARIANTES", "ADICIONALES"] : ["ADICIONALES"]) : ["NINGUNO"];
        if (metodo instanceof HTMLSelectElement) {
            Array.from(metodo.options).forEach(function (o) { o.disabled = !metodos.includes(o.value); o.hidden = o.disabled; });
            if (!metodos.includes(metodo.value)) metodo.value = metodos[0];
        }
        if (campoMetodo) campoMetodo.classList.toggle("d-none", !configurable);
        const tecnico = metodo.value === "VARIANTES" || valor === "BRIDA";
        datos.classList.toggle("d-none", !tecnico);
        mostrar(frame, tecnico);
        datos.querySelectorAll("[data-tipo]").forEach(function (grupo) {
            if (grupo instanceof HTMLElement) mostrar(grupo, tecnico && grupo.dataset.tipo === valor);
        });
        const cotizacion = modalidad.value === "COTIZACION";
        mostrar(precio, !cotizacion);
        if (moneda) moneda.classList.toggle("d-none", cotizacion);
        stock.classList.toggle("d-none", cotizacion);
        aviso.classList.toggle("d-none", !cotizacion);
    }
    tipo.addEventListener("change", actualizar);
    modalidad.addEventListener("change", actualizar);
    if (metodo) metodo.addEventListener("change", actualizar);
    actualizar();
});

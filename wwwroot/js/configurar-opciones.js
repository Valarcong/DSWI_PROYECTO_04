(() => {
    const panel = document.getElementById('configuradorOpciones');
    const cantidad = document.getElementById('cantidadOpciones');
    if (!panel || !cantidad) return;
    const selectores = [...panel.querySelectorAll('[data-opcion]')];
    const error = document.getElementById('errorOpciones');
    const stock = document.getElementById('stockOpciones');
    const importes = ['precioConfigurado', 'baseOpciones', 'recargoOpciones', 'totalOpciones'];
    const boton = document.getElementById('btnCompraOpciones');
    const precioMostrado = document.getElementById('precioMostradoOpciones');
    const plazo = document.getElementById('plazoOpciones');
    const formulario = document.getElementById('formCompraOpciones');
    if (!boton || !precioMostrado || !plazo || !formulario) return;
    formulario.addEventListener('submit', e => {
        if (boton.disabled || !precioMostrado.value) e.preventDefault();
    });
    let solicitud;
    let version = 0;

    function limpiar() {
        importes.forEach(id => document.getElementById(id).textContent = '—');
        stock.textContent = '';
        plazo.textContent = '';
        precioMostrado.value = '';
        boton.disabled = true;
    }

    async function actualizar() {
        const actual = ++version;
        if (solicitud) solicitud.abort();
        error.hidden = true;
        limpiar();
        if (!cantidad.checkValidity() || !Number.isInteger(cantidad.valueAsNumber) || cantidad.valueAsNumber < 1) {
            error.textContent = 'Ingresa una cantidad válida.';
            error.hidden = false;
            return;
        }
        const parametros = new URLSearchParams({ id: panel.dataset.producto, cantidad: cantidad.value });
        selectores.forEach(s => parametros.append('opciones', s.value));
        solicitud = new AbortController();
        try {
            const respuesta = await fetch(panel.dataset.url + '?' + parametros, {
                signal: solicitud.signal, cache: 'no-store', headers: { Accept: 'application/json' }
            });
            const datos = await respuesta.json();
            if (actual !== version) return;
            if (!respuesta.ok) throw new Error(datos.mensaje || 'No se pudo calcular el precio.');
            document.getElementById('precioConfigurado').textContent = 'S/ ' + datos.precioUnitario;
            document.getElementById('baseOpciones').textContent = 'S/ ' + datos.precioBase;
            document.getElementById('recargoOpciones').textContent = 'S/ ' + datos.adicionales;
            document.getElementById('totalOpciones').textContent = 'S/ ' + datos.total;
            stock.textContent = 'Stock del equipo base: ' + datos.stock + (datos.stockSuficiente ? ' · Cantidad disponible' : ' · Stock insuficiente para esta cantidad');
            stock.classList.toggle('text-success', datos.stockSuficiente);
            stock.classList.toggle('text-danger', !datos.stockSuficiente);
            plazo.textContent = 'Preparación: hasta ' + datos.diasPreparacion + ' días';
            precioMostrado.value = datos.precioUnitarioValor;
            boton.disabled = !datos.stockSuficiente;
        } catch (e) {
            if (actual !== version || e.name === 'AbortError') return;
            error.textContent = e instanceof SyntaxError ? 'No se pudo consultar el precio. Intenta nuevamente.' : e.message;
            error.hidden = false;
        }
    }
    selectores.forEach(s => s.addEventListener('change', actualizar));
    cantidad.addEventListener('input', actualizar);
    actualizar();
})();

(function () {
    /**
     * @typedef {Object} RGConfiguracionMotorDto
     * @property {number} id
     * @property {number} hp
     * @property {string} frame
     * @property {number|null} precio
     * @property {number} stock
     * @property {string|null} codigo
     * @property {number} diasEstandar
     * @property {number} diasAdicionales
     * @property {boolean|null} permiteEnvio
     * @property {number|null} tarifaEnvio
     */

    /**
     * @typedef {Object} RGConfiguracionBridaDto
     * @property {number} id
     * @property {string} tipo
     * @property {string} frame
     * @property {string|null} rodamiento
     * @property {number|null} precio
     * @property {number} stock
     */

    const $ = /** @type {any} */ (window).jQuery;
    const datos = document.getElementById("rg-configuracion");
    if (!datos) return;

    /** @type {RGConfiguracionMotorDto[]} */
    const variantes = JSON.parse(datos.dataset.variantes || "[]");
    const urlBridas = datos.dataset.urlBridas;

    /** @type {RGConfiguracionBridaDto[]} */
    let bridasDisponibles = [];
    /** @type {{abort: () => void} | null} */
    let solicitudBridas = null;

    /** @param {number | null} precio */
    function formatoPrecio(precio) {

        if (precio == null) {
            return "Por confirmar";
        }

        return "S/ " + Number(precio).toLocaleString(
            "en-US",
            {
                minimumFractionDigits: 2,
                maximumFractionDigits: 2
            }
        );
    }

    function cargarPotencias() {

        const potencias = [...new Set(
            variantes.map(v => v.hp)
        )].sort((a, b) => a - b);

        $("#hp").empty();

        potencias.forEach(hp => {
            $("#hp").append(
                $("<option>").val(hp).text(hp + " HP")
            );
        });

        cargarFrames();
    }

    function cargarFrames() {

        const hp = Number($("#hp").val());

        const disponibles = variantes.filter(
            v => v.hp === hp
        );

        $("#frame").empty();

        disponibles.forEach(v => {

            const repetido = disponibles.filter(
                x => x.frame === v.frame
            ).length > 1;

            const texto = repetido
                ? v.frame + " - " + (v.codigo || v.id)
                : v.frame;

            $("#frame").append(
                $("<option>").val(v.id).text(texto)
            );
        });

        actualizarMotor();
    }

    function obtenerMotor() {

        const id = Number($("#frame").val());

        return variantes.find(v => v.id === id);
    }

    function actualizarMotor() {

        const motor = obtenerMotor();

        if (!motor) return;

        $("#detalleHp").text(motor.hp + " HP");
        $("#detalleFrame").text(motor.frame);
        $("#detalleCodigo").text(motor.codigo || "-");

        cargarEntregas(motor);
        cargarBridas(motor.id);
    }

    /** @param {RGConfiguracionMotorDto} motor */
    function cargarEntregas(motor) {

        $("#entrega").empty().append(
            $("<option>")
                .val("RECOJO")
                .text("Recojo en almacén")
        );

        const permiteEnvio =
            motor.hp < 100 &&
            motor.permiteEnvio === true &&
            motor.tarifaEnvio != null;

        if (permiteEnvio) {

            $("#entrega").append(
                $("<option>")
                    .val("ENVIO")
                    .text(
                        "Envío (+" +
                        formatoPrecio(motor.tarifaEnvio) +
                        " por unidad)"
                    )
            );

            $("#mensajeEntrega").text(
                "Transporte disponible según Frame."
            );

        } else {

            $("#mensajeEntrega").text(
                "Solo recojo en almacén. " +
                "Transporte sujeto a coordinación interna."
            );
        }
    }

    /** @param {number} idMotor */
    function cargarBridas(idMotor) {

        if (solicitudBridas) {
            solicitudBridas.abort();
        }

        bridasDisponibles = [];

        $("#brida")
            .empty()
            .append(
                $("<option>").val(0).text("Sin brida")
            )
            .prop("disabled", true);

        $("#mensajeBrida").text(
            "Consultando bridas compatibles..."
        );

        actualizarPrecio();

        solicitudBridas = $.ajax({

            url: urlBridas,

            dataType: "json",

            type: "GET",

            data: {
                idMotor: idMotor
            },

            /** @param {RGConfiguracionBridaDto[]} data */
            success: function (data) {

                if (obtenerMotor()?.id !== idMotor) return;

                bridasDisponibles = data;

                data.forEach(b => {

                    const texto =
                        "Brida " + b.tipo +
                        " - Frame " + b.frame +
                        " (+" + formatoPrecio(b.precio) + ")";

                    $("#brida").append(
                        $("<option>")
                            .val(b.id)
                            .text(texto)
                    );
                });

                $("#brida").prop("disabled", false);

                $("#mensajeBrida").text(
                    data.length === 0
                        ? "No existen bridas compatibles registradas."
                        : data.length + " bridas compatibles."
                );

                actualizarPrecio();
            },

            /** @param {unknown} xhr @param {string} estado */
            error: function (xhr, estado) {

                if (estado === "abort" || obtenerMotor()?.id !== idMotor) return;

                $("#mensajeBrida").text(
                    "No se pudieron consultar las bridas. Cambia la potencia o el Frame para reintentar."
                );

                $("#brida").prop("disabled", true);
                actualizarPrecio();
            }
        });
    }

    function actualizarPrecio() {

        const motor = obtenerMotor();

        if (!motor) return;

        const cantidad = Number($("#cantidad").val());

        const cantidadValida =
            Number.isSafeInteger(cantidad) &&
            cantidad >= 1;

        const idBrida = Number($("#brida").val());

        const brida = bridasDisponibles.find(
            b => b.id === idBrida
        );

        const entrega = $("#entrega").val();

        const precioMotor = motor.precio;
        const precioBrida = brida ? brida.precio : 0;

        const precioUnitario =
            precioMotor == null || precioBrida == null
                ? null
                : (
                    Math.round(Number(precioMotor) * 100) +
                    Math.round(Number(precioBrida) * 100)
                ) / 100;

        const tarifaEnvio = entrega === "ENVIO"
            ? Number(motor.tarifaEnvio)
            : 0;

        const subtotal =
            precioUnitario == null || !cantidadValida
                ? null
                : precioUnitario * cantidad;

        const costoEnvio = cantidadValida
            ? tarifaEnvio * cantidad
            : null;

        const total = subtotal == null || costoEnvio == null
            ? null
            : subtotal + costoEnvio;

        $("#precioMotor").text(formatoPrecio(precioMotor));
        $("#precioBrida").text(formatoPrecio(precioBrida));
        $("#precioUnitario").text(formatoPrecio(precioUnitario));
        $("#subtotal").text(formatoPrecio(subtotal));
        $("#precioEnvio").text(formatoPrecio(costoEnvio));
        $("#precioTotal").text(formatoPrecio(total));

        $("#rodamiento").val(
            brida ? brida.rodamiento : "-"
        );

        $("#detalleRodamiento").text(
            brida ? brida.rodamiento : "-"
        );

        $("#detalleBrida").text(
            brida ? "Brida " + brida.tipo : "Sin brida"
        );

        $("#detalleCantidad").text(
            cantidadValida ? cantidad : "-"
        );

        $("#detalleEntrega").text(
            entrega === "ENVIO"
                ? "Envío"
                : "Recojo en almacén"
        );

        const dias = brida
            ? motor.diasEstandar + motor.diasAdicionales
            : motor.diasEstandar;

        $("#tiempoPreparacion").text(
            brida ? "Hasta " + dias + " días" : dias + " días"
        );

        const stockDisponible = brida
            ? Math.min(motor.stock, brida.stock)
            : motor.stock;

        const disponible =
            cantidadValida &&
            stockDisponible >= cantidad;

        $("#mensajeStock").text(
            cantidadValida
                ? "Unidades disponibles: " + stockDisponible
                : "Ingrese una cantidad entera mayor a cero."
        );

        $("#disponibilidad")
            .removeClass("bg-success bg-secondary")
            .addClass(
                disponible ? "bg-success" : "bg-secondary"
            )
            .text(
                disponible
                    ? "Disponible"
                    : cantidadValida
                        ? "Stock insuficiente"
                        : "Cantidad inválida"
            );

        $("#carritoProducto").val(motor.id);

        $("#carritoBrida").val(brida ? brida.id : 0);

        $("#carritoCantidad").val(cantidad);

        $("#carritoModalidad").val(entrega);

        $("#btnAgregar").prop(
            "disabled",
            !disponible ||
            total == null ||
            $("#brida").prop("disabled")
        );
    }



    $(document).ready(function () {

        cargarPotencias();

        $("#hp").on("change", cargarFrames);

        $("#frame").on("change", actualizarMotor);

        $("#brida").on("change", actualizarPrecio);

        $("#cantidad").on("input change", actualizarPrecio);

        $("#entrega").on("change", actualizarPrecio);

    });
})();

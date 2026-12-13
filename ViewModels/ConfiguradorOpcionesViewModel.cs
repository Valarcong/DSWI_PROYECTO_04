namespace RGMotors.ViewModels;

public class ConfiguradorOpcionesViewModel
{
    public int IdProducto { get; set; }
    public string Nombre { get; set; } = "";
    public string Categoria { get; set; } = "";
    public string Marca { get; set; } = "";
    public string Codigo { get; set; } = "";
    public string? Descripcion { get; set; }
    public string? ImagenUrl { get; set; }
    public decimal PrecioBase { get; set; }
    public string MonedaBase { get; set; } = "";
    public int Stock { get; set; }
    public decimal TipoCambio { get; set; }
    public decimal Margen { get; set; }
    public decimal Igv { get; set; }
    public List<CampoConfiguradorViewModel> Campos { get; set; } = new();
    public int DiasEstandar { get; set; }
    public int DiasAdicionales { get; set; }
    public decimal Factor => (MonedaBase == "USD" ? TipoCambio : 1m) * (1m + Margen / 100m) * (1m + Igv / 100m);
    public decimal EnSoles(decimal importe) => Math.Round(importe * Factor, 2, MidpointRounding.AwayFromZero);
    public bool FichaCompleta => Campos.Count > 0 && Campos.All(c =>
        c.TipoDato == "LISTA" && c.Obligatorio && c.Opciones.Count(o => o.EsPredeterminado && o.PrecioAdicional == 0m) == 1);
    public List<SeleccionOpcionViewModel> Seleccionar(int[] opciones)
    {
        if (!FichaCompleta || opciones.Length != Campos.Count || opciones.Distinct().Count() != opciones.Length)
            throw new InvalidOperationException("Selecciona una opción válida por característica.");
        var ids = opciones.ToHashSet();
        var resultado = new List<SeleccionOpcionViewModel>();
        foreach (var campo in Campos)
        {
            var elegidas = campo.Opciones.Where(o => ids.Contains(o.IdOpcion)).ToList();
            if (elegidas.Count != 1)
                throw new InvalidOperationException("Una opción ya no está disponible. Actualiza la página.");
            var opcion = elegidas[0];
            resultado.Add(new SeleccionOpcionViewModel
            {
                IdOpcion = opcion.IdOpcion, Nombre = campo.Nombre, Unidad = campo.UnidadMedida,
                Valor = opcion.Valor, Recargo = opcion.PrecioAdicional, EsBase = opcion.EsPredeterminado
            });
        }
        return resultado;
    }
    public int Preparacion(IEnumerable<SeleccionOpcionViewModel> opciones) =>
        DiasEstandar + (opciones.Any(o => !o.EsBase) ? DiasAdicionales : 0);
}

public class CampoConfiguradorViewModel
{
    public int IdCaracteristica { get; set; }
    public string Nombre { get; set; } = "";
    public string? UnidadMedida { get; set; }
    public string TipoDato { get; set; } = "";
    public bool Obligatorio { get; set; }
    public List<OpcionConfiguradorViewModel> Opciones { get; set; } = new();
}

public class OpcionConfiguradorViewModel
{
    public int IdOpcion { get; set; }
    public string Valor { get; set; } = "";
    public decimal PrecioAdicional { get; set; }
    public bool EsPredeterminado { get; set; }
}

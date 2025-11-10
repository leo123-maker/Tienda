using Microsoft.Maui.Platform;

namespace Tienda;

public partial class Individual : ContentPage
{
    List<cliente> listado = new();
    int actual = 0;
    String ruta = Path.Combine(AppContext.BaseDirectory, "Archivos", "datos.txt");
	public Individual()
	{
		InitializeComponent();
        cargar();
	}

    private void cargar()
    {
        if (!File.Exists(ruta)) return;
        var lineas = File.ReadAllLines(ruta);
        listado.Clear();
        foreach (var linea in lineas)
        {
            var partes = linea.Split('#');
            if(partes.Length >= 6)
            {
                listado.Add(new cliente()
                {
                    Nombre = partes[0],
                    Apellido = partes[1],
                    Ciudad = partes[2],
                    Correo = partes[3],
                    Comentario = partes[4],
                    VIP = partes[5].ToLower() == "true"
                });
            }
        }
        listado = listado.OrderBy(c => c.Apellido)
            .ThenBy(c => c.Nombre)
            .ToList();
    }
    public void mostrar()
    {
        if (listado.Count == 0) return;

        if(actual < 0) actual = 0;
        if(actual >= listado.Count) actual = listado.Count - 1;
       
        BindingContext = listado[actual];

    }
    private void Buscador_TextChanged(object sender, TextChangedEventArgs e)
    {
        String texto = Buscador.Text?.Trim().ToLower();
        if(string.IsNullOrEmpty(texto))
        {
            actual = 0;
        }
        else
        {
            var indice =listado.FindIndex(c=>
                c.Nombre.ToLower().Contains(texto) ||
                c.Correo.ToLower().Contains(texto));
            if(indice != -1)
            {
                actual = indice;
            }
            mostrar();
        }
    }

    private void Anterior(object sender, EventArgs e)
    {
        if(actual > 0)
        {
            actual--;
            mostrar();
        }
    }

    private void Siguiente(object sender, EventArgs e)
    {
        if(actual < listado.Count - 1)
        {
            actual++;
            mostrar();
        }
    }
    public class cliente()
    {
        public String Nombre { get; set; }
        public String Apellido { get; set; }
        public String Ciudad { get; set; }
        public String Correo { get; set; }
        public String Comentario { get; set; }
        public bool VIP { get; set; }
    }
}
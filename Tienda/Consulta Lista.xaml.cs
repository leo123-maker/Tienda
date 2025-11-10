namespace Tienda;

public partial class Consulta_Lista : ContentPage
{
	List<cliente> listado = new();
	String ruta = Path.Combine(AppContext.BaseDirectory,"Archivos","datos.txt");
    public Consulta_Lista()
	{
		InitializeComponent();
		cargado();
    }
	private void cargado()
	{
		if (File.Exists(ruta))
		{
			var lineas = File.ReadAllLines(ruta);
			listado.Clear();
			foreach (var linea in lineas)
			{
				var partes = linea.Split('#');
				if(partes.Length >= 6)
				{
					listado.Add(new cliente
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

			var ciudades = listado
				.Select(c => c.Ciudad)
				.Distinct()
			    .OrderBy(c=> c)
				.ToList();

			pickerCiudad.Items.Clear();
			pickerCiudad.Items.Add("Todas");
			foreach (var ciudad in ciudades) { 
				pickerCiudad.Items.Add(ciudad);
				pickerCiudad.SelectedIndex = 0;

				filtrarcliente();
            }
        }
	}
	private void filtrado(object sender, EventArgs e)
	{
		filtrarcliente();
    }
	
		
	public class cliente
	{
		public String Nombre { get; set; }
		public String Apellido { get; set; }
		public String Ciudad { get; set; }
		public String Correo { get; set; }
		public String Comentario { get; set; }
		public bool VIP { get; set; }

    }

    private void filtrarcliente()
    {
		String seleccion = pickerCiudad.SelectedItem?.ToString() ?? "Todas";
		String VIP = exclusivo.SelectedItem?.ToString() ?? "Todos";

		var filtro = listado.Where(c =>
		(seleccion == "Todas" || c.Ciudad == seleccion)
		&& (VIP == "Todos" || (VIP == "VIP" && c.VIP) ||
		(VIP == "NO VIP" && !c.VIP))).ToList();
		 
		lista.ItemsSource = filtro;
    }
}
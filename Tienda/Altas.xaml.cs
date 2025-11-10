namespace Tienda;
using System.IO;
using System.Linq;
using Microsoft.Maui.Controls;
public partial class Altas : ContentPage
{
	String ruta = Path.Combine(AppContext.BaseDirectory,"Archivos","datos.txt");
	public Altas()
	{
		InitializeComponent();
        cargarcliente();
		
    }
	private void limpiado()
	{
        Nombre.Text = "";
        Apellido.Text = "";
        Ciudad.Text = "";
        Correo.Text = "";
        Comentario.Text = "";
        VIP.IsChecked = false;
		picker.SelectedIndex = -1;
    }
	private void limpiar(object sender, EventArgs a)
	{
		Nombre.Text = "";
		Apellido.Text = "";
		Ciudad.Text = "";
		Correo.Text = "";
		Comentario.Text = "";
		VIP.IsChecked = false;
    }
	private async void añadiendo(object sender, EventArgs a)
	{
		if (!validos())
		{
			await DisplayAlert("Error", "Faltan datos por completar", "OK");
			return;
        }
		var lineas = File.ReadLines(ruta).ToList();
		if(lineas.Any(l => l.Split('#')[3] == Correo.Text.Trim()))
		{
			await DisplayAlert("Error", "Ya existe alguien con ese correo", "OK");
			return;
		}
		var nuevo = $"{Nombre.Text}#{Apellido.Text}#{Ciudad.Text}#{Correo.Text}#{Comentario.Text}#{VIP.IsChecked}";
		lineas.Add(nuevo);
		File.WriteAllLines(ruta, lineas);
		cargarcliente();
		await DisplayAlert("Exito", "Se añadio el nuevo cliente correctamente", "OK");
		limpiado();

    }

	private async void modifico(object sender, EventArgs i)
	{
        if (!validos())
        {
            await DisplayAlert("Error", "Faltan datos por completar", "OK");
            return;
        }
		var lineas = File.ReadAllLines(ruta).ToList();
		var indice = lineas.FindIndex(l => l.Split("#")[3] == Correo.Text.Trim());

		if(indice == -1)
		{
			await DisplayAlert("Error","Cliente no encontrado","Ok");
			return;
		}
		var modificar = $"{Nombre.Text}#{Apellido.Text}#{Ciudad.Text}#{Correo.Text}#{Comentario.Text}#{VIP.IsChecked}";
		lineas[indice] = modificar;
		File.WriteAllLines(ruta,lineas);
		cargarcliente();
		await DisplayAlert("Exito","Cliente modicado Correctamente","Ok");
		limpiado();
    }
	private async void borrado(object sender, EventArgs a)
	{
		if (String.IsNullOrWhiteSpace(Correo.Text))
		{
			await DisplayAlert("Error","Debes ingresar el correo del cliente a Borrar","Ok");
			return;
		}
		var lineas = File.ReadLines(ruta).ToList();
		var contador = lineas.Count;
		lineas = lineas.Where(l=> l.Split('#')[3] != Correo.Text.Trim()).ToList();

		if(lineas.Count == contador)
		{
			await DisplayAlert("Error", "Cliente no encontrado", "OK");
			return;
		}
		File.WriteAllLines(ruta, lineas);
		cargarcliente();
		await DisplayAlert("Exito","Cliente Borrado Correctamente","OK");
		limpiado();
    }
	private bool validos()
	{
		return !String.IsNullOrEmpty(Nombre.Text) &&
			   !String.IsNullOrEmpty(Apellido.Text) &&
			   !String.IsNullOrEmpty(Ciudad.Text) &&
			   !String.IsNullOrEmpty(Correo.Text) &&
			   !String.IsNullOrEmpty(Comentario.Text);
    }
	

	private void seleccion(object sender, EventArgs a)
	{
		var elegido = picker.SelectedItem?.ToString();
		if(String.IsNullOrEmpty(elegido)) return;

		var lineas = File.ReadAllLines(ruta);
		foreach (var linea in lineas)
		{
			var partes = linea.Split('#');
            if ($"{partes[0]} {partes[1]}" == elegido)
            {
				Nombre.Text = partes[0];
				Apellido.Text = partes[1];
				Ciudad.Text = partes[2];
				Correo.Text = partes[3];
				Comentario.Text = partes[4];
				VIP.IsChecked = partes[5].ToLower() == "true";
				break;
            }
        }
    }
	private void cargarcliente()
	{
		if(!File.Exists(ruta)) return;
		var lineas = File.ReadAllLines(ruta);
		picker.Items.Clear();

		foreach(var linea in lineas)
		{
			var partes = linea.Split('#');
			if(partes.Length >= 6)
			{
				picker.Items.Add($"{partes[0]} {partes[1]}");
            }
        }
    }
	
}
using System.Text.RegularExpressions;

namespace ProyectoRegistro;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnEnviarClicked(object sender, EventArgs e)
    {
        // Validaciones
        if (!Regex.IsMatch(txtIdentificacion.Text ?? "", @"^\d+$"))
        {
            await DisplayAlert("Error", "La identificación solo debe contener números.", "OK");
            return;
        }

        if (!Regex.IsMatch(txtApellidoPaterno.Text ?? "", @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$") ||
            !Regex.IsMatch(txtApellidoMaterno.Text ?? "", @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$") ||
            !Regex.IsMatch(txtNombres.Text ?? "", @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$"))
        {
            await DisplayAlert("Error", "Los nombres y apellidos solo deben contener letras.", "OK");
            return;
        }

        if (txtCorreo.Text != txtConfirmarCorreo.Text)
        {
            await DisplayAlert("Error", "Los correos no coinciden.", "OK");
            return;
        }

        // Crear contenido para guardar
        string contenido = $"Identificación: {tipoIdentificacion.SelectedItem} {txtIdentificacion.Text}\n" +
                           $"Apellidos: {txtApellidoPaterno.Text} {txtApellidoMaterno.Text}\n" +
                           $"Nombres: {txtNombres.Text}\n" +
                           $"Teléfono: {txtTelefono.Text}\n" +
                           $"Correo: {txtCorreo.Text}\n" +
                           $"Carrera: {pickerCarrera.SelectedItem}\n" +
                           $"Modalidad: {pickerModalidad.SelectedItem}\n" +
                           $"Campus: {pickerCampus.SelectedItem}\n" +
                           $"Fecha Registro: {DateTime.Now}";

        string filePath = Path.Combine(FileSystem.AppDataDirectory, "registro.txt");
        File.WriteAllText(filePath, contenido);

        await DisplayAlert("Éxito", $"Datos guardados en:\n{filePath}", "OK");

        // 🔹 Limpiar todos los campos después de guardar
        tipoIdentificacion.SelectedItem = null;
        txtIdentificacion.Text = string.Empty;
        txtApellidoPaterno.Text = string.Empty;
        txtApellidoMaterno.Text = string.Empty;
        txtNombres.Text = string.Empty;
        txtTelefono.Text = string.Empty;
        txtCorreo.Text = string.Empty;
        txtConfirmarCorreo.Text = string.Empty;
        pickerCarrera.SelectedItem = null;
        pickerModalidad.SelectedItem = null;
        pickerCampus.SelectedItem = null;
    }
}
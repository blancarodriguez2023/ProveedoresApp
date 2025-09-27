using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProveedoresApp.Models;
using ProveedoresApp.Services;
using System.Collections.ObjectModel;

namespace ProveedoresApp.ViewModels
{
    public partial class ProveedorViewModel : ObservableObject
    {
        private DataBaseService _dbService;

        [ObservableProperty]
        private Proveedor _proveedorSeleccionado;

        [ObservableProperty]
        private ObservableCollection<Proveedor> _proveedorCollection;

        public ProveedorViewModel()
        {
            _dbService = new DataBaseService();
            ProveedorCollection = new ObservableCollection<Proveedor>();
            LoadProveedoresCommand.ExecuteAsync(null);
            ProveedorSeleccionado = new Proveedor();
        }

        [RelayCommand]
        private async Task LoadProveedores()
        {
            var proveedores = await _dbService.GetAllProveedores();
            ProveedorCollection.Clear();

            foreach (var p in proveedores)
            {
                ProveedorCollection.Add(p);
            }
        }

        [RelayCommand]
        private async Task GuardarProveedor()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ProveedorSeleccionado.Nombre))
                {
                    Alerta("Escriba el nombre del proveedor");
                    return;
                }

                if (ProveedorSeleccionado.Id == 0)
                {
                    await _dbService.CreateProveedor(ProveedorSeleccionado);
                }
                else
                {
                    await _dbService.UpdateProveedor(ProveedorSeleccionado);
                }

                await LoadProveedores();
                ProveedorSeleccionado = new Proveedor();
            }
            catch (Exception ex)
            {
                Alerta($"Ha ocurrido un error: {ex.Message}");
            }
        }

        [RelayCommand]
        private void CrearProveedor()
        {
            ProveedorSeleccionado = new Proveedor();
        }

        [RelayCommand]
        private async Task EliminarProveedor()
        {
            try
            {
                if (ProveedorSeleccionado == null || ProveedorSeleccionado.Id == 0)
                {
                    Alerta("Debe seleccionar un proveedor a eliminar");
                    return;
                }

                bool respuesta = await Application.Current!.MainPage!.DisplayAlert("ELIMINAR PROVEEDOR", "¿Desea eliminar este proveedor?", "Si", "No");

                if (respuesta)
                {
                    await _dbService.DeleteProveedor(ProveedorSeleccionado);
                    await LoadProveedores();
                    ProveedorSeleccionado = new Proveedor();
                    Alerta("Proveedor eliminado correctamente.");
                }
            }
            catch (Exception ex)
            {
                Alerta($"Ha ocurrido un error: {ex.Message}");
            }
        }

        private void Alerta(string mensaje)
        {
            Application.Current!.MainPage!.DisplayAlert("", mensaje, "Aceptar");
        }
    }
}
using ProveedoresApp.Models;

namespace ProveedoresApp.Services
{
    public interface IDataBaseService
    {
        public Task<List<Proveedor>> GetAllProveedores();
        public Task<int> CreateProveedor(Proveedor proveedor);
        public Task<int> UpdateProveedor(Proveedor proveedor);
        public Task<int> DeleteProveedor(Proveedor proveedor);
    }
}
using ProveedoresApp.Models;
using SQLite;

namespace ProveedoresApp.Services
{
    public class DataBaseService : IDataBaseService
    {
        private SQLiteAsyncConnection _db;

        public DataBaseService()
        {
            string dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Proveedores.db3");
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<Proveedor>();
        }

        public async Task<List<Proveedor>> GetAllProveedores()
        {
            return await _db.Table<Proveedor>().OrderBy(p => p.Nombre).ToListAsync();
        }

        public async Task<int> CreateProveedor(Proveedor proveedor)
        {
            return await _db.InsertAsync(proveedor);
        }

        public async Task<int> UpdateProveedor(Proveedor proveedor)
        {
            return await _db.UpdateAsync(proveedor);
        }

        public async Task<int> DeleteProveedor(Proveedor proveedor)
        {
            return await _db.DeleteAsync(proveedor);
        }
    }
}

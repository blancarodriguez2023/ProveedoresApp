using SQLite;

namespace ProveedoresApp.Models
{
    [Table("Proveedor")]
    public class Proveedor
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull]
        public string Nombre { get; set; }

        public string Empresa { get; set; }

        public string Telefono { get; set; }

        public string Email { get; set; }

        public string Direccion { get; set; }

        public bool Activo { get; set; }
    }
}
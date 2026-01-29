using AuthApiTest.Models.AuthApiTest.Models;

namespace AuthApiTest.Models
{
    public class Incidencia
    {
        public int Id { get; set; }
        public string CodigoInterno { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }

        public int CategoriaId { get; set; }
        public CatCategoria Categoria { get; set; }

        public int SeveridadId { get; set; }
        public CatSeveridad Severidad { get; set; }

        public DateTime FechaRegistro { get; set; }
        public string Estado { get; set; }

        public int UsuarioCreacion { get; set; }
        public Usuario Usuario { get; set; }
    }
}

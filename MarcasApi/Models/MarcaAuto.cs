using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MarcasApi.Models
{
    public class MarcaAuto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string PaisOrigen { get; set; } = string.Empty;
        public int AñoFundacion { get; set; }
        public bool Activa { get; set; } = true;
    }
}

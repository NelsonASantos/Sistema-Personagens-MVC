using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaPersonagensMVC.Models
{
    public abstract class Personagem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nome { get; set; }= string.Empty;

        [Range(1, 100)]
        public int Nivel { get; set; }

        [NotMapped]
        public abstract int Poder { get; }

        public abstract string Tipo { get; }
    }
}

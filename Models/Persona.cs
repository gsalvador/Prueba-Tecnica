using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models
{
    [Table("persona")]
    public class Persona
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int persona_id { get; set; }

        [Required]
        [MaxLength(50)]
        public string persona_nombre { get; set; } = string.Empty;

        [Required]
        public char persona_genero { get; set; } = 'M';

        [Required]
        public int persona_edad { get; set; } = 0;

        [Required]
        [MaxLength(13)]
        public string persona_nip { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string persona_direccion { get; set; } = string.Empty;

        [Required]
        [MaxLength(10)]
        public string persona_telefono { get; set; } = string.Empty;
    }    
}
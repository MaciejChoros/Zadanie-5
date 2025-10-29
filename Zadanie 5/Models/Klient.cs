using System.ComponentModel.DataAnnotations;

namespace Zadanie_5.Models
{
    public class Klient
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(50)]
        public required string imie { get; set; }

        [MaxLength(50)]
        public required string nazwisko { get; set; }

        [MaxLength(11)]
        public required string PESEL { get; set; }

        [Required]
        public int BirthYear { get; set; }

        [Required]
        public int Plec { get; set; }
    }
}

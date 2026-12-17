using System.ComponentModel.DataAnnotations;

namespace VisualProgFakaev_lab5.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "”кажите название фильма")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "ƒлина названи€ от 1 до 100 символов")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "”кажите режиссера")]
        public string Director { get; set; } = string.Empty;

        [Range(1895, 2100, ErrorMessage = "”кажите корректный год выхода (1895Ц2100)")]
        public int ReleaseYear { get; set; } = DateTime.Now.Year;

        [Range(1, 10, ErrorMessage = "–ейтинг должен быть от 1 до 10")]
        public double Rating { get; set; } = 8.0;
    }
}

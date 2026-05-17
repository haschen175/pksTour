using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TouristGuide.Models
{
    /// <summary>
    /// Модель достопримечательности
    /// </summary>
    public class Attraction
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AttractionId { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Название")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(5000)]
        [Display(Name = "Описание")]
        public string Description { get; set; } = string.Empty;

        [StringLength(2000)]
        [Display(Name = "История")]
        public string History { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Фотография (URL)")]
        public string PhotoUrl { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Часы работы")]
        public string WorkingHours { get; set; } = string.Empty;

        [Display(Name = "Стоимость посещения (рубли)")]
        public decimal? EntryPrice { get; set; }

        [Display(Name = "Дата создания")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Внешний ключ на город
        [ForeignKey("City")]
        [Display(Name = "Город")]
        public int CityId { get; set; }

        // Навигационное свойство
        public virtual City? City { get; set; }
    }
}

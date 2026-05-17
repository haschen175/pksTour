using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TouristGuide.Models
{
    /// <summary>
    /// Модель города
    /// </summary>
    public class City
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CityId { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Название")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Регион")]
        public string Region { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Население")]
        public int Population { get; set; }

        [StringLength(1000)]
        [Display(Name = "Краткое описание")]
        public string ShortDescription { get; set; } = string.Empty;

        [StringLength(5000)]
        [Display(Name = "Полное описание")]
        public string FullDescription { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "История")]
        public string History { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Герб (URL)")]
        public string CoatOfArmsUrl { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Фотография (URL)")]
        public string PhotoUrl { get; set; } = string.Empty;

        [Display(Name = "Дата создания")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Связь с достопримечательностями
        public virtual ICollection<Attraction> Attractions { get; set; } = new List<Attraction>();
    }
}

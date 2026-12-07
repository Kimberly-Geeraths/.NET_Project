

namespace Zwemclub.ViewModels.WedstrijdReeksen
{
    public class WedstrijdReeksCreateViewModel
    {
        public int WedstrijdId { get; set; }

        [ValidateNever] // Wedstrijdnaam wordt alleen getoond in de view en hoeft daarom niet gevalideerd te worden.
        public string WedstrijdNaam { get; set; } = string.Empty;

        [Display(Name = "Reekstype:")]
        [Required(ErrorMessage ="Selecteer een reekstype.")]
        public int? ReeksTypeId { get; set; }


        [Display(Name ="Geslacht:")]
        [Required(ErrorMessage ="Selecteer een geslacht.")]
        public int? GeslachtId { get; set; }

        [Display(Name ="Startuur:")]
        [Required(ErrorMessage = "Het startuur is verplicht.")]
        [MaxLength(256)]
        [RegularExpression(@"^([01][0-9]|2[0-3]):[0-5][0-9]$", ErrorMessage = "Geef een geldig startuur op (HH:mm).")]
        public string Startuur { get; set; } = string.Empty;


        [Display(Name = "Maximaal aantal inschrijvingen:")]
        [Required(ErrorMessage = "Het maximale aantal inschrijvingen is verplicht.")]
        [Range(1, int.MaxValue, ErrorMessage ="Minimaal 1 inschrijving is verplicht.")]
        public int? MaxAantalInschrijvingen { get; set; }

        [ValidateNever]// De keuzelijsten worden niet meegestuurd bij de POST.
                       // ValidateNever voorkomt dat ModelState deze onterecht als verplicht beschouwt.
        public SelectList ReeksTypes { get; set; } = null!;

        [ValidateNever]// De keuzelijsten worden niet meegestuurd bij de POST.
                       // ValidateNever voorkomt dat ModelState deze onterecht als verplicht beschouwt.
        public SelectList Geslachten { get; set; } = null!;



    }
}

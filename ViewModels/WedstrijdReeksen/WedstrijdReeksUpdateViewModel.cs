
namespace Zwemclub.ViewModels.WedstrijdReeksen
{
    public class WedstrijdReeksUpdateViewModel
    {
        public int Id { get; set; }
        public int WedstrijdId { get; set; }

        [ValidateNever]
        public string WedstrijdNaam { get; set; } = string.Empty;

        [Display(Name = "Reekstype:")]
        [Required(ErrorMessage = "Selecteer een reekstype.")]
        public int? ReeksTypeId { get; set; }


        [Display(Name = "Geslacht:")]
        [Required(ErrorMessage = "Selecteer een geslacht.")]
        public int? GeslachtId { get; set; }

        [Display(Name = "Startuur:")]
        [Required(ErrorMessage = "Het startuur is verplicht.")]
        [RegularExpression(@"^([01][0-9]|2[0-3]):[0-5][0-9]$", ErrorMessage = "Geef een geldig startuur op (HH:mm).")]
        [MaxLength(256)]
        public string Startuur { get; set; } = string.Empty;
        
        [ValidateNever]
        public bool HeeftActieveInschrijvingen { get; set; }

        [Display(Name = "Maximaal aantal inschrijvingen:")]
        [Required(ErrorMessage = "Het maximale aantal inschrijvingen is verplicht.")]
        [Range(1, int.MaxValue, ErrorMessage = "Minimaal 1 inschrijving is verplicht.")]
        public int? MaxAantalInschrijvingen { get; set; }

        [ValidateNever]// De keuzelijsten worden niet meegestuurd bij de POST.
                       // ValidateNever voorkomt dat ModelState deze onterecht als verplicht beschouwt.
        public SelectList ReeksTypes { get; set; } = null!;

        [ValidateNever]// De keuzelijsten worden niet meegestuurd bij de POST.
                       // ValidateNever voorkomt dat ModelState deze onterecht als verplicht beschouwt.
        public SelectList Geslachten { get; set; } = null!;

    }

}

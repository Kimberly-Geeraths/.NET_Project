namespace Zwemclub.ViewModels.WedstrijdReeksen
{
    public class WedstrijdReeksViewModel
    {
        public int Id { get; set; }
        public int ReeksTypeId { get; set; }

        [Display(Name = "Reekstype")]
        public string ReeksTypeNaam { get; set; } = string.Empty;
        public int GeslachtId { get; set; }

        [Display(Name = "Geslacht")]
        public string GeslachtNaam { get; set; } = string.Empty;

        [Required]
        [MaxLength(256)]
        [RegularExpression(@"^([01][0-9]|2[0-3]):[0-5][0-9]$", ErrorMessage = "Geef een geldig startuur op (HH:mm).")]
        public string Startuur { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Minimaal 1 inschrijving is vereist")]
        [Display(Name = "Inschrijvingen")]
        public int MaxAantalInschrijvingen { get; set; }

        public int AantalInschrijvingen { get; set; }

        [Display(Name = "Wedstrijd")]
        public string WedstrijdNaam { get; set; } = string.Empty;
        public int WedstrijdId { get; set; }
    }
}

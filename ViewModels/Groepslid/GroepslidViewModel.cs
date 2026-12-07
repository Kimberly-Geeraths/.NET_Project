using System.ComponentModel;

namespace Zwemclub.ViewModels
{
    public class GroepslidViewModel
    {
        public string Id { get; set; } = string.Empty;

        [DisplayName("Lidnummer")]
        public string UniekNummer { get; set; } = string.Empty;
        public string? Voornaam { get; set; }
        public string? Naam { get; set; }

        public bool IsActief { get; set; }
    }
}

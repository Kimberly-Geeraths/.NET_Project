namespace Zwemclub.ViewModels
{
    public class GroepslidDetailsViewModel
    {
        public string Id { get; set; } = string.Empty;

        public string UniekNummer { get; set; } = string.Empty;

        public string Voornaam { get; set; } = string.Empty;

        public string Naam { get; set; } = string.Empty;

        public DateOnly? Geboortedatum { get; set; }

        public string? FederatieNummer { get; set; }

        public string Geslacht { get; set; } = string.Empty;

        public bool ZitInMijnGroep { get; set; }

        public bool IsActief { get; set; }


        public ICollection<TrainerGroepViewModel> TrainersAlsZwemmer { get; set; } = [];

    }
}

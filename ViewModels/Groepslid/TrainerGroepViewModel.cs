namespace Zwemclub.ViewModels
{
    public class TrainerGroepViewModel
    {
        public string Voornaam { get; set; } = string.Empty;

        public string Naam { get; set; } = string.Empty;

        public DateOnly DatumVanaf { get; set; }

        public DateOnly? DatumTot { get; set; }

        public override string ToString()
        {
            return $"{Voornaam} {Naam}";
        }
    }
}

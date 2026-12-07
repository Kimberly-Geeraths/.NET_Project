namespace Zwemclub.ViewModels.WedstrijdReeksen
{
    public class WedstrijdReeksDeleteViewModel
    {
        public int Id { get; set; }
        public int WedstrijdId { get; set; }
        public string ReeksTypeNaam { get; set; } = string.Empty;

        public string GeslachtNaam { get; set; } = string.Empty;

        public string WedstrijdNaam { get; set; } = string.Empty;

        public string Startuur { get; set; } = string.Empty;
    }
}

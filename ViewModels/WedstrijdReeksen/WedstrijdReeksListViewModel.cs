
namespace Zwemclub.ViewModels.WedstrijdReeksen
{
    public class WedstrijdReeksListViewModel
    {
        public IEnumerable<WedstrijdReeksViewModel> WedstrijdReeksen { get; set; } = new List<WedstrijdReeksViewModel>();

        public int? WedstrijdId { get; set; }
        public SelectList Wedstrijden { get; set; } = null!;
    }
}

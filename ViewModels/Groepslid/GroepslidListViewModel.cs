namespace Zwemclub.ViewModels
{
    public class GroepslidListViewModel
    {
        public IEnumerable<GroepslidViewModel> MijnZwemmers { get; set; } = new List<GroepslidViewModel>();

        public IEnumerable<GroepslidViewModel> BeschikbareZwemmers { get; set; } = new List<GroepslidViewModel>();
    }
}

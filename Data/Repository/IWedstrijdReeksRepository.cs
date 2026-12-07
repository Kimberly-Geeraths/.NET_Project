namespace Zwemclub.Data.Repository
{
    public interface IWedstrijdReeksRepository : IGenericRepository<WedstrijdReeks>
    {
        Task<IEnumerable<WedstrijdReeks>> GetWedstrijdReeksenMetRelatiesAsync();

        Task<IEnumerable<WedstrijdReeks>> GetWedstrijdReeksenByWedstrijdIdAsync(int wedstrijdId);

        Task<WedstrijdReeks?> GetWedstrijdReeksMetRelatiesAsync(int id);
    }
}

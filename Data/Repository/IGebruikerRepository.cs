namespace Zwemclub.Data.Repository
{
    public interface IGebruikerRepository : IGenericRepository<CustomUser>
    {
        Task<IEnumerable<CustomUser>> GetGebruikersAsync(string? zoekterm);

        Task<bool> FederatieNummerBestaatAsync(
            string federatieNummer, string? gebruikerId = null);

        Task<bool> UniekNummerBestaatAsync(string uniekNummer);

        Task<IEnumerable<string>> GetUniekeNummersAsync();

        Task<IEnumerable<CustomUser>> GetGroepsledenAsync();

        Task<IEnumerable<CustomUser>> GetMijnGroepsledenAsync(string trainerId);

        Task<CustomUser?> GetGroepslidByIdAsync(string id);

    }
}

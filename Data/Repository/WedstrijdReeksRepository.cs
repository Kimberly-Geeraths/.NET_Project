namespace Zwemclub.Data.Repository
{
    public class WedstrijdReeksRepository(ZwemclubContext context)
        : GenericRepository<WedstrijdReeks>(context), IWedstrijdReeksRepository
    {
        public async Task<IEnumerable<WedstrijdReeks>> GetWedstrijdReeksenByWedstrijdIdAsync(int wedstrijdId)
        {
            return await context.Set<WedstrijdReeks>()
                .Where(x => x.WedstrijdId == wedstrijdId && !x.IsVerwijderd)
                    .Include(x => x.Geslacht)
                    .Include(x => x.ReeksType)
                    .Include(x => x.Wedstrijd)
                    .Include(x => x.Inschrijvingen)
                    .ToListAsync();


        }

        public async Task<IEnumerable<WedstrijdReeks>> GetWedstrijdReeksenMetRelatiesAsync()
        {
            return await context.Set<WedstrijdReeks>()
                .Where(x => !x.IsVerwijderd)
                .Include(x => x.Geslacht)
                .Include(x => x.ReeksType)
                .Include(x => x.Wedstrijd)
                .Include(x => x.Inschrijvingen)
                .ToListAsync();
        }

        public async Task<WedstrijdReeks?> GetWedstrijdReeksMetRelatiesAsync(int id)
        {
            return await context.Set<WedstrijdReeks>()
                .Include(x => x.Geslacht)
                .Include(x => x.ReeksType)
                .Include(x => x.Wedstrijd)
                .Include(x => x.Inschrijvingen)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsVerwijderd);
        }

    }
}

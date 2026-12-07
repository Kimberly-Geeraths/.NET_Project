namespace Zwemclub.Data.Repository
{
    public class GebruikerRepository(ZwemclubContext context)
        : GenericRepository<CustomUser>(context), IGebruikerRepository
    {
        public async Task<IEnumerable<CustomUser>> GetGebruikersAsync(string? zoekterm)
        {
            var query = context.Set<CustomUser>()
                .AsNoTracking()
                .Where(g => g.IsVerwijderd != true)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(zoekterm))
            {
                string zoek = zoekterm.Trim();

                query = query.Where(g =>
                    (g.Naam != null && g.Naam.Contains(zoek)) ||
                    (g.Voornaam != null && g.Voornaam.Contains(zoek)));
            }

            return await query
                .OrderBy(g => g.Naam)
                .ThenBy(g => g.Voornaam)
                .ToListAsync();
        }

        public Task<bool> FederatieNummerBestaatAsync(
            string federatieNummer, string? gebruikerId = null)
        {
            return context.Set<CustomUser>()
                .AnyAsync(g => g.FederatieNummer == federatieNummer &&
                    (gebruikerId == null || g.Id != gebruikerId));
        }

        public Task<bool> UniekNummerBestaatAsync(string uniekNummer)
        {
            return context.Set<CustomUser>()
                .AnyAsync(g => g.UniekNummer == uniekNummer);
        }

        public async Task<IEnumerable<string>> GetUniekeNummersAsync()
        {
            return await context.Set<CustomUser>()
                .Where(g => g.UniekNummer.StartsWith("ZC-"))
                .Select(g => g.UniekNummer)
                .ToListAsync();
        }

        public async Task<IEnumerable<CustomUser>> GetGroepsledenAsync()
        {
            return await context.Set<CustomUser>()
                .AsNoTracking()
                .Where(g => g.IsVerwijderd != true)
                //Controleert of de gebruiker de rol zwemmer heeft
                .Where(g => context.UserRoles.Any(ur =>
                ur.UserId == g.Id &&
                context.Roles.Any(r =>
                r.Id == ur.RoleId && r.Name == "Zwemmer")))
                .OrderByDescending(g => g.IsActief)
                .ThenBy(g => g.Naam)
                .ThenBy(g => g.Voornaam)
                .ToListAsync();
        }

        public async Task<IEnumerable<CustomUser>> GetMijnGroepsledenAsync(string trainerId)
        {
            DateOnly vandaag = DateOnly.FromDateTime(DateTime.Today);

            return await context.Set<CustomUser>()
                .AsNoTracking()
                .Where(g => g.IsVerwijderd != true)
                .Where(g => context.UserRoles.Any(ur =>
                    ur.UserId == g.Id &&
                    context.Roles.Any(r =>
                        r.Id == ur.RoleId && r.Name == "Zwemmer")))
                // Controleert of de zwemmer in de groep van de trainer zit
                .Where(g => g.TrainersAlsZwemmer.Any(t =>
                    t.TrainerId == trainerId &&
                    t.DatumVanaf <= vandaag &&
                    (t.DatumTot == null || t.DatumTot > vandaag)))
                .OrderByDescending(g => g.IsActief)
                .ThenBy(g => g.Naam)
                .ThenBy(g => g.Voornaam)
                .ToListAsync();
        }

        public Task<CustomUser?> GetGroepslidByIdAsync(string id)
        {
            return context.Set<CustomUser>()
                .AsNoTracking()
                .Include(g => g.TrainersAlsZwemmer)
                .ThenInclude( t => t.Trainer)
                .Include(g => g.Geslacht)
                //Controleert of de gebruiker de rol zwemmer heeft
                .Where(g=> context.UserRoles.Any(ur => 
                ur.UserId == g.Id && context.Roles.Any(r =>
                r.Id == ur.RoleId && r.Name == "Zwemmer")))
                .FirstOrDefaultAsync(g =>
                    g.Id == id &&
                    g.IsVerwijderd != true);
        }
    }
}
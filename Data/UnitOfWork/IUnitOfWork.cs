namespace Zwemclub.Data.UnitOfWork
{
    public interface IUnitOfWork
    {
        IGebruikerRepository Gebruikers { get; }
        IGenericRepository<GebruikerCarpool> GebruikerCarpools { get; }
        IGenericRepository<Parameter> Parameters { get; }
        IGenericRepository<TrainerGroep> TrainerGroepen { get; }
        IGenericRepository<ReeksType> ReeksTypes { get; }
        IGenericRepository<InschrijvingWedstrijd> InschrijvingWedstrijden { get; }
        IWedstrijdReeksRepository WedstrijdReeksen { get; }
        IGenericRepository<Carpool> Carpools { get; }
        IGenericRepository<Mail> Mails { get; }
        IMailQueueRepository MailQueues { get; }
        IGenericRepository<VoogdZwemmer> VoogdZwemmers { get; }
        IGenericRepository<Plaats> Plaatsen { get; }
        IGenericRepository<Geslacht> Geslachten { get; }
        IGenericRepository<Wedstrijd> Wedstrijden { get; }
        Task SaveChangesAsync();
    }
}

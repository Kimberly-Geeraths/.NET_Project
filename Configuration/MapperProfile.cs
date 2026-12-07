

namespace Zwemclub.Configuration
{
    public class MapperProfile : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // Voeg concrete mappings toe zodra er viewmodels zijn.

            // Gebruikersbeheer
            config.NewConfig<GebruikerUpdateViewModel, CustomUser>()
                .Map(dest => dest.IsActief, src => src.IsActief)
                .Map(dest => dest.FederatieNummer, src =>
                    src.RolNaam == "Zwemmer" &&
                    !string.IsNullOrWhiteSpace(src.FederatieNummer)
                        ? src.FederatieNummer.Trim()
                        : null)
                .IgnoreNonMapped(true);
            config.NewConfig<WedstrijdReeks, WedstrijdReeksViewModel>()
                .Map(dest => dest.ReeksTypeNaam, src => src.ReeksType.Naam)
                .Map(dest => dest.GeslachtNaam, src => src.Geslacht.Naam)
                .Map(dest => dest.WedstrijdNaam, src => src.Wedstrijd.Naam)
                .Map(dest => dest.AantalInschrijvingen, src => src.Inschrijvingen.Count(x => !x.IsVerwijderd && x.DatumAnnulatie == null));

            config.NewConfig<WedstrijdReeks, WedstrijdReeksDeleteViewModel>()
                .Map(dest => dest.ReeksTypeNaam, src => src.ReeksType.Naam)
                .Map(dest => dest.GeslachtNaam, src => src.Geslacht.Naam)
                .Map(dest => dest.WedstrijdNaam, src => src.Wedstrijd.Naam);

            config.NewConfig<TrainerGroep, TrainerGroepViewModel>()
                .Map(dest => dest.Voornaam, src => src.Trainer.Voornaam)
                .Map(dest => dest.Naam, src => src.Trainer.Naam);

            config.NewConfig<CustomUser, GroepslidDetailsViewModel>()
                .Map(dest => dest.Geslacht, src => src.Geslacht != null ? src.Geslacht.Naam : "");

        }
    }
}

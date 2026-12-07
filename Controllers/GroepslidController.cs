namespace Zwemclub.Controllers
{
  [Authorize(Roles = "Trainer")]
    public class GroepslidController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<CustomUser> _userManager;

        public GroepslidController(IUnitOfWork unitOfWork, UserManager<CustomUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            string? trainerId = _userManager.GetUserId(User);

            if (trainerId == null)
            {
                return Challenge();
            }

            var alleZwemmers = await _unitOfWork.Gebruikers.GetGroepsledenAsync();
            var mijnZwemmers = await _unitOfWork.Gebruikers.GetMijnGroepsledenAsync(trainerId);

            // Selecteert de zwemmers die nog niet in mijn groep zitten
            var beschikbareZwemmers = alleZwemmers.Where(z =>
                !mijnZwemmers.Any(m => m.Id == z.Id));

            GroepslidListViewModel vm = new()
            {
                MijnZwemmers = mijnZwemmers.Adapt<IEnumerable<GroepslidViewModel>>(),
                BeschikbareZwemmers = beschikbareZwemmers.Adapt<IEnumerable<GroepslidViewModel>>()
            };

            return View(vm);
        }

        public async Task<IActionResult> Details(string id)
        {
            CustomUser? groepslid = await _unitOfWork.Gebruikers.GetGroepslidByIdAsync(id);

            if (groepslid == null)
            {
                return NotFound();
            }

            GroepslidDetailsViewModel vm = groepslid.Adapt<GroepslidDetailsViewModel>();

            string? trainerId = _userManager.GetUserId(User);
            DateOnly vandaag = DateOnly.FromDateTime(DateTime.Today);

            //controleren of de zwemmer in de groep van de ingelogde trainer zit

            vm.ZitInMijnGroep = groepslid.TrainersAlsZwemmer.Any(t =>
            t.TrainerId == trainerId &&
            t.DatumVanaf <= vandaag &&
            (t.DatumTot == null || t.DatumTot > vandaag));

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Toevoegen(string id)
        {
            string? trainerId = _userManager.GetUserId(User);

            if (trainerId == null)
            {
                return Challenge();
            }

            CustomUser? groepslid = await _unitOfWork.Gebruikers.GetGroepslidByIdAsync(id);

            if (groepslid == null)
            {
                return NotFound();
            }

            DateOnly vandaag = DateOnly.FromDateTime(DateTime.Today);

            bool zitInGroep = groepslid.TrainersAlsZwemmer.Any(t =>
                t.TrainerId == trainerId && 
                t.DatumVanaf <= vandaag &&
                (t.DatumTot == null || t.DatumTot > vandaag));

            if (zitInGroep)
            {
                return RedirectToAction(nameof(Details), new { id });
            }

            TrainerGroep trainerGroep = new()
            {
                TrainerId = trainerId,
                ZwemmerId = id,
                DatumVanaf = vandaag,
                DatumTot = null

            };

            await _unitOfWork.TrainerGroepen.AddAsync(trainerGroep);

            try
            {
                await _unitOfWork.SaveChangesAsync();
                TempData["Success"] = "Groepslid succesvol toegevoegd.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Het is niet mogelijk om het groepslid toe te voegen.";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> Verwijderen(string id)
        {
            string? trainerId = _userManager.GetUserId(User);

            if (trainerId == null)
            {
                return Challenge();
            }

            CustomUser? groepslid = await _unitOfWork.Gebruikers.GetGroepslidByIdAsync(id);

            if (groepslid == null)
            {
                return NotFound();
            }

            DateOnly vandaag = DateOnly.FromDateTime(DateTime.Today);

            bool zitInGroep = groepslid.TrainersAlsZwemmer.Any(t =>
                t.TrainerId == trainerId &&
                t.DatumVanaf <= vandaag &&
                (t.DatumTot == null || t.DatumTot > vandaag));

            if (!zitInGroep)
            {
                return Forbid();
            }

            GroepslidDetailsViewModel vm = groepslid.Adapt<GroepslidDetailsViewModel>();

            return View("Delete", vm);
        }

        [HttpPost]
        [ActionName("Verwijderen")]
        public async Task<IActionResult> VerwijderenBevestigd(string id)
        {
            string? trainerId = _userManager.GetUserId(User);

            if (trainerId == null)
            {
                return Challenge();
            }

            CustomUser? groepslid = await _unitOfWork.Gebruikers.GetGroepslidByIdAsync(id);

            if (groepslid == null)
            {
                return NotFound();
            }

            DateOnly vandaag = DateOnly.FromDateTime(DateTime.Today);

            TrainerGroep? trainerGroep = groepslid.TrainersAlsZwemmer.FirstOrDefault(t =>
                t.TrainerId == trainerId &&
                t.DatumVanaf <= vandaag &&
                (t.DatumTot == null || t.DatumTot > vandaag));

            if (trainerGroep == null)
            {
                return RedirectToAction(nameof(Details), new { id });
            }

            TrainerGroep? koppeling = await _unitOfWork.TrainerGroepen.GetByIdAsync(trainerGroep.Id);

            if (koppeling == null)
            {
                return NotFound();
            }

            koppeling.DatumTot = vandaag;

            try
            {
                await _unitOfWork.SaveChangesAsync();
                TempData["Success"] = "Groepslid succesvol verwijderd.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Het is niet mogelijk om het groepslid te verwijderen.";
            }

            return RedirectToAction(nameof(Details), new { id });

        }


        [HttpGet]
        public async Task<IActionResult> InactiefZetten(string id)
        {
            string? trainerId = _userManager.GetUserId(User);

            if (trainerId == null)
            {
                return Challenge();
            }

            CustomUser? groepslid = await _unitOfWork.Gebruikers.GetGroepslidByIdAsync(id);

            if (groepslid == null)
            {
                return NotFound();
            }
            if (!groepslid.IsActief)
            {
                TempData["Error"] = "Deze zwemmer is al inactief.";
                return RedirectToAction(nameof(Details), new { id });
            }

            DateOnly vandaag = DateOnly.FromDateTime(DateTime.Today);

            bool zitInGroep = groepslid.TrainersAlsZwemmer.Any(t =>
                t.TrainerId == trainerId &&
                t.DatumVanaf <= vandaag &&
                (t.DatumTot == null || t.DatumTot > vandaag));

            if (!zitInGroep)
            {
                return Forbid();
            }

            GroepslidDetailsViewModel vm = groepslid.Adapt<GroepslidDetailsViewModel>();

            return View(vm);
        }

        [HttpPost]
        [ActionName("InactiefZetten")]
        public async Task<IActionResult> InactiefZettenBevestigd(string id)
        {
            string? trainerId = _userManager.GetUserId(User);

            if (trainerId == null)
            {
                return Challenge();
            }

            CustomUser? groepslid = await _unitOfWork.Gebruikers.GetGroepslidByIdAsync(id);

            if (groepslid == null)
            {
                return NotFound();
            }

            if (!groepslid.IsActief)
            {
                TempData["Error"] = "Deze zwemmer is al inactief.";
                return RedirectToAction(nameof(Details), new { id });
            }

            DateOnly vandaag = DateOnly.FromDateTime(DateTime.Today);

            // Controleren of de zwemmer bij de ingelogde trainer hoort
            bool zitInGroep = groepslid.TrainersAlsZwemmer.Any(t =>
                t.TrainerId == trainerId &&
                t.DatumVanaf <= vandaag &&
                (t.DatumTot == null || t.DatumTot > vandaag));

            if (!zitInGroep)
            {
                return Forbid();
            }

            CustomUser? zwemmer = await _unitOfWork.Gebruikers.GetByIdAsync(id);

            if (zwemmer == null)
            {
                return NotFound();
            }

            zwemmer.IsActief = false;

            try
            {
                await _unitOfWork.SaveChangesAsync();
                TempData["Success"] = "Groepslid succesvol inactief gezet.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Het is niet mogelijk om het groepslid inactief te zetten.";
            }

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Zwemclub.ViewModels.WedstrijdReeksen;

namespace Zwemclub.Controllers
{
    [Authorize(Roles = "Voorzitter")]
    public class WedstrijdReeksenController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public WedstrijdReeksenController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IActionResult> Index(WedstrijdReeksListViewModel vm)
        {
            IEnumerable<WedstrijdReeks> wedstrijdreeksen;

            if (vm.WedstrijdId.HasValue)
            {
                wedstrijdreeksen = await _unitOfWork.WedstrijdReeksen.GetWedstrijdReeksenByWedstrijdIdAsync(vm.WedstrijdId.Value);
            }
            else
            {
                wedstrijdreeksen = await _unitOfWork.WedstrijdReeksen.GetWedstrijdReeksenMetRelatiesAsync();
            }

            IEnumerable<Wedstrijd> wedstrijden = await _unitOfWork.Wedstrijden.GetAllAsync();

            vm.WedstrijdReeksen = wedstrijdreeksen.Adapt<IEnumerable<WedstrijdReeksViewModel>>();

            vm.Wedstrijden = new SelectList(wedstrijden.Where(w => !w.IsVerwijderd), "Id", "Naam");

            return View(vm);


        }

        [HttpGet]
        public async Task<IActionResult> Create(int wedstrijdId)
        {
            Wedstrijd wedstrijd = await _unitOfWork.Wedstrijden.GetByIdAsync(wedstrijdId);

            if (wedstrijd == null || wedstrijd.IsVerwijderd)
            {
                return NotFound();
            }

            WedstrijdReeksCreateViewModel vm = new WedstrijdReeksCreateViewModel();

            vm.WedstrijdId = wedstrijdId;

            await VulKeuzeLijstenAsync(vm);

            return View(vm);
        }

        private async Task VulKeuzeLijstenAsync(WedstrijdReeksCreateViewModel vm)
        {
            Wedstrijd wedstrijd = await _unitOfWork.Wedstrijden.GetByIdAsync(vm.WedstrijdId);
            vm.WedstrijdNaam = wedstrijd?.Naam ?? string.Empty;

            IEnumerable<ReeksType> reeksTypes = await _unitOfWork.ReeksTypes.GetAllAsync();

            vm.ReeksTypes = new SelectList(reeksTypes.Where(r => !r.IsVerwijderd), "Id", "Naam");

            IEnumerable<Geslacht> geslachten = await _unitOfWork.Geslachten.GetAllAsync();

            vm.Geslachten = new SelectList(geslachten.Where(g => !g.IsVerwijderd), "Id", "Naam");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WedstrijdReeksCreateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                await VulKeuzeLijstenAsync(vm);
                return View(vm);
            }

            Wedstrijd wedstrijd = await _unitOfWork.Wedstrijden.GetByIdAsync(vm.WedstrijdId);

            if (wedstrijd == null || wedstrijd.IsVerwijderd)
            {
                return NotFound();
            }

            ReeksType reeksType = await _unitOfWork.ReeksTypes.GetByIdAsync(vm.ReeksTypeId.Value);
            Geslacht geslacht = await _unitOfWork.Geslachten.GetByIdAsync(vm.GeslachtId.Value);

            if (reeksType == null || reeksType.IsVerwijderd || geslacht == null || geslacht.IsVerwijderd)
            {
                ModelState.AddModelError("", "Het geselecteerde reekstype of geslacht is ongeldig.");

                await VulKeuzeLijstenAsync(vm);
                return View(vm);
            }

            WedstrijdReeks wedstrijdReeks = vm.Adapt<WedstrijdReeks>();

            await _unitOfWork.WedstrijdReeksen.AddAsync(wedstrijdReeks);

            try
            {
                await _unitOfWork.SaveChangesAsync();
                TempData["Success"] = "Wedstrijdreeks succesvol toegevoegd.";
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Er is een fout opgetreden bij het opslaan.");

                await VulKeuzeLijstenAsync(vm);
                return View(vm);
            }

            return RedirectToAction("Index", new { wedstrijdId = vm.WedstrijdId });
        }
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            WedstrijdReeks wedstrijdReeks = await _unitOfWork.WedstrijdReeksen.GetByIdAsync(id);

            if (wedstrijdReeks == null || wedstrijdReeks.IsVerwijderd)
            {
                return NotFound();
            }

            WedstrijdReeksUpdateViewModel vm = wedstrijdReeks.Adapt<WedstrijdReeksUpdateViewModel>();

            await VulKeuzeLijstenAsync(vm);

            return View(vm);
        }
        private async Task VulKeuzeLijstenAsync(WedstrijdReeksUpdateViewModel vm)
        {
            Wedstrijd wedstrijd = await _unitOfWork.Wedstrijden.GetByIdAsync(vm.WedstrijdId);
            vm.WedstrijdNaam = wedstrijd?.Naam ?? string.Empty;

            WedstrijdReeks? wedstrijdReeks = await _unitOfWork.WedstrijdReeksen.GetWedstrijdReeksMetRelatiesAsync(vm.Id);

            vm.HeeftActieveInschrijvingen = wedstrijdReeks?.Inschrijvingen
                .Any(x => !x.IsVerwijderd && x.DatumAnnulatie == null) ?? false;

            IEnumerable<ReeksType> reeksTypes = await _unitOfWork.ReeksTypes.GetAllAsync();

            vm.ReeksTypes = new SelectList(reeksTypes.Where(r => !r.IsVerwijderd), "Id", "Naam");

            IEnumerable<Geslacht> geslachten = await _unitOfWork.Geslachten.GetAllAsync();

            vm.Geslachten = new SelectList(geslachten.Where(g => !g.IsVerwijderd), "Id", "Naam");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, WedstrijdReeksUpdateViewModel vm)
        {
            WedstrijdReeks? bestaandeWedstrijdReeks = await _unitOfWork.WedstrijdReeksen.GetWedstrijdReeksMetRelatiesAsync(id);

            if(bestaandeWedstrijdReeks == null || bestaandeWedstrijdReeks.IsVerwijderd)
            {
                return NotFound();
            }

            vm.WedstrijdId = bestaandeWedstrijdReeks.WedstrijdId;

            if (id != vm.Id)
            {
                ModelState.AddModelError("", "De wedstrijdreeksId's komen niet overeen.");
                await VulKeuzeLijstenAsync(vm);
                return View(vm);
            }
            

            if (!ModelState.IsValid)
            {
                await VulKeuzeLijstenAsync(vm);
                return View(vm);
            }

            int aantalInschrijvingen = bestaandeWedstrijdReeks.Inschrijvingen.Count(x => !x.IsVerwijderd && x.DatumAnnulatie == null);

            if (vm.MaxAantalInschrijvingen < aantalInschrijvingen)
            {
                ModelState.AddModelError("MaxAantalInschrijvingen", $"Het maximale aantal inschrijvingen mag niet lager zijn dan {aantalInschrijvingen}.");

                await VulKeuzeLijstenAsync(vm);
                return View(vm);
            }

            if (aantalInschrijvingen > 0 &&
            (vm.ReeksTypeId != bestaandeWedstrijdReeks.ReeksTypeId || vm.GeslachtId != bestaandeWedstrijdReeks.GeslachtId))
            {
                ModelState.AddModelError("", "Het reekstype en geslacht kunnen niet gewijzigd worden zolang er actieve inschrijvingen zijn.");

                await VulKeuzeLijstenAsync(vm);
                return View(vm);
            }

            ReeksType reeksType = await _unitOfWork.ReeksTypes.GetByIdAsync(vm.ReeksTypeId.Value);
            Geslacht geslacht = await _unitOfWork.Geslachten.GetByIdAsync(vm.GeslachtId.Value);

            if (reeksType == null || reeksType.IsVerwijderd || geslacht == null || geslacht.IsVerwijderd)
            {
                ModelState.AddModelError("", "Het geselecteerde reekstype of geslacht is ongeldig.");

                await VulKeuzeLijstenAsync(vm);
                return View(vm);
            }

            vm.Adapt(bestaandeWedstrijdReeks);

            try
            {
                await _unitOfWork.SaveChangesAsync();

                TempData["Success"] = "Wedstrijdreeks succesvol aangepast.";
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Er is een fout opgetreden bij het opslaan.");
                await VulKeuzeLijstenAsync(vm);
                return View(vm);
            }
            return RedirectToAction("Index", new { wedstrijdId = vm.WedstrijdId });
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            WedstrijdReeks? wedstrijdReeks = await _unitOfWork.WedstrijdReeksen.GetWedstrijdReeksMetRelatiesAsync(id);

            if (wedstrijdReeks == null)
            {
                return NotFound();
            }
            return View(wedstrijdReeks.Adapt<WedstrijdReeksDeleteViewModel>());
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            WedstrijdReeks? wedstrijdReeks = await _unitOfWork.WedstrijdReeksen.GetWedstrijdReeksMetRelatiesAsync(id);

            if (wedstrijdReeks == null)
            {
                return NotFound();
            }

            if (wedstrijdReeks.Inschrijvingen.Any(x => !x.IsVerwijderd && x.DatumAnnulatie == null))
            {
                TempData["Error"] = "Deze wedstrijdreeks kan niet verwijderd worden omdat er nog actieve inschrijvingen zijn.";

                return RedirectToAction("Index", new { wedstrijdId = wedstrijdReeks.WedstrijdId });
            }

            wedstrijdReeks.IsVerwijderd = true;

            try

            {
                await _unitOfWork.SaveChangesAsync();

                TempData["Success"] = "Wedstrijdreeks succesvol verwijderd.";
            }

            catch (DbUpdateException)
            {
                TempData["Error"] = "Er is een databasefout opgetreden bij het verwijderen.";
            }

            return RedirectToAction("Index", new { wedstrijdId = wedstrijdReeks.WedstrijdId });
        }
    }
}

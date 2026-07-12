using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Scientific.Entities.LuanNTK.Models;
using Scientific.WebAppMVC.LuanNTK.Authorization;
using Scientific.WebAppMVC.LuanNTK.Helpers;
using Scientific.WebAppMVC.LuanNTK.Hubs;
using Scientific.WebAppMVC.LuanNTK.ViewModels;

namespace Scientific.WebAppMVC.Controllers
{
    [Authorize(Policy = AppPolicies.DataManager)]
    public class TrendRecordsLuanNTKController : Controller
    {
        private const int DefaultPageSize = 10;

        private readonly ScientificJournalTrendDBContext _context;
        private readonly IHubContext<TrendHub> _hubContext;

        public TrendRecordsLuanNTKController(ScientificJournalTrendDBContext context, IHubContext<TrendHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        // GET: TrendRecords
        // 3 điều kiện search: keywordId, topicId, year + pagination (page, pageSize)
        [HttpGet]
        public async Task<IActionResult> Index(int? keywordId, int? topicId, int? year, int page = 1, int pageSize = DefaultPageSize)
        {
            var query = _context.TrendRecords
                .AsNoTracking()
                .Include(x => x.Keyword)
                .Include(x => x.Topic)
                .AsQueryable();

            if (keywordId.HasValue)
            {
                query = query.Where(x => x.KeywordId == keywordId.Value);
            }

            if (topicId.HasValue)
            {
                query = query.Where(x => x.TopicId == topicId.Value);
            }

            if (year.HasValue)
            {
                query = query.Where(x => x.RecordYear == year.Value);
            }

            query = query
                .OrderByDescending(x => x.RecordYear)
                .ThenByDescending(x => x.RecordMonth)
                .ThenByDescending(x => x.TrendId);

            var paged = await PaginatedList<TrendRecordLuanNtk>.CreateAsync(query, page, pageSize);

            ViewBag.KeywordId = new SelectList(await _context.KeywordsLuanNtks.AsNoTracking().OrderBy(x => x.KeywordName).ToListAsync(), "KeywordIdLuanNtk", "KeywordName", keywordId);
            ViewBag.TopicId = new SelectList(await _context.TopicsLuanNtks.AsNoTracking().OrderBy(x => x.TopicName).ToListAsync(), "TopicIdLuanNtk", "TopicName", topicId);
            ViewBag.Year = year;
            ViewBag.PageSize = paged.PageSize;

            return View(paged);
        }

        // GET: TrendRecords/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var record = await _context.TrendRecords
                .AsNoTracking()
                .Include(x => x.Keyword)
                .Include(x => x.Topic)
                .FirstOrDefaultAsync(x => x.TrendId == id);

            return record == null ? NotFound() : View(record);
        }

        // GET: TrendRecords/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new TrendRecordFormViewModel
            {
                RecordYear = DateTime.Now.Year
            };
            await PopulateOptionsAsync(model);
            return View(model);
        }

        // POST: TrendRecords/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TrendRecordFormViewModel model)
        {
            if (model.KeywordId.HasValue && !await _context.KeywordsLuanNtks.AnyAsync(x => x.KeywordIdLuanNtk == model.KeywordId.Value))
            {
                ModelState.AddModelError(nameof(model.KeywordId), "Selected keyword does not exist.");
            }

            if (model.TopicId.HasValue && !await _context.TopicsLuanNtks.AnyAsync(x => x.TopicIdLuanNtk == model.TopicId.Value))
            {
                ModelState.AddModelError(nameof(model.TopicId), "Selected topic does not exist.");
            }

            if (!ModelState.IsValid)
            {
                await PopulateOptionsAsync(model);
                return View(model);
            }

            var record = new TrendRecordLuanNtk
            {
                KeywordId = model.KeywordId,
                TopicId = model.TopicId,
                RecordYear = model.RecordYear,
                RecordMonth = model.RecordMonth,
                PaperCount = model.PaperCount,
                CitationCount = model.CitationCount,
                GrowthRate = model.GrowthRate,
                TrendScore = model.TrendScore,
                CreatedAt = DateTime.Now
            };

            _context.TrendRecords.Add(record);
            await _context.SaveChangesAsync();

            await NotifyClientsAsync("created", record.TrendId);

            TempData["SuccessMessage"] = "Trend record created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: TrendRecords/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var record = await _context.TrendRecords.AsNoTracking().FirstOrDefaultAsync(x => x.TrendId == id);
            if (record == null) return NotFound();

            var model = new TrendRecordFormViewModel
            {
                TrendId = record.TrendId,
                KeywordId = record.KeywordId,
                TopicId = record.TopicId,
                RecordYear = record.RecordYear,
                RecordMonth = record.RecordMonth,
                PaperCount = record.PaperCount,
                CitationCount = record.CitationCount,
                GrowthRate = record.GrowthRate,
                TrendScore = record.TrendScore
            };

            await PopulateOptionsAsync(model);
            return View(model);
        }

        // POST: TrendRecords/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TrendRecordFormViewModel model)
        {
            if (id != model.TrendId) return BadRequest();

            if (model.KeywordId.HasValue && !await _context.KeywordsLuanNtks.AnyAsync(x => x.KeywordIdLuanNtk == model.KeywordId.Value))
            {
                ModelState.AddModelError(nameof(model.KeywordId), "Selected keyword does not exist.");
            }

            if (model.TopicId.HasValue && !await _context.TopicsLuanNtks.AnyAsync(x => x.TopicIdLuanNtk == model.TopicId.Value))
            {
                ModelState.AddModelError(nameof(model.TopicId), "Selected topic does not exist.");
            }

            if (!ModelState.IsValid)
            {
                await PopulateOptionsAsync(model);
                return View(model);
            }

            var record = await _context.TrendRecords.FirstOrDefaultAsync(x => x.TrendId == id);
            if (record == null) return NotFound();

            record.KeywordId = model.KeywordId;
            record.TopicId = model.TopicId;
            record.RecordYear = model.RecordYear;
            record.RecordMonth = model.RecordMonth;
            record.PaperCount = model.PaperCount;
            record.CitationCount = model.CitationCount;
            record.GrowthRate = model.GrowthRate;
            record.TrendScore = model.TrendScore;

            await _context.SaveChangesAsync();

            await NotifyClientsAsync("updated", record.TrendId);

            TempData["SuccessMessage"] = "Trend record updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: TrendRecords/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var record = await _context.TrendRecords
                .AsNoTracking()
                .Include(x => x.Keyword)
                .Include(x => x.Topic)
                .FirstOrDefaultAsync(x => x.TrendId == id);

            return record == null ? NotFound() : View(record);
        }

        // POST: TrendRecords/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var record = await _context.TrendRecords.FindAsync(id);
            if (record == null) return NotFound();

            try
            {
                _context.TrendRecords.Remove(record);
                await _context.SaveChangesAsync();
                await NotifyClientsAsync("deleted", id);
                TempData["SuccessMessage"] = "Trend record deleted successfully.";
            }
            catch (DbUpdateException)
            {
                TempData["ErrorMessage"] = "Cannot delete this trend record because related records exist.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateOptionsAsync(TrendRecordFormViewModel model)
        {
            model.KeywordOptions = await _context.KeywordsLuanNtks
                .AsNoTracking()
                .OrderBy(x => x.KeywordName)
                .Select(x => new SelectListItem { Value = x.KeywordIdLuanNtk.ToString(), Text = x.KeywordName })
                .ToListAsync();

            model.TopicOptions = await _context.TopicsLuanNtks
                .AsNoTracking()
                .OrderBy(x => x.TopicName)
                .Select(x => new SelectListItem { Value = x.TopicIdLuanNtk.ToString(), Text = x.TopicName })
                .ToListAsync();
        }

        /// <summary>
        /// Bắn realtime cho toàn bộ client đang mở trang TrendRecords/Index để họ tự refresh danh sách.
        /// </summary>
        private async Task NotifyClientsAsync(string action, int trendId)
        {
            await _hubContext.Clients.All.SendAsync("TrendRecordChanged", new { action, trendId });
        }
    }
}

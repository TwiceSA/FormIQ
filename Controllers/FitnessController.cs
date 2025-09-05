using Microsoft.AspNetCore.Mvc;
using FormIQ.Models;
using System.Security.Cryptography;
using System.Text;

namespace FormIQ.Controllers
{
    public class FitnessController : Controller
    {
        // Simple in-memory storage for MVP (replace with proper DB later)
        private static List<ExerciseEntry> _exerciseData = new List<ExerciseEntry>();

        public IActionResult Index()
        {
            // Dashboard showing recent entries and basic stats
            var recentEntries = _exerciseData.OrderByDescending(x => x.CreatedAt).Take(10).ToList();
            var totalEntries = _exerciseData.Count;
            var uniqueUsers = _exerciseData.Select(x => x.UserId).Distinct().Count();
            var uniqueExercises = _exerciseData.Select(x => x.ExerciseName).Distinct().Count();

            ViewBag.TotalEntries = totalEntries;
            ViewBag.UniqueUsers = uniqueUsers;
            ViewBag.UniqueExercises = uniqueExercises;
            ViewBag.RecentEntries = recentEntries;

            return View();
        }

        [HttpGet]
        public IActionResult Submit()
        {
            return View(new ExerciseEntryViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Submit(ExerciseEntryViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Generate anonymous user ID from IP + User Agent (simple approach)
                var userId = GenerateAnonymousUserId(Request);

                var entry = new ExerciseEntry
                {
                    Id = _exerciseData.Count + 1,
                    UserId = userId,
                    WorkoutDate = DateTime.Today,
                    ExerciseName = model.ExerciseName,
                    ExerciseCategory = model.ExerciseCategory,
                    ExerciseType = model.ExerciseType,
                    Sets = model.Sets,
                    RepsPerSet = model.RepsPerSet,
                    WeightPerSet = model.WeightPerSet,
                    RestTimeBetweenSets = model.RestTimeBetweenSets,
                    PerceivedExertion = model.PerceivedExertion,
                    FormRating = model.FormRating,
                    Equipment = model.Equipment,
                    Notes = model.Notes,
                    EnergyLevelPreWorkout = model.EnergyLevelPreWorkout,
                    SleepHoursPreviousNight = model.SleepHoursPreviousNight,
                    StressLevel = model.StressLevel,
                    AgeRange = model.AgeRange,
                    Gender = model.Gender,
                    ExperienceLevel = model.ExperienceLevel,
                    PrimaryGoals = model.PrimaryGoals,
                    CreatedAt = DateTime.UtcNow
                };

                _exerciseData.Add(entry);

                TempData["SuccessMessage"] = "Exercise data submitted successfully! Thank you for contributing to the fitness research community.";
                return RedirectToAction("Submit");
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Data()
        {
            // Simple data browser for researchers
            var data = _exerciseData.OrderByDescending(x => x.CreatedAt).ToList();
            return View(data);
        }

        [HttpGet]
        public IActionResult Export()
        {
            // Export data as CSV for researchers
            var csv = new StringBuilder();
            csv.AppendLine("UserId,WorkoutDate,ExerciseName,ExerciseCategory,Sets,RepsPerSet,WeightPerSet,PerceivedExertion,FormRating,Equipment,EnergyLevel,SleepHours,StressLevel,AgeRange,Gender,ExperienceLevel,PrimaryGoals,CreatedAt");

            foreach (var entry in _exerciseData)
            {
                csv.AppendLine($"{entry.UserId},{entry.WorkoutDate:yyyy-MM-dd},{entry.ExerciseName},{entry.ExerciseCategory},{entry.Sets},\"{entry.RepsPerSet}\",\"{entry.WeightPerSet}\",{entry.PerceivedExertion},{entry.FormRating},\"{entry.Equipment}\",{entry.EnergyLevelPreWorkout},{entry.SleepHoursPreviousNight},{entry.StressLevel},{entry.AgeRange},{entry.Gender},{entry.ExperienceLevel},\"{entry.PrimaryGoals}\",{entry.CreatedAt:yyyy-MM-dd HH:mm:ss}");
            }

            var bytes = Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes, "text/csv", $"fitness-dataset-{DateTime.Now:yyyyMMdd}.csv");
        }

        [HttpGet]
        public IActionResult About()
        {
            return View();
        }

        private string GenerateAnonymousUserId(HttpRequest request)
        {
            // Create anonymous but consistent ID from IP + User Agent
            var identifier = $"{request.HttpContext.Connection.RemoteIpAddress}{request.Headers["User-Agent"]}";

            using (var sha256 = SHA256.Create())
            {
                var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(identifier));
                return Convert.ToBase64String(hash)[..12]; // First 12 chars for brevity
            }
        }
    }
}
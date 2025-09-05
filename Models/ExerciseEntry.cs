using System.ComponentModel.DataAnnotations;

namespace FormIQ.Models
{
    public class ExerciseEntry
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } // Anonymous hash

        [Required]
        public DateTime WorkoutDate { get; set; }

        [Required]
        [StringLength(100)]
        public string ExerciseName { get; set; }

        [Required]
        public string ExerciseCategory { get; set; } // Chest, Back, Legs, etc.

        public string ExerciseType { get; set; } // Compound, Isolation, Cardio

        [Required]
        [Range(1, 20)]
        public int Sets { get; set; }

        public string RepsPerSet { get; set; } // "10,8,6,5" comma-separated

        public string WeightPerSet { get; set; } // "135,145,155,165" comma-separated

        [Range(0, 600)] // 0-10 minutes between sets
        public int? RestTimeBetweenSets { get; set; } // seconds

        [Range(1, 10)]
        public int? PerceivedExertion { get; set; } // RPE 1-10

        [Range(1, 5)]
        public int? FormRating { get; set; } // 1-5 scale

        public string Equipment { get; set; }

        public string Notes { get; set; }

        // User context
        [Range(1, 10)]
        public int? EnergyLevelPreWorkout { get; set; }

        [Range(0, 12)]
        public int? SleepHoursPreviousNight { get; set; }

        [Range(1, 10)]
        public int? StressLevel { get; set; }

        // Demographics (optional)
        public string AgeRange { get; set; } // "18-25", "26-35", etc.
        public string Gender { get; set; }
        public string ExperienceLevel { get; set; } // Beginner, Intermediate, Advanced
        public string PrimaryGoals { get; set; } // Weight Loss, Muscle Gain, etc.

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string DataSource { get; set; } = "Manual Entry";
    }

    // ViewModels/ExerciseEntryViewModel.cs
    public class ExerciseEntryViewModel
    {
        [Required]
        [Display(Name = "Exercise Name")]
        public string ExerciseName { get; set; }

        [Required]
        [Display(Name = "Category")]
        public string ExerciseCategory { get; set; }

        [Display(Name = "Type")]
        public string ExerciseType { get; set; }

        [Required]
        [Range(1, 20, ErrorMessage = "Sets must be between 1 and 20")]
        [Display(Name = "Number of Sets")]
        public int Sets { get; set; }

        [Display(Name = "Reps per Set (comma-separated)")]
        [RegularExpression(@"^[\d,\s]+$", ErrorMessage = "Enter reps like: 10,8,6")]
        public string RepsPerSet { get; set; }

        [Display(Name = "Weight per Set (comma-separated)")]
        [RegularExpression(@"^[\d.,\s]+$", ErrorMessage = "Enter weights like: 135,145,155")]
        public string WeightPerSet { get; set; }

        [Display(Name = "Rest Time Between Sets (seconds)")]
        [Range(0, 600)]
        public int? RestTimeBetweenSets { get; set; }

        [Display(Name = "Perceived Exertion (1-10)")]
        [Range(1, 10)]
        public int? PerceivedExertion { get; set; }

        [Display(Name = "Form Rating (1-5)")]
        [Range(1, 5)]
        public int? FormRating { get; set; }

        [Display(Name = "Equipment Used")]
        public string Equipment { get; set; }

        [Display(Name = "Notes")]
        public string Notes { get; set; }

        // Context fields
        [Display(Name = "Energy Level Pre-Workout (1-10)")]
        [Range(1, 10)]
        public int? EnergyLevelPreWorkout { get; set; }

        [Display(Name = "Hours of Sleep Last Night")]
        [Range(0, 12)]
        public int? SleepHoursPreviousNight { get; set; }

        [Display(Name = "Stress Level (1-10)")]
        [Range(1, 10)]
        public int? StressLevel { get; set; }

        // Demographics (collected once per user)
        [Display(Name = "Age Range")]
        public string AgeRange { get; set; }

        [Display(Name = "Gender")]
        public string Gender { get; set; }

        [Display(Name = "Experience Level")]
        public string ExperienceLevel { get; set; }

        [Display(Name = "Primary Goals")]
        public string PrimaryGoals { get; set; }

        // Dropdown options
        public static List<string> ExerciseCategories = new List<string>
        {
            "Chest", "Back", "Shoulders", "Arms", "Legs", "Core", "Cardio", "Full Body"
        };

        public static List<string> ExerciseTypes = new List<string>
        {
            "Compound", "Isolation", "Cardio", "Plyometric", "Isometric"
        };

        public static List<string> AgeRanges = new List<string>
        {
            "18-25", "26-35", "36-45", "46-55", "56-65", "65+"
        };

        public static List<string> ExperienceLevels = new List<string>
        {
            "Beginner (0-1 years)", "Intermediate (1-3 years)",
            "Advanced (3-5 years)", "Expert (5+ years)"
        };

        public static List<string> PrimaryGoalsList = new List<string>
        {
            "Weight Loss", "Muscle Gain", "Strength", "Endurance",
            "General Health", "Sport Performance", "Rehabilitation"
        };
    }
}
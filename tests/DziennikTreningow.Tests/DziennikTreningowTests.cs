using DziennikTreningow.Core.Models;
using DziennikTreningow.Core.Services;
using DziennikTreningow.Core.ViewModels;
using Xunit;

namespace DziennikTreningow.Tests;

public class WorkoutViewModelsTests
{
    private sealed class FakeStorage : IWorkoutStorageService
    {
        public List<WorkoutEntry> Items { get; set; } = [];
        public Task<List<WorkoutEntry>> GetAllAsync() => Task.FromResult(Items.ToList());
        public Task SaveWorkoutAsync(WorkoutEntry entry)
        {
            var idx = Items.FindIndex(x => x.Id == entry.Id);
            if (idx >= 0) Items[idx] = entry;
            else Items.Add(entry);
            return Task.CompletedTask;
        }
        public Task DeleteWorkoutAsync(Guid id)
        {
            Items.RemoveAll(x => x.Id == id);
            return Task.CompletedTask;
        }
    }

    private sealed class FakePreferences : IPreferencesService
    {
        public bool IsDarkMode { get; set; }
        public string DefaultCategory { get; set; } = "Siłowy";
    }

    [Fact]
    public async Task SaveCommand_ShouldAddWorkoutWithFutureDateAndMultipleExercises_WhenValid()
    {
        var storage = new FakeStorage();
        var vm = new WorkoutFormViewModel(storage)
        {
            WorkoutName = "Trening Push",
            SelectedCategory = "Siłowy",
            Date = DateTime.Today.AddDays(5)
        };
        vm.Exercises[0].Name = "Wyciskanie sztangi";
        vm.Exercises[0].Sets = 4;
        vm.Exercises[0].Reps = 8;
        vm.Exercises[0].WeightKg = 80;

        vm.AddExerciseCommand.Execute(null);
        vm.Exercises[1].Name = "Wznosy bokiem";
        vm.Exercises[1].Sets = 3;
        vm.Exercises[1].Reps = 12;
        vm.Exercises[1].WeightKg = 10;

        await vm.SaveCommand.ExecuteAsync(null);

        Assert.Null(vm.ValidationMessage);
        Assert.Single(storage.Items);
        Assert.Equal("Trening Push", storage.Items[0].WorkoutName);
        Assert.Equal(2, storage.Items[0].Exercises.Count);
        Assert.Equal(DateTime.Today.AddDays(5), storage.Items[0].Date);
    }

    [Fact]
    public async Task SaveCommand_ShouldSetValidationError_WhenWorkoutNameIsEmpty()
    {
        var storage = new FakeStorage();
        var vm = new WorkoutFormViewModel(storage) { WorkoutName = "   " };

        await vm.SaveCommand.ExecuteAsync(null);

        Assert.NotNull(vm.ValidationMessage);
        Assert.Empty(storage.Items);
    }

    [Fact]
    public async Task FilterByCategory_ShouldReturnOnlyMatchingEntries()
    {
        var storage = new FakeStorage
        {
            Items =
            [
                new WorkoutEntry { WorkoutName = "Bieg", Category = "Cardio" },
                new WorkoutEntry { WorkoutName = "FBW", Category = "Siłowy" }
            ]
        };
        var vm = new WorkoutsViewModel(storage);
        await vm.LoadWorkoutsAsync();

        vm.SelectedFilter = "Cardio";

        Assert.Single(vm.Workouts);
        Assert.Equal("Bieg", vm.Workouts[0].WorkoutName);
    }

    [Fact]
    public async Task RefreshStats_ShouldComputeTotalsAndBestExercise()
    {
        var storage = new FakeStorage
        {
            Items =
            [
                new WorkoutEntry
                {
                    WorkoutName = "Trening A",
                    Category = "Siłowy",
                    Exercises =
                    [
                        new ExerciseItem { Name = "Przysiad", Sets = 4, Reps = 5, WeightKg = 100 },
                        new ExerciseItem { Name = "Wykroki", Sets = 3, Reps = 10, WeightKg = 20 }
                    ]
                },
                new WorkoutEntry
                {
                    WorkoutName = "Trening B",
                    Category = "Siłowy",
                    Exercises =
                    [
                        new ExerciseItem { Name = "Przysiad", Sets = 3, Reps = 5, WeightKg = 105 }
                    ]
                }
            ]
        };
        var vm = new StatsViewModel(storage, new FakePreferences());

        await vm.RefreshStatsAsync();

        Assert.Equal(2, vm.TotalWorkouts);
        Assert.Equal(3, vm.TotalExercises);
        Assert.Equal(10, vm.TotalSets);
        Assert.Equal("Przysiad (105 kg)", vm.TopExercise);
        Assert.Equal("Siłowy", vm.FavoriteCategory);
    }
}
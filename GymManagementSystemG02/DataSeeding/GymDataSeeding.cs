using System.Text.Json;
using System.Text.Json.Serialization;
using GymManagementSystemG02.Contexts;
using GymManagementSystemG02.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemG02.DataSeeding
{
    /// <summary>
    /// Session 06 - Plan Seeding.
    /// The database starts empty, so on the first run the app fills the Plans, Trainers and
    /// Members tables from the JSON files in wwwroot/Files. Each table is seeded only while it
    /// is still empty, so restarting the app never duplicates a row.
    /// </summary>
    public static class GymDataSeeding
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public static async Task SeedAsync(GymDbContext dbContext, string seedFilePath, ILogger logger, CancellationToken ct = default)
        {
            // Plans: the seed data the session ships (plans.json)
            if (!await dbContext.Plans.AnyAsync(ct))
            {
                var plans = LoadDataFromJsonFile<Plan>(seedFilePath, "plans.json");
                if (plans.Count > 0)
                {
                    dbContext.Plans.AddRange(plans);
                    await dbContext.SaveChangesAsync(ct);
                    logger.LogInformation("[Seed] {Count} plans inserted from {File}.", plans.Count, Path.Combine(seedFilePath, "plans.json"));
                }
            }

            // Trainers and Members: demo data, so the Membership and Session pages work on a fresh database
            if (!await dbContext.Trainers.AnyAsync(ct))
            {
                var trainers = LoadDataFromJsonFile<Trainer>(seedFilePath, "trainers.json");
                if (trainers.Count > 0)
                {
                    foreach (var trainer in trainers)
                    {
                        trainer.CreatedAt = DateTime.Now;
                        trainer.HireDate = DateTime.Now;
                    }

                    dbContext.Trainers.AddRange(trainers);
                    await dbContext.SaveChangesAsync(ct);
                    logger.LogInformation("[Seed] {Count} trainers inserted from {File}.", trainers.Count, Path.Combine(seedFilePath, "trainers.json"));
                }
            }

            if (!await dbContext.Members.AnyAsync(ct))
            {
                var members = LoadDataFromJsonFile<Member>(seedFilePath, "members.json");
                if (members.Count > 0)
                {
                    foreach (var member in members)
                    {
                        member.CreatedAt = DateTime.Now;
                        member.JoinDate = DateTime.Now;
                    }

                    dbContext.Members.AddRange(members);
                    await dbContext.SaveChangesAsync(ct);
                    logger.LogInformation("[Seed] {Count} members inserted from {File}.", members.Count, Path.Combine(seedFilePath, "members.json"));
                }
            }

            // Session 08 - Demo: the Memberships and Sessions pages are empty on a fresh database,
            // which makes the demo look broken. Both tables get a small realistic set, and each is
            // filled only while it is still empty, the same rule as the seed files above.
            if (!await dbContext.Memberships.AnyAsync(ct))
            {
                var memberIds = await dbContext.Members.OrderBy(m => m.Id).Select(m => m.Id).Take(4).ToListAsync(ct);
                var plans = await dbContext.Plans.OrderBy(p => p.Id).Select(p => new { p.Id, p.DurationDays }).Take(4).ToListAsync(ct);

                if (memberIds.Count > 0 && plans.Count > 0)
                {
                    var today = DateTime.Today;
                    var memberships = new List<Membership>();

                    for (var i = 0; i < memberIds.Count; i++)
                    {
                        var plan = plans[i % plans.Count];

                        // One expired membership, so the Expired filter has something to show.
                        var start = i == 1 ? today.AddDays(-(plan.DurationDays + 30)) : today.AddDays(-10);

                        memberships.Add(new Membership
                        {
                            MemberId = memberIds[i],
                            PlanId = plan.Id,
                            StartDate = start,
                            EndDate = start.AddDays(plan.DurationDays),
                            CreatedAt = DateTime.Now
                        });
                    }

                    dbContext.Memberships.AddRange(memberships);
                    await dbContext.SaveChangesAsync(ct);
                    logger.LogInformation("[Seed] {Count} memberships inserted for the demo.", memberships.Count);
                }
            }

            if (!await dbContext.Sessions.AnyAsync(ct))
            {
                var trainerIds = await dbContext.Trainers.OrderBy(t => t.Id).Select(t => t.Id).Take(3).ToListAsync(ct);

                if (trainerIds.Count > 0)
                {
                    var now = DateTime.Now;
                    int Trainer(int index) => trainerIds[Math.Min(index, trainerIds.Count - 1)];

                    var sessions = new List<Session>
                    {
                        // One completed, one running right now, one upcoming: all three states on one page.
                        new() { Name = "Morning Strength", Description = "Full-body strength circuit with free weights.", Capacity = 20, StartDate = now.Date.AddDays(-2).AddHours(9), EndDate = now.Date.AddDays(-2).AddHours(10), TrainerId = Trainer(0), CreatedAt = now },
                        new() { Name = "HIIT Express", Description = "30 minutes of intervals on the bikes and rowers.", Capacity = 15, StartDate = now.AddMinutes(-20), EndDate = now.AddMinutes(40), TrainerId = Trainer(1), CreatedAt = now },
                        new() { Name = "Yoga Flow", Description = "Mobility and breathing session for all levels.", Capacity = 25, StartDate = now.Date.AddDays(2).AddHours(18), EndDate = now.Date.AddDays(2).AddHours(19), TrainerId = Trainer(2), CreatedAt = now },
                    };

                    dbContext.Sessions.AddRange(sessions);
                    await dbContext.SaveChangesAsync(ct);
                    logger.LogInformation("[Seed] {Count} sessions inserted for the demo.", sessions.Count);
                }
            }
        }

        /// <summary>Reads one seed file from the folder and turns it into a list of entities.</summary>
        private static List<T> LoadDataFromJsonFile<T>(string FolderPath, string FileName)
        {
            var filePath = Path.Combine(FolderPath, FileName);

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Seed Data File Not Found : {filePath}");

            var data = File.ReadAllText(filePath);
            var items = JsonSerializer.Deserialize<List<T>>(data, JsonOptions);

            return items ?? new List<T>();
        }
    }
}

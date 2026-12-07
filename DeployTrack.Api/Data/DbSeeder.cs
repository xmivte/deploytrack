using System.Globalization;
using DeployTrack.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace DeployTrack.Api.Data;

// Fills an empty database with demo data: 4 users, 5 projects, 14 environments and
// 48 deployments. It runs on every startup, but each part is skipped once its table has
// rows, so data created during a demo is kept. To start over, drop the database and run
// the API again.
public static class DbSeeder
{
    public static void Seed(AppDbContext db, string demoPassword)
    {
        if (!db.Users.Any())
        {
            var passwordHasher = new PasswordHasher<User>();

            db.Users.AddRange(
                NewUser("admin@deploytrack.test", UserRole.Admin, demoPassword, passwordHasher),
                NewUser("manager@deploytrack.test", UserRole.ReleaseManager, demoPassword, passwordHasher),
                NewUser("jonas@deploytrack.test", UserRole.Developer, demoPassword, passwordHasher),
                NewUser("egle@deploytrack.test", UserRole.Developer, demoPassword, passwordHasher));

            db.SaveChanges();
        }

        if (db.Projects.Any())
        {
            return;
        }

        List<Project> projects = new()
        {
            PaymentsService(),
            CustomerPortal(),
            InventoryApi(),
            NotificationHub(),
            AnalyticsPipeline()
        };

        // Spread the deployments between the two developers, so that the "only your own
        // deployments" rule can be shown with real data.
        List<User> developers = db.Users
            .Where(u => u.Role == UserRole.Developer)
            .OrderBy(u => u.Id)
            .ToList();

        int counter = 0;
        foreach (Project project in projects)
        {
            foreach (ProjectEnvironment environment in project.Environments)
            {
                foreach (Deployment deployment in environment.Deployments)
                {
                    deployment.CreatedByUser = developers[counter % developers.Count];
                    counter++;
                }
            }
        }

        db.Projects.AddRange(projects);
        db.SaveChanges();
    }

    private static User NewUser(string email, UserRole role, string password, PasswordHasher<User> passwordHasher)
    {
        var user = new User
        {
            Email = email,
            Role = role,
            CreatedAt = DateTime.UtcNow
        };

        user.PasswordHash = passwordHasher.HashPassword(user, password);
        return user;
    }

    private static Project PaymentsService()
    {
        var project = NewProject("Payments Service",
            "Processes card payments, bank transfers and refunds for the online store.",
            "https://github.com/acme-retail/payments-service", "2026-03-14 08:00");

        var development = NewEnvironment("Development", EnvironmentType.Development,
            "https://payments-dev.example.com", "eu-north-1", false);
        development.Deployments.Add(NewDeployment("v2.3.0", "4f9c2ab", DeploymentStatus.Succeeded, "2026-09-02 09:12",
            "Adds Apple Pay support."));
        development.Deployments.Add(NewDeployment("v2.3.1", "8d1e07c", DeploymentStatus.Succeeded, "2026-09-10 14:40",
            "Fixes duplicate charge when the user double clicks Pay."));
        development.Deployments.Add(NewDeployment("v2.3.2", "c03b5d9", DeploymentStatus.Failed, "2026-09-24 11:05",
            "Database migration timed out on the ledger table."));
        development.Deployments.Add(NewDeployment("v2.3.2", "e72a4f1", DeploymentStatus.Succeeded, "2026-09-25 10:30",
            "Retry with the ledger migration split into batches."));
        development.Deployments.Add(NewDeployment("v2.3.3", "1b6d8e2", DeploymentStatus.Succeeded, "2026-10-08 13:20",
            "Fixes rounding of partial refunds in EUR."));
        development.Deployments.Add(NewDeployment("v2.4.0-beta", "5a90f3c", DeploymentStatus.Succeeded, "2026-10-14 16:45",
            "First build with the new payment provider SDK."));
        development.Deployments.Add(NewDeployment("v2.4.0-beta.2", "9e4c1a7", DeploymentStatus.InProgress, "2026-10-17 15:10",
            "Provider webhooks moved to a separate queue."));

        var testing = NewEnvironment("Testing", EnvironmentType.Testing,
            "https://payments-test.example.com", "eu-north-1", false);
        testing.Deployments.Add(NewDeployment("v2.3.1", "8d1e07c", DeploymentStatus.Succeeded, "2026-09-12 09:00", null));
        testing.Deployments.Add(NewDeployment("v2.3.2", "e72a4f1", DeploymentStatus.Succeeded, "2026-09-26 09:30", null));
        testing.Deployments.Add(NewDeployment("v2.3.3", "1b6d8e2", DeploymentStatus.Succeeded, "2026-10-09 10:15", null));
        testing.Deployments.Add(NewDeployment("v2.4.0-beta", "5a90f3c", DeploymentStatus.Succeeded, "2026-10-15 11:00",
            "Regression suite passed, two flaky checkout tests skipped."));

        var staging = NewEnvironment("Staging", EnvironmentType.Staging,
            "https://payments-staging.example.com", "eu-central-1", false);
        staging.Deployments.Add(NewDeployment("v2.3.1", "8d1e07c", DeploymentStatus.Succeeded, "2026-09-15 08:45", null));
        staging.Deployments.Add(NewDeployment("v2.3.2", "e72a4f1", DeploymentStatus.Succeeded, "2026-09-29 08:30", null));
        staging.Deployments.Add(NewDeployment("v2.3.3", "1b6d8e2", DeploymentStatus.Succeeded, "2026-10-12 09:10", null));
        staging.Deployments.Add(NewDeployment("v2.4.0-beta", "5a90f3c", DeploymentStatus.Approved, "2026-10-16 17:00",
            "Waiting for the provider sandbox credentials."));

        var production = NewEnvironment("Production", EnvironmentType.Production,
            "https://payments.example.com", "eu-central-1", true);
        production.Deployments.Add(NewDeployment("v2.3.0", "4f9c2ab", DeploymentStatus.Succeeded, "2026-09-08 06:00",
            "Apple Pay enabled for all customers."));
        production.Deployments.Add(NewDeployment("v2.3.1", "8d1e07c", DeploymentStatus.Succeeded, "2026-09-18 06:00",
            "Hotfix for duplicate charges."));
        production.Deployments.Add(NewDeployment("v2.3.2", "e72a4f1", DeploymentStatus.Rejected, "2026-10-01 07:30",
            "Rejected because of the quarter close release freeze."));
        production.Deployments.Add(NewDeployment("v2.3.2", "e72a4f1", DeploymentStatus.Succeeded, "2026-10-06 06:00",
            "Released after the freeze ended."));
        production.Deployments.Add(NewDeployment("v2.3.3", "1b6d8e2", DeploymentStatus.PendingApproval, "2026-10-17 12:00",
            "Refund rounding fix. Needs approval from the release manager."));

        project.Environments.Add(development);
        project.Environments.Add(testing);
        project.Environments.Add(staging);
        project.Environments.Add(production);
        return project;
    }

    private static Project CustomerPortal()
    {
        var project = NewProject("Customer Portal",
            "Self-service website where customers track orders, download invoices and manage returns.",
            "https://github.com/acme-retail/customer-portal", "2026-04-02 10:30");

        var development = NewEnvironment("Development", EnvironmentType.Development,
            "https://portal-dev.example.com", "eu-north-1", false);
        development.Deployments.Add(NewDeployment("1.8.0", "a3c7e90", DeploymentStatus.Succeeded, "2026-09-05 12:00",
            "New order tracking page."));
        development.Deployments.Add(NewDeployment("1.9.0", "f12d4b6", DeploymentStatus.Succeeded, "2026-09-30 15:20",
            "Returns can be started without contacting support."));
        development.Deployments.Add(NewDeployment("1.9.1", "07be3c5", DeploymentStatus.Succeeded, "2026-10-13 10:05",
            "Fixes invoice PDF download in Safari."));

        var staging = NewEnvironment("Staging", EnvironmentType.Staging,
            "https://portal-staging.example.com", "eu-central-1", false);
        staging.Deployments.Add(NewDeployment("1.8.0", "a3c7e90", DeploymentStatus.Succeeded, "2026-09-08 09:00", null));
        staging.Deployments.Add(NewDeployment("1.9.0", "f12d4b6", DeploymentStatus.Succeeded, "2026-10-02 09:00", null));
        staging.Deployments.Add(NewDeployment("1.9.1", "07be3c5", DeploymentStatus.Succeeded, "2026-10-14 09:30", null));

        var production = NewEnvironment("Production", EnvironmentType.Production,
            "https://portal.example.com", "eu-central-1", true);
        production.Deployments.Add(NewDeployment("1.8.0", "a3c7e90", DeploymentStatus.Succeeded, "2026-09-10 05:30", null));
        production.Deployments.Add(NewDeployment("1.9.0", "f12d4b6", DeploymentStatus.Failed, "2026-10-05 05:30",
            "Health check failed, returns service was not reachable."));
        production.Deployments.Add(NewDeployment("1.9.0", "f12d4b6", DeploymentStatus.Succeeded, "2026-10-06 05:30",
            "Redeployed after the returns service was scaled up."));
        production.Deployments.Add(NewDeployment("1.9.1", "07be3c5", DeploymentStatus.Approved, "2026-10-16 18:00",
            "Scheduled for the Monday morning window."));

        project.Environments.Add(development);
        project.Environments.Add(staging);
        project.Environments.Add(production);
        return project;
    }

    private static Project InventoryApi()
    {
        var project = NewProject("Inventory API",
            "Keeps stock levels for every warehouse and reserves items while an order is being paid.",
            "https://github.com/acme-retail/inventory-api", "2026-01-20 09:15");

        var development = NewEnvironment("Development", EnvironmentType.Development,
            "https://inventory-dev.example.com", "eu-north-1", false);
        development.Deployments.Add(NewDeployment("v4.1.0", "2c8f61d", DeploymentStatus.Succeeded, "2026-09-03 11:30",
            "Reservations expire after 15 minutes."));
        development.Deployments.Add(NewDeployment("v4.2.0", "b95e0a3", DeploymentStatus.Succeeded, "2026-10-01 14:00",
            "Adds the Kaunas warehouse."));
        development.Deployments.Add(NewDeployment("v4.2.1", "64d2c8f", DeploymentStatus.Cancelled, "2026-10-10 16:25",
            "Cancelled, the wrong branch was selected."));

        var testing = NewEnvironment("Testing", EnvironmentType.Testing,
            "https://inventory-test.example.com", "eu-north-1", false);
        testing.Deployments.Add(NewDeployment("v4.1.0", "2c8f61d", DeploymentStatus.Succeeded, "2026-09-04 10:00", null));
        testing.Deployments.Add(NewDeployment("v4.2.0", "b95e0a3", DeploymentStatus.Succeeded, "2026-10-02 10:00", null));

        var production = NewEnvironment("Production", EnvironmentType.Production,
            "https://inventory.example.com", "eu-central-1", true);
        production.Deployments.Add(NewDeployment("v4.1.0", "2c8f61d", DeploymentStatus.Succeeded, "2026-09-09 06:15", null));
        production.Deployments.Add(NewDeployment("v4.2.0", "b95e0a3", DeploymentStatus.Succeeded, "2026-10-07 06:15",
            "Kaunas warehouse live."));

        project.Environments.Add(development);
        project.Environments.Add(testing);
        project.Environments.Add(production);
        return project;
    }

    private static Project NotificationHub()
    {
        var project = NewProject("Notification Hub",
            "Sends order confirmations and delivery updates by email, SMS and push notification.",
            "https://github.com/acme-retail/notification-hub", "2026-05-11 13:00");

        var development = NewEnvironment("Development", EnvironmentType.Development,
            "https://notify-dev.example.com", "eu-north-1", false);
        development.Deployments.Add(NewDeployment("0.9.0", "d4a17e3", DeploymentStatus.Succeeded, "2026-09-11 10:40",
            "Push notifications through Firebase."));
        development.Deployments.Add(NewDeployment("0.9.1", "38f0b9c", DeploymentStatus.Succeeded, "2026-10-03 12:10",
            "SMS templates in Lithuanian and English."));
        development.Deployments.Add(NewDeployment("0.10.0", "7c2e5a8", DeploymentStatus.Succeeded, "2026-10-15 09:50",
            "Users can choose which channels they receive."));

        var production = NewEnvironment("Production", EnvironmentType.Production,
            "https://notify.example.com", "eu-central-1", true);
        production.Deployments.Add(NewDeployment("0.9.0", "d4a17e3", DeploymentStatus.Succeeded, "2026-09-16 06:30", null));
        production.Deployments.Add(NewDeployment("0.9.1", "38f0b9c", DeploymentStatus.Succeeded, "2026-10-08 06:30", null));
        production.Deployments.Add(NewDeployment("0.10.0", "7c2e5a8", DeploymentStatus.PendingApproval, "2026-10-16 14:20",
            "Channel preferences, needs a privacy review first."));

        project.Environments.Add(development);
        project.Environments.Add(production);
        return project;
    }

    private static Project AnalyticsPipeline()
    {
        var project = NewProject("Analytics Pipeline",
            "Builds the nightly sales and website traffic reports for management.",
            "https://github.com/acme-retail/analytics-pipeline", "2026-02-27 15:45");

        var staging = NewEnvironment("Staging", EnvironmentType.Staging,
            "https://analytics-staging.example.com", "eu-north-1", false);
        staging.Deployments.Add(NewDeployment("v1.4.0", "e8b3d27", DeploymentStatus.Succeeded, "2026-09-07 20:00",
            "Weekly report split by region."));
        staging.Deployments.Add(NewDeployment("v1.5.0", "0fa9c64", DeploymentStatus.Succeeded, "2026-10-04 20:00",
            "Reports exported to the shared drive as XLSX."));

        var production = NewEnvironment("Production", EnvironmentType.Production,
            "https://analytics.example.com", "eu-north-1", true);
        production.Deployments.Add(NewDeployment("v1.4.0", "e8b3d27", DeploymentStatus.Succeeded, "2026-09-12 21:00", null));
        production.Deployments.Add(NewDeployment("v1.5.0", "0fa9c64", DeploymentStatus.Failed, "2026-10-10 21:00",
            "Nightly job ran out of memory on the October data."));
        production.Deployments.Add(NewDeployment("v1.4.0", "e8b3d27", DeploymentStatus.Succeeded, "2026-10-11 07:00",
            "Rolled back to the previous version until the memory issue is fixed."));

        project.Environments.Add(staging);
        project.Environments.Add(production);
        return project;
    }

    private static Project NewProject(string name, string description, string repositoryUrl, string createdAt)
    {
        return new Project
        {
            Name = name,
            Description = description,
            RepositoryUrl = repositoryUrl,
            CreatedAt = Utc(createdAt)
        };
    }

    private static ProjectEnvironment NewEnvironment(string name, EnvironmentType type, string url, string region,
        bool requiresApproval)
    {
        return new ProjectEnvironment
        {
            Name = name,
            Type = type,
            Url = url,
            Region = region,
            Color = ColorFor(type),
            RequiresApproval = requiresApproval
        };
    }

    private static Deployment NewDeployment(string version, string commitSha, DeploymentStatus status,
        string deployedAt, string? releaseNotes)
    {
        return new Deployment
        {
            Version = version,
            CommitSha = commitSha,
            Status = status,
            DeployedAt = Utc(deployedAt),
            ReleaseNotes = releaseNotes
        };
    }

    // Each environment type gets the same color in every project, so the UI can use it later.
    private static string ColorFor(EnvironmentType type)
    {
        switch (type)
        {
            case EnvironmentType.Development:
                return "#3B82F6";
            case EnvironmentType.Testing:
                return "#8B5CF6";
            case EnvironmentType.Staging:
                return "#F59E0B";
            default:
                return "#EF4444";
        }
    }

    // PostgreSQL stores these columns as "timestamp with time zone", which only accepts UTC values.
    private static DateTime Utc(string value)
    {
        DateTime parsed = DateTime.ParseExact(value, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
        return DateTime.SpecifyKind(parsed, DateTimeKind.Utc);
    }
}

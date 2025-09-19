namespace Accounting.Infrastructure.Services;

public interface IDbInitializer
{
    /// <summary>
    /// Applies any pending migrations for the context to the database.
    /// Will create the database if it does not already exist.
    /// Migrations folder is required
    /// </summary>
    void Initialize();

    /// <summary>
    /// Adds some default values to the Db
    /// </summary>
    void SeedData();

    Task SeedTasks();

    Task SeedBaseInfoType();

    Task SeedAccountingHead();

    Task SeedQuestionSettings();
    Task SeedSettings();

    Task SeedProvinceAndCity();

    Task SeedUsers();

    Task SeedRoles();

    Task SeedFinancialYears();
    Task SeedUserGroup();
}
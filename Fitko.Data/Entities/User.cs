namespace Fitko.Data.Entities;

public class User
{
    public int Id { get; set; }
    public string Uid { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public ICollection<Activity> Activities { get; set; } = [];
}

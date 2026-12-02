using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;

public class Draw
{
    public int Id {get;set;}
    public string Key {get;set;} = Keys.New();
    public string Title {get;set;} = "";
    public decimal? Budget {get;set;}
    public string Currency {get;set;} = "EUR";
    public DateOnly? Date {get;set;}
    public bool Finished {get;set;}
    public List<Person> People {get;set;} = [];
}
public class Person
{
    public int Id {get;set;}
    public int DrawId {get;set;}
    public string Key {get;set;} = Keys.New();
    public string Name {get;set;} = "";
    public int? PartnerId {get;set;}
    public int? RecipientId {get;set;}
    public string Wishes {get;set;} = "";
}
public static class Keys
{
    public static string New() => Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(32));
}
public class LotteryDb(DbContextOptions<LotteryDb> options) : DbContext(options)
{
    public DbSet<Draw> Draws => Set<Draw>();
    public DbSet<Person> People => Set<Person>();
    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Draw>().HasIndex(x=>x.Key).IsUnique();
        model.Entity<Person>().HasIndex(x=>x.Key).IsUnique();
    }
}
public static class Matching
{
    public static bool Assign(List<Person> people)
    {
        if (people.Count < 2) return false;
        var choices = people.ToDictionary(p => p.Id, p => people.Where(r => r.Id != p.Id && r.Id != p.PartnerId).Select(r => r.Id).ToArray());
        foreach (var options in choices.Values) RandomNumberGenerator.Shuffle(options.AsSpan());
        var owners = new Dictionary<int,int>();
        bool Place(int giver, HashSet<int> seen)
        {
            foreach (var recipient in choices[giver])
            {
                if (!seen.Add(recipient)) continue;
                if (owners.TryGetValue(recipient, out var previous) && !Place(previous, seen)) continue;
                owners[recipient] = giver;
                return true;
            }
            return false;
        }
        var order = people.ToArray();
        RandomNumberGenerator.Shuffle(order.AsSpan());
        if (!order.All(p => Place(p.Id, []))) return false;
        var byId = people.ToDictionary(p => p.Id);
        foreach (var (recipient,giver) in owners) byId[giver].RecipientId = recipient;
        return true;
    }
}
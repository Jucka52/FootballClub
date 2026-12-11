using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace FootballClub.Domain;
public class Match : IEntity
{
    public Guid Id { get; set; }
    public Guid TeamId { get; set; }
    [Required, StringLength(100)] public string Opponent { get; set; } = "";
    public DateTime Date { get; set; } = DateTime.Today;
    [Required, StringLength(150)] public string Venue { get; set; } = "";
    [Range(0,99)] public int? GoalsFor { get; set; }
    [Range(0,99)] public int? GoalsAgainst { get; set; }
    [JsonIgnore] public Team? Team { get; set; }
    [JsonIgnore] public List<Goal> Goals { get; set; } = new();
}

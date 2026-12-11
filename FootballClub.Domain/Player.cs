using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace FootballClub.Domain;
public class Player : IEntity
{
    public Guid Id { get; set; }
    [Required, StringLength(100)] public string FullName { get; set; } = "";
    [Range(1,99)] public int Number { get; set; } = 1;
    [Required, StringLength(30)] public string Position { get; set; } = "Полузащитник";
    public Guid TeamId { get; set; }
    [JsonIgnore] public Team? Team { get; set; }
    [JsonIgnore] public List<Goal> ScoredGoals { get; set; } = new();
    [JsonIgnore] public List<Goal> Assists { get; set; } = new();
}

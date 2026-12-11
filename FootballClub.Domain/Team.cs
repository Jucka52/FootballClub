using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace FootballClub.Domain;
public class Team : IEntity
{
    public Guid Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [StringLength(100)] public string City { get; set; } = "";
    [JsonIgnore] public List<Player> Players { get; set; } = new();
    [JsonIgnore] public List<Match> Matches { get; set; } = new();
}

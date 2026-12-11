using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace FootballClub.Domain;
public class Goal : IEntity
{
    public Guid Id { get; set; }
    public Guid MatchId { get; set; }
    public Guid ScorerId { get; set; }
    public Guid? AssisterId { get; set; }
    [Range(1,130)] public int Minute { get; set; } = 1;
    [JsonIgnore] public Match? Match { get; set; }
    [JsonIgnore] public Player? Scorer { get; set; }
    [JsonIgnore] public Player? Assister { get; set; }
}

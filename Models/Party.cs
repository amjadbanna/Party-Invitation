using System.ComponentModel.DataAnnotations;

namespace PartyProject.Models
{
    public class Party
    {

        public int Id { get; set; }

        [Required(ErrorMessage =" Please enter a description.")]
        public string Description { get; set; }

        public DateTime EventDate {  get; set; }

        public string? Location { get; set; }

        public bool IsDeleted { get; set; } = false;

        public List<Invitation> Invitations { get; set; } = new List<Invitation>();



    }
}

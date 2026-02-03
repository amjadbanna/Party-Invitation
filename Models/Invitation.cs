using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PartyProject.Models
{
    public class Invitation
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter a guest name.")]
        public string GuestName { get; set; }

        [Required(ErrorMessage = "Please enter an email address.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string GuestEmail { get; set; }

        public bool IsSent { get; set; } = false;

        public ResponseStatus Status { get; set; } = ResponseStatus.Pending;

        public int PartyId { get; set; }

        [ForeignKey("PartyId")]
        public Party? Party { get; set; }
    }

    public enum ResponseStatus
    {
        Pending,
        Accepted,
        Declined
    }
}


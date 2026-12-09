using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace WebApiPoliMusicRestXMLV4.Models
{
    [DataContract(Namespace = "")]
    public class Song
    {
        [DataMember(Order = 0)]
        public int Id { get; set; }

        [DataMember(Order = 1)]
        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [DataMember(Order = 2)]
        [Required]
        [StringLength(255)]
        public string Path { get; set; }

        [DataMember(Order = 3)]
        public int? Plays { get; set; }
    }
}

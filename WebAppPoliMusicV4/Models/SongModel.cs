using System.Runtime.Serialization;

namespace WebAppPoliMusicV4.Models
{
    [DataContract(Name = "Song", Namespace = "")]
    public class SongModel
    {
        [DataMember(Order = 0)]
        public int Id { get; set; }

        [DataMember(Order = 1)]
        public string Name { get; set; }

        [DataMember(Order = 2)]
        public string Path { get; set; }

        [DataMember(Order = 3)]
        public int? Plays { get; set; }
    }
}

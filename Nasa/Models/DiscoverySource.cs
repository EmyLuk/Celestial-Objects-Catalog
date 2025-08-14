namespace Nasa.Models
{
    public class DiscoverySource
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public DateTime EstablishmentDate { get; set; }

        public string Type { get; set; } // Space telescope, Ground telescope, Other

        public string StateOwner { get; set; } // ex: USA, ESA, etc.

        public ICollection<CelestialObject> CelestialObjects { get; set; } = new List<CelestialObject>();
    }
}
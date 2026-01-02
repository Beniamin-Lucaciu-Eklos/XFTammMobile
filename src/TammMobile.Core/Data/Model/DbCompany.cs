
namespace TammMobile.Core.Data
{
    public class DbCompany
    {
        public string Id { get; set; }

        public string ExternalId { get; set; }
        
        public string InternalId { get; set; }

        public string Name { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }
}

using High_Performance_Redis_API.Models;

namespace High_Performance_Redis_API.Models
{
    public class User : BaseEntity
    {
        public string UserName { get; set; }
        public string Email { get; set; }
    }
}

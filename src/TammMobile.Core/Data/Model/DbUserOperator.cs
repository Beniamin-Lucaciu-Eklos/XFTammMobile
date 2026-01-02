
namespace TammMobile.Core.Data
{
    public class DbUserOperator
    {
        public DbUserOperator() { }

        public DbUserOperator(string userId, string operatorId)
        {
            OperatorId = operatorId;
            UserId = userId;
        }

        public int Id { get; set; }

        public string UserId { get; set; }

        public string OperatorId { get; set; }
    }
}
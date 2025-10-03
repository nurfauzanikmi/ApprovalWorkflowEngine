namespace RequisitionWorkflowEngine.Models
{
    internal class User
    {
        public string Username { get; set; }
        public int Level { get; set; }

        internal User(string username, int level)
        {
            Username = username;
            Level = level;
        }
    }
}

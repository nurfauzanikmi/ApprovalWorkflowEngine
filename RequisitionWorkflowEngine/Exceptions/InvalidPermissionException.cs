namespace RequisitionWorkflowEngine.Exceptions
{
    public class InvalidPermissionException : Exception
    {
        public InvalidPermissionException() { }

        public InvalidPermissionException(string message) : base(message) { }
    }
}

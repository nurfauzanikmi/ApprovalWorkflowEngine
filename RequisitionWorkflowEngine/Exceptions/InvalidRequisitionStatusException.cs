namespace RequisitionWorkflowEngine.Exceptions
{
    public class InvalidRequisitionStatusException : Exception
    {
        public InvalidRequisitionStatusException() : base("Invalid Requisition Status") { }

        public InvalidRequisitionStatusException(string message) : base(message) { }

        public InvalidRequisitionStatusException(string message, Exception inner)
        : base(message, inner) { }
    }
}

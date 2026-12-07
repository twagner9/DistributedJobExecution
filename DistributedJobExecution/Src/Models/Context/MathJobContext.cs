namespace DistributedJobExecution.Src.Models.Context
{
    public class MathJobContext : JobContext
    {
        public double Operand1 { get; }
        public double Operand2 { get; }
        public char Operation { get; }
        private readonly long JobId;
        public MathJobContext(long JobId, char operation, double operand1, double operand2)
        {
            this.JobId = JobId;
            Operation = operation;
            Operand1 = operand1;
            Operand2 = operand2;
        }
    }
}

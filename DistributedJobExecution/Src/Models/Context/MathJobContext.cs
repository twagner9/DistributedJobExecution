namespace DistributedJobExecution.Src.Models.Context
{
    public class MathJobContext : JobContext
    {
        public double Operand1 { get; }
        public double Operand2 { get; }
        public char Operation { get; }
        public MathJobContext(ulong id, char operation, double operand1, double operand2)
        {
            // TODO: maybe just use the Utils.AssignJobId() function here directly?
            // Or perhaps in the JobContext class, if possible
            JobId = id;
            Operation = operation;
            Operand1 = operand1;
            Operand2 = operand2;
        }
    }
}

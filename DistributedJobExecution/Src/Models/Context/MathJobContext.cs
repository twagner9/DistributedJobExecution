using System.Text;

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

        public override string GetJobDetails()
        {
            return $"Job ID:\n{JobId}\nJob Type:\nMathJob.\nJob Arguments:\nOperation:{Operation}\nOperand 1:\n{Operand1}\nOperand 2:\n{Operand2}";
        }
    }
}

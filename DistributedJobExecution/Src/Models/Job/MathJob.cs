using System.ComponentModel;
using DistributedJobExecution.Src.Interfaces;
using DistributedJobExecution.Src.Models.Context;

namespace DistributedJobExecution.Src.Models.Job
{
    public class MathJob : IJob<double>
    {
        public JobContext Context { get; } // Compiler generates the getter
        public double Result { get; private set; }
        private MathJobContext MathContext { get; }

        public MathJob(MathJobContext context)
        {
            MathContext = context;
            Context = context;
        }

        public void Execute()
        {
            char mathOp = MathContext.Operation;
            switch (mathOp)
            {
                case '+':
                    Result = MathContext.Operand1 + MathContext.Operand2;
                    Console.WriteLine($"Sum: {Result}");
                    break;
                case '-':
                    Result = MathContext.Operand1 - MathContext.Operand2;
                    Console.WriteLine($"Difference: {Result}");
                    break;
                case '*':
                    Result = MathContext.Operand1 * MathContext.Operand2;
                    Console.WriteLine($"Product: {Result}");
                    break;
                case '/':
                    if (MathContext.Operand2 == 0)
                        throw new DivideByZeroException("Division operation is attempting division by 0.");
                    Result = MathContext.Operand1 / MathContext.Operand2;
                    Console.WriteLine($"Quotient: {Result}");
                    break;
                default:
                    throw new ArgumentException("Invalid operation given in MathJob.");
            }
        }
    }
}
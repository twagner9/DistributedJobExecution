using System.ComponentModel;
using DistributedJobExecution.Src.Interfaces;
using DistributedJobExecution.Src.Models.Context;

namespace DistributedJobExecution.Src.Models.Job
{
    public class MathJob : IJob
    {
        public JobContext Context { get; } // Compiler generates the getter
        private MathJobContext MathContext { get; }

        public MathJob(MathJobContext context)
        {
            MathContext = context;
            Context = context;
        }

        public int Execute()
        {
            char mathOp = MathContext.Operation;
            double result;
            switch (mathOp)
            {
                case '+':
                    result = MathContext.Operand1 + MathContext.Operand2;
                    Console.WriteLine($"Sum: {result}");
                    break;
                case '-':
                    result = MathContext.Operand1 - MathContext.Operand2;
                    Console.WriteLine($"Difference: {result}");
                    break;
                case '*':
                    result = MathContext.Operand1 * MathContext.Operand2;
                    Console.WriteLine($"Product: {result}");
                    break;
                case '/':
                    if (MathContext.Operand2 == 0)
                        throw new DivideByZeroException("Division operation is attempting division by 0.");
                    result = MathContext.Operand1 / MathContext.Operand2;
                    Console.WriteLine($"Quotient: {result}");
                    break;
                default:
                    throw new ArgumentException("Invalid operation given in MathJob.");
            }
            return 0;
        }
    }
}
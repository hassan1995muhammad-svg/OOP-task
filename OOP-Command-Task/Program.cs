
using System;

//Result Class - for shared results from command
public class Result
{
    public int Value { get; set; }
    public Result(int value)
    {
        Value = value;
    }
}

//Command Interface
public interface ICommand
{
    void Run(Result r);
    void Undo(Result r);
}

//Command Classes
public class IncrementCmd : ICommand
{
    public void Run(Result r)
    {
        r.Value++;
    }

    public void Undo(Result r)
    {
        r.Value--;
    }
}

public class DecrementCmd : ICommand
{
    public void Run(Result r)
    {
        r.Value--;
    }

    public void Undo(Result r)
    {
        r.Value++;
    }
}

public class DoubleCmd : ICommand
{
    public void Run(Result r)
    {
        r.Value *= 2;
    }

    public void Undo(Result r)
    {
        r.Value /= 2;
    }
}

public class RandAddCmd : ICommand
{
    private int randValue;
    public void Run(Result r)
    {
        randValue = new Random().Next(1, 100);
        r.Value += randValue;
    }

    public void Undo(Result r)
    {
        r.Value -= randValue;
    }
}

class Program
{
    static void Main(string[] args)
    {

        if (args.Length != 1)
        {
            Console.WriteLine("Enter at least one integer to start");
            return;
        }
        if (!int.TryParse(args[0], out int initialValue))
        {
            Console.WriteLine("Invalid integer input");
            return;
        }

        Result r = new Result(initialValue);

        //Stack to hold commands for undo functionality
        Stack<ICommand> commands = new Stack<ICommand>();

        while (true)
        {
            Console.Write("Please Enter a Command : ");
            string input = Console.ReadLine().Trim().ToLower();

            if (input == "undo")
            {
                if (commands.Count == 0)
                {
                    Console.WriteLine("No commands to undo");
                    continue;
                }
                else
                {
                    commands.Pop().Undo(r); //execute undo of last command
                    Console.WriteLine($"Result Value: {r.Value}");
                    continue;
                }
            }

            ICommand command = input switch
            {
                "increment" => new IncrementCmd(),
                "decrement" => new DecrementCmd(),
                "double" => new DoubleCmd(),
                "randadd" => new RandAddCmd(),
                _ => null
            };

            if (command != null)
            {
                command.Run(r); //execute command
                commands.Push(command); //store command for undo
                Console.WriteLine($"Result Value: {r.Value}");
            }
            else
            {
                Console.WriteLine("Unknown command"); continue;
            }
        }
    }
}

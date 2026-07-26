using SDG.Unturned;
using System.Collections.Concurrent;

namespace InputInterface
{
    public class ConsoleIo : ICommandInputOutput
    {
        public event CommandInputHandler inputCommitted;
        private readonly ConcurrentQueue<string> pendingCommands = new();

        public void initialize(CommandWindow commandWindow) { }

        public void QueueCommand(string command)
        {
            pendingCommands.Enqueue(command);
        }

        public void update()
        {
            while (pendingCommands.TryDequeue(out var command))
            {
                Helper.Print($"Executing: {command}");
                inputCommitted?.Invoke(command);
            }
        }

        public void shutdown(CommandWindow pwndCommandWindow) { }

        public void outputInformation(string information)
        {
            Helper.Print(information);
        }
            
        public void outputWarning(string warning)
        {
            Helper.Warning(warning);
        }

        public void outputError(string error)
        {
            Helper.Error(error);
        }
    }
}

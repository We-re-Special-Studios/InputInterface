using System;
using System.Text;
using SDG.Unturned;
using System.Collections.Concurrent;


namespace InputInterface
{
    public class ConsoleIo : ICommandInputOutput
    {        
        private readonly ConcurrentQueue<PendingCommand> commandQueue = new();
        private StringBuilder sbOutput;

        private class PendingCommand
        {
            public string Text;
            public Action<string> ReturnOutput;
        }


        public void QueueCommand(string commandText, Action<string> returnOutput = null)
        {
            if (string.IsNullOrWhiteSpace(commandText))
            {
                returnOutput?.Invoke(string.Empty);
                return;
            }

            commandQueue.Enqueue(new PendingCommand
            {
                Text = commandText,
                ReturnOutput = returnOutput
            });
        }

        /* Overloads required by ICommandInputOutput */
        public event CommandInputHandler inputCommitted;
        public void initialize(CommandWindow commandWindow) { }

        public void update()
        {
            while (commandQueue.TryDequeue(out var command))
            {
                sbOutput = new StringBuilder();

                Helper.Print($"Executing: {command}");
                inputCommitted?.Invoke(command.Text);

                command.ReturnOutput?.Invoke(sbOutput.ToString());
                sbOutput = null;
            }
        }

        public void shutdown(CommandWindow pwndCommandWindow)
        {
            // We have to release all actions in queue to prevent callback hanging
            while (commandQueue.TryDequeue(out var command))
            {
                command.ReturnOutput?.Invoke(string.Empty);
            }
        }

        public void outputInformation(string information)
        {
            sbOutput?.AppendLine(information);
            Helper.Print(information);
        }
            
        public void outputWarning(string warning)
        {
            sbOutput?.AppendLine(warning);
            Helper.Warning(warning);
        }

        public void outputError(string error)
        {
            sbOutput?.AppendLine(error);
            Helper.Error(error);
        }
    }
}

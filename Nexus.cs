using System;
using SDG.Framework.Modules;
using SDG.Unturned;


namespace InputInterface
{
    public class Nexus : IModuleNexus
    {
        private ConsoleIo mioConsole;
        public void initialize()
        {
            Helper.Print("Initialized Module");
            var config = InputInterfaceConfig.LoadOrCreateDefault();

            mioConsole = new ConsoleIo();
            Dedicator.commandWindow.addIOHandler(mioConsole);

            

            Helper.Print("IO Handler Installed");
        }

        public void shutdown()
        {
            Helper.Print("Shutdown Module");
        }
    }
}
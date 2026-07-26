using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace InputInterface
{
    public class LocalCommandListener
    {
        private readonly int mPort;
        private readonly ConsoleIo mConsole;
        private TcpListener? mListener;
        private volatile bool isRunning;

        public LocalCommandListener(int port, ConsoleIo console)
        {
            mPort = port;
            mConsole = console;
        }

        public void Start()
        {
            if (mPort <= 0)
            {
                Helper.Print("[InputInterface] Listening Port is 0, default command listener disabled.");
                return;
            }

            mListener = new TcpListener(IPAddress.Loopback, mPort);
            mListener.Start();
            isRunning = true;

            var acceptThread = new Thread(AcceptLoop)
            {
                IsBackground = true,
                Name = "InputInterface - LocalListener"
            };
            acceptThread.Start();

            Helper.Print($"[InputInterface] - Local command listener bound to 127.0.0.1:{mPort}");
        }

        public void Stop()
        {
            isRunning = false;
            try
            {
                mListener.Stop();
            }
            catch (SocketException)
            {

            }
        }

        private void AcceptLoop()
        {
            while (isRunning)
            {
                TcpClient client;
                try
                {
                    client = mListener.AcceptTcpClient();
                }
                catch (SocketException)
                {
                    break;
                }
                catch (ObjectDisposedException)
                {
                    break;
                }

                ThreadPool.QueueUserWorkItem(_ => HandleClient(client));
            }
        }

        private void HandleClient(TcpClient client)
        {
            try
            {
                using (client)
                using (var stream = client.GetStream())
                using (var reader = new StreamReader(stream, System.Text.Encoding.UTF8))
                {
                    var commandText = reader.ReadLine();
                    if (string.IsNullOrWhiteSpace(commandText))
                    {
                        return;
                    }

                    var done = new ManualResetEventSlim(false);
                    string output = string.Empty;

                    mConsole.QueueCommand(commandText, result =>
                    {
                        output = result;
                        done.Set();
                    });

                    if (!done.Wait(TimeSpan.FromSeconds(10)))
                    {
                        output = "[InputInterface] - Timed out waiting for command output.";
                    }

                    var responseBytes = Encoding.UTF8.GetBytes(output + "\n");
                    stream.Write(responseBytes, 0, responseBytes.Length);
                    stream.Flush();
                }
            }
            catch (IOException)
            {

            }
        }
    }
}

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace RockPaperScissorsOnline.ServerLogic
{
    internal class Server
    {

        public TcpListener serverListener { get; }
        private ConcurrentDictionary<Guid, ClientInfo> clients;
        private List<UserWithAction> userWithActions;
        public bool IsWhile { get; set; }
        byte[] dryData;
        byte[] cleanData;

        public Server()
        {
            serverListener = new TcpListener(IPAddress.Any, 7777);
            clients = new ConcurrentDictionary<Guid, ClientInfo>();
            userWithActions = new List<UserWithAction>();
            IsWhile = true;
            dryData = new byte[2048];
        }

        public void AcceptClients(ListBox logger)
        {
            serverListener.Start();
            new Thread(ListenMessageClient).Start();

            while (clients.Count != 2)
            {
                try
                {
                    TcpClient client = serverListener.AcceptTcpClient();
                    NetworkStream clientData = client.GetStream();
                    int realLength = clientData.Read(dryData, 0, dryData.Length);
                    cleanData = new byte[realLength];
                    Array.Copy(dryData, cleanData, realLength);

                    string username = JsonSerializer.Deserialize<SendNickname>(cleanData).Nickname;
                    Guid guid = Guid.NewGuid();
                    clients.GetOrAdd(guid, new ClientInfo(client, username));

                    logger.Invoke(() => { logger.Items.Add($"[{DateTime.UtcNow}] New player connected: [{guid}] - [{username}]"); });
                    SenderOnline();
                } catch (Exception e) { }
            }
        }

        private void SenderOnline()
        {
            foreach (var client in clients.Values)
            {
                client.ClientData.Write(JsonSerializer.SerializeToUtf8Bytes(new ServerSend(EnumServerSend.OnlinePlayers, $"{clients.Count}")));
            }
        }

        private void ListenMessageClient()
        {
            while (IsWhile)
            {
                if (clients.Count != 2) { continue; }

                foreach (var client in clients.Values)
                {
                    if (client.ClientData.DataAvailable)
                    {
                        int realLength = client.ClientData.Read(dryData, 0, dryData.Length);
                        cleanData = new byte[realLength];
                        Array.Copy(dryData, cleanData, realLength);

                        ActionEnum action = JsonSerializer.Deserialize<SendAction>(cleanData).Action;
                        userWithActions.Add(new UserWithAction(client.Nickname, action));
                    }
                }

                if (userWithActions.Count == 2)
                {
                    string result = new Compare().CompareWinner(userWithActions);

                    userWithActions.Clear();

                    foreach (var client in clients.Values)
                    {
                        client.ClientData.Write(JsonSerializer.SerializeToUtf8Bytes(new ServerSend(EnumServerSend.Result, result)));
                    }
                }
            }
        }

    }
}

using RockPaperScissorsOnline.ServerLogic;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace RockPaperScissorsOnline
{
    public partial class Form1 : Form
    {
        private Server server;
        private SendNickname userData;
        private TcpClient client;
        private NetworkStream clientData;

        byte[] dryData;
        byte[] cleanData;

        public Form1()
        {
            InitializeComponent();
            dryData = new byte[2048];
        }

        private void OnAction(object sender, EventArgs e)
        {
            LockUnlock();
            Button action = ((Button)sender);

            switch (action.Name)
            {
                case "rock":
                    clientData.Write(SendSerialize(ActionEnum.Rock));
                    break;
                case "paper":
                    clientData.Write(SendSerialize(ActionEnum.Paper));
                    break;
                case "scissors":
                    clientData.Write(SendSerialize(ActionEnum.Scissors));
                    break;
            }
        }

        private byte[] SendSerialize(ActionEnum action)
        {
            return JsonSerializer.SerializeToUtf8Bytes(new SendAction(action));
        }

        private void OnConnect(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nick.Text))
            {
                MessageBox.Show("Ник пустой или пробел", "Еблан");
                return;
            }
            else if (string.IsNullOrWhiteSpace(addres.Text))
            {
                MessageBox.Show("Где айпи и порт", "Еблан");
                return;
            }
            else if (addres.Text.Contains(',') || !addres.Text.Contains(':')
                || (addres.Text.Count(dot => dot == '.') == 4 && !addres.Text.Contains("localhost")))
            {
                MessageBox.Show("Ты как это решил ввести", "Рахит ебаный");
                return;
            }

            nick.Enabled = false;
            addres.Enabled = false;
            connect.Enabled = false;
            host.Enabled = false;

            userData = new SendNickname(nick.Text);

            string[] addresSplit = addres.Text.Split(':');
            client = new TcpClient(addresSplit[0], int.Parse(addresSplit[1]));
            clientData = client.GetStream();
            clientData.Write(JsonSerializer.SerializeToUtf8Bytes(userData));

            LockUnlock(true);
            Task.Run(() => { ListenServer(); });
        }

        private void ListenServer()
        {
            while (true)
            {
                if (!client.Connected)
                {
                    client.Close();
                    clientData.Close();
                    break;
                }

                if (!clientData.DataAvailable)
                {
                    continue;
                }

                int realLength = clientData.Read(dryData, 0, dryData.Length);
                cleanData = new byte[realLength];
                Array.Copy(dryData, cleanData, realLength);

                ServerSend serverSend = JsonSerializer.Deserialize<ServerSend>(cleanData);

                switch (serverSend.EnumServerSend)
                {
                    case EnumServerSend.OnlinePlayers:
                        players.Invoke(() => { players.Text = $"Игроков: {serverSend.ServerMessage} | 2"; });
                        break;
                    case EnumServerSend.Result:
                        this.Invoke(() =>
                        {
                            result.Text = serverSend.ServerMessage;
                            LockUnlock(true);
                        });
                        break;
                }
            }
        }

        private void OnHost(object sender, EventArgs e)
        {
            host.Enabled = false;
            logger.Visible = true;
            server = new Server();
            logger.Items.Add($"[{DateTime.UtcNow}] Server Starterd");

            Task.Run(() => { server.AcceptClients(logger); });
        }

        private void LockUnlock(bool Unlock = false)
        {
            rock.Enabled = Unlock;
            paper.Enabled = Unlock;
            scissors.Enabled = Unlock;
        }

        private void OnClose(object sender, FormClosingEventArgs e)
        {
            if (server is not null)
            {
                server.IsWhile = false;
                server.serverListener.Stop();
                server.serverListener.Dispose();
            }
        }
    }
}

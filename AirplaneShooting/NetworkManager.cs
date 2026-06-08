using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using AirplaneShooting.Entities;

namespace AirplaneShooting
{
    public class NetworkManager
    {
        private UdpClient udpClient;
        private bool isHost;
        private IPEndPoint remoteEP;
        private MainForm mainForm;

        public event Action<int, int> OnClientJoined;
        public event Action OnJoinAccepted;
        public event Action<byte[]> OnGameStateData;
        public event Action<byte> OnInputReceived;
        public event Action OnDisconnected;

        public bool IsConnected { get { return remoteEP != null; } }
        public bool IsHost { get { return isHost; } }

        public NetworkManager(MainForm form)
        {
            mainForm = form;
        }

        public void StartHost(int port)
        {
            isHost = true;
            udpClient = new UdpClient(port);
            BeginReceive();
        }

        public void StartClient(string hostIP, int port)
        {
            isHost = false;
            udpClient = new UdpClient();
            remoteEP = new IPEndPoint(IPAddress.Parse(hostIP), port);
            SendJoinReq();
            BeginReceive();
        }

        public void Stop()
        {
            if (udpClient != null)
            {
                try { udpClient.Close(); } catch { }
                udpClient = null;
            }
            remoteEP = null;
        }

        private void BeginReceive()
        {
            if (udpClient == null) return;
            try
            {
                udpClient.BeginReceive(OnReceive, null);
            }
            catch { }
        }

        private void OnReceive(IAsyncResult ar)
        {
            try
            {
                if (udpClient == null) return;
                IPEndPoint sender = new IPEndPoint(IPAddress.Any, 0);
                byte[] data = udpClient.EndReceive(ar, ref sender);

                if (isHost)
                    HandleHostReceive(data, sender);
                else
                    HandleClientReceive(data);

                BeginReceive();
            }
            catch
            {
                mainForm.BeginInvoke((Action)(() => OnDisconnected?.Invoke()));
            }
        }

        private void HandleHostReceive(byte[] data, IPEndPoint sender)
        {
            if (data.Length < 1) return;
            switch (data[0])
            {
                case 0x01:
                    remoteEP = sender;
                    SendJoinAccept();
                    mainForm.BeginInvoke((Action)(() => OnClientJoined?.Invoke(1, 3)));
                    break;
                case 0x04:
                    if (data.Length >= 3)
                        mainForm.BeginInvoke((Action)(() => OnInputReceived?.Invoke(data[2])));
                    break;
            }
        }

        private void HandleClientReceive(byte[] data)
        {
            if (data.Length < 1) return;
            switch (data[0])
            {
                case 0x02:
                    mainForm.BeginInvoke((Action)(() => OnJoinAccepted?.Invoke()));
                    break;
                case 0x03:
                    mainForm.BeginInvoke((Action)(() => OnGameStateData?.Invoke(data)));
                    break;
            }
        }

        private void SendJoinReq()
        {
            if (udpClient == null || remoteEP == null) return;
            try { udpClient.Send(new byte[] { 0x01 }, 1, remoteEP); } catch { }
        }

        private void SendJoinAccept()
        {
            if (udpClient == null || remoteEP == null) return;
            try
            {
                using (var ms = new MemoryStream())
                using (var w = new BinaryWriter(ms))
                {
                    w.Write((byte)0x02);
                    w.Write((byte)1);
                    w.Write(0);
                    w.Write((byte)3);
                    udpClient.Send(ms.ToArray(), (int)ms.Length, remoteEP);
                }
            }
            catch { }
        }

        public void SendGameState(byte[] data)
        {
            if (udpClient == null || remoteEP == null) return;
            try { udpClient.Send(data, data.Length, remoteEP); } catch { }
        }

        public void SendInput(byte keyFlags)
        {
            if (udpClient == null || remoteEP == null) return;
            try { udpClient.Send(new byte[] { 0x04, 1, keyFlags }, 3, remoteEP); } catch { }
        }

        public static byte SerializeInput(bool w, bool a, bool s, bool d, bool space)
        {
            byte flags = 0;
            if (w) flags |= 0x01;
            if (a) flags |= 0x02;
            if (s) flags |= 0x04;
            if (d) flags |= 0x08;
            if (space) flags |= 0x10;
            return flags;
        }

        public static byte[] SerializeGameState(GameState state)
        {
            using (var ms = new MemoryStream())
            using (var w = new BinaryWriter(ms))
            {
                w.Write((byte)0x03);

                int pc = state.Players.Count;
                w.Write((byte)pc);

                var host = pc > 0 ? state.Players[0] : new Player();
                var client = pc > 1 ? state.Players[1] : new Player();

                w.Write(host.Score);
                w.Write(client.Score);
                w.Write((byte)host.Lives);
                w.Write((byte)client.Lives);
                w.Write(host.IsAlive);
                w.Write(client.IsAlive);
                w.Write((double)host.X);
                w.Write((double)host.Y);
                w.Write((double)client.X);
                w.Write((double)client.Y);
                w.Write(state.IsGameOver);

                var enemies = state.Enemies.FindAll(e => e.State != EnemyState.Dead);
                w.Write((ushort)enemies.Count);
                foreach (var e in enemies)
                {
                    w.Write(e.EnemyID);
                    w.Write((byte)e.Type);
                    w.Write((byte)e.HP);
                    w.Write((byte)e.MaxHP);
                    w.Write((double)e.X);
                    w.Write((double)e.Y);
                    w.Write((byte)e.State);
                    w.Write(e.Speed);
                    w.Write(e.EnterTimer);
                    w.Write(e.ExplodeTimer);
                }

                var bullets = state.Bullets;
                w.Write((ushort)bullets.Count);
                foreach (var b in bullets)
                {
                    w.Write(b.BulletID);
                    w.Write((byte)b.Owner);
                    w.Write(b.OwnerID);
                    w.Write((double)b.X);
                    w.Write((double)b.Y);
                    w.Write(b.Speed);
                    w.Write(b.DirX);
                    w.Write(b.DirY);
                }

                return ms.ToArray();
            }
        }

        public static GameState DeserializeGameState(byte[] data)
        {
            var state = new GameState();
            using (var ms = new MemoryStream(data))
            using (var r = new BinaryReader(ms))
            {
                r.ReadByte();

                int pc = r.ReadByte();
                var host = new Player { PlayerID = 0 };
                var client = new Player { PlayerID = 1 };

                host.Score = r.ReadInt32();
                client.Score = r.ReadInt32();
                host.Lives = r.ReadByte();
                client.Lives = r.ReadByte();
                host.IsAlive = r.ReadBoolean();
                client.IsAlive = r.ReadBoolean();
                host.X = (float)r.ReadDouble();
                host.Y = (float)r.ReadDouble();
                client.X = (float)r.ReadDouble();
                client.Y = (float)r.ReadDouble();
                state.IsGameOver = r.ReadBoolean();

                state.Players.Add(host);
                if (pc > 1) state.Players.Add(client);

                state.HostScore = host.Score;
                state.ClientScore = client.Score;

                ushort ec = r.ReadUInt16();
                for (int i = 0; i < ec; i++)
                {
                    state.Enemies.Add(new Enemy
                    {
                        EnemyID = r.ReadInt32(),
                        Type = (EnemyType)r.ReadByte(),
                        HP = r.ReadByte(),
                        MaxHP = r.ReadByte(),
                        X = (float)r.ReadDouble(),
                        Y = (float)r.ReadDouble(),
                        State = (EnemyState)r.ReadByte(),
                        Speed = r.ReadSingle(),
                        EnterTimer = r.ReadSingle(),
                        ExplodeTimer = r.ReadSingle()
                    });
                }

                ushort bc = r.ReadUInt16();
                for (int i = 0; i < bc; i++)
                {
                    state.Bullets.Add(new Bullet
                    {
                        BulletID = r.ReadInt32(),
                        Owner = (BulletOwner)r.ReadByte(),
                        OwnerID = r.ReadInt32(),
                        X = (float)r.ReadDouble(),
                        Y = (float)r.ReadDouble(),
                        Speed = r.ReadSingle(),
                        DirX = r.ReadSingle(),
                        DirY = r.ReadSingle()
                    });
                }
            }
            return state;
        }
    }
}

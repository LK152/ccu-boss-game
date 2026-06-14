using System;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using Mirror;
using Mirror.Discovery;
using UnityEngine;

public struct RoomServerResponse : NetworkMessage
{
    public IPEndPoint EndPoint { get; set; }
    public Uri uri;
    public long serverId;
    public string roomName;
}

public class LanLobby : NetworkDiscoveryBase<ServerRequest, RoomServerResponse>
{
    public static LanLobby singleton { get; private set; }

    public string roomName;

    public event Action<RoomServerResponse> OnServerDiscovered;

    public override void Start()
    {
        base.Start();
        singleton = this;
    }

    protected override ServerRequest GetRequest() => new ServerRequest();

    protected override RoomServerResponse ProcessRequest(ServerRequest request, IPEndPoint endpoint)
    {
        Uri serverUri;
        try
        {
            serverUri = transport.ServerUri();
        }
        catch (Exception)
        {
            // Mono fails on non-ASCII hostnames; host is replaced in ProcessResponse anyway
            int port = transport is kcp2k.KcpTransport kcp ? kcp.Port : 7777;
            serverUri = new Uri($"kcp://0.0.0.0:{port}");
        }
        return new RoomServerResponse
        {
            serverId = ServerId,
            uri = serverUri,
            roomName = roomName
        };
    }

    protected override void ProcessResponse(RoomServerResponse response, IPEndPoint endpoint)
    {
        response.EndPoint = endpoint;
        UriBuilder realUri = new UriBuilder(response.uri)
        {
            Host = response.EndPoint.Address.ToString()
        };
        response.uri = realUri.Uri;
        OnServerDiscovered?.Invoke(response);
    }

    public void StartHosting() => AdvertiseServer();
    public void StartSearching() => StartDiscovery();
    public void StopSearching() => StopDiscovery();

    public void JoinServer(RoomServerResponse info)
    {
        StopDiscovery();
        ((NetworkCharacterSpawner)NetworkManager.singleton).StartClient(info.uri);
    }

    // Send one broadcast per active non-loopback interface so the correct adapter
    // always reaches the host regardless of the OS default route.
    public override void BroadcastDiscoveryRequest()
    {
        if (clientUdpClient == null) return;
        if (NetworkClient.isConnected) { StopDiscovery(); return; }

        using (NetworkWriterPooled writer = NetworkWriterPool.Get())
        {
            writer.WriteLong(secretHandshake);
            writer.Write(GetRequest());
            ArraySegment<byte> data = writer.ToArraySegment();

            foreach (NetworkInterface iface in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (iface.OperationalStatus != OperationalStatus.Up) continue;
                if (iface.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;

                foreach (UnicastIPAddressInformation addr in iface.GetIPProperties().UnicastAddresses)
                {
                    if (addr.Address.AddressFamily != AddressFamily.InterNetwork) continue;

                    byte[] ip   = addr.Address.GetAddressBytes();
                    byte[] mask = addr.IPv4Mask.GetAddressBytes();
                    byte[] bc   = new byte[4];
                    for (int i = 0; i < 4; i++) bc[i] = (byte)(ip[i] | ~mask[i]);
                    string broadcastStr = string.Join(".", bc);

                    try
                    {
                        var endpoint = new IPEndPoint(IPAddress.Parse(broadcastStr), serverBroadcastListenPort);
                        clientUdpClient.SendAsync(data.Array, data.Count, endpoint);
                    }
                    catch (Exception) { }
                }
            }
        }
    }
}

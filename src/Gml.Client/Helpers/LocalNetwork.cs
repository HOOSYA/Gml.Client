using System;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace Gml.Client.Helpers
{
    /// <summary>LAN addresses of this machine. The server uses them to tell accounts apart.</summary>
    public static class LocalNetwork
    {
        public static string GetLocalAddresses()
        {
            try
            {
                var addresses = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(i => i.OperationalStatus == OperationalStatus.Up &&
                                i.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                                i.NetworkInterfaceType != NetworkInterfaceType.Tunnel)
                    .Select(i => i.GetIPProperties())
                    // the adapter with a gateway is the real network, virtual switches have none
                    .OrderByDescending(p => p.GatewayAddresses.Count > 0)
                    .SelectMany(p => p.UnicastAddresses)
                    .Select(a => a.Address)
                    .Where(a => a.AddressFamily == AddressFamily.InterNetwork)
                    .Select(a => a.ToString())
                    .Where(a => !a.StartsWith("127.") && !a.StartsWith("169.254."))
                    .Distinct()
                    .Take(4);

                return string.Join(",", addresses);
            }
            catch (Exception)
            {
                // the address is optional, sign in must work without it
                return string.Empty;
            }
        }
    }
}

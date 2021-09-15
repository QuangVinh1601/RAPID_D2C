using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Web;

namespace RAPID_Angular.Helper
{
    public partial class IPAddressHelper
    {

        static public bool CheckIPLocalHost(string host) 
        {
            bool ret = false;

            try {

                if (!string.IsNullOrEmpty(host)) {

                    string[] str = host.Split(':');  // if Hostname + portname
                    if (str.Count() > 0) {

                        IPAddress[] ip_host = Dns.GetHostAddresses(str[0]);
                        if (ip_host != null) {

                            // Check LocalHost IP Address
                            ret = ip_host.Any(c => c.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork && c.ToString() == "127.0.0.1") |
                                  ip_host.Any(c => c.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6 && c.ToString() == "::1");
                        }
                    }
                }

            }
            catch (Exception ex) {
                Debug.WriteLine("CheckIPLocalHost:" + ex.Message);
                ret = false;
            }

            //    ret = false;

            return ret;
        }


        // Check IP Address is either localhost or web server.
        static public bool CheckIPAddress(string host)
        {
            bool ret = false;

            try {

                if (!string.IsNullOrEmpty(host)) {

                    string[] str = host.Split(':');  // if Hostname + portname
                    if (str.Count() > 0) {

                        IPAddress[] ip_host = Dns.GetHostAddresses(str[0]);
                        if (ip_host != null) {

                            // Check LocalHost IP Address
                            ret = ip_host.Any(c => c.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork && c.ToString() == "127.0.0.1") |
                                  ip_host.Any(c => c.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6 && c.ToString() == "::1");
                            if (!ret) {

                                // Check IP Address with Server
                                string server_hostname = Dns.GetHostName();
                                var ip_server = Dns.GetHostAddresses(server_hostname);
                                if (ip_server != null) {
                                    ret = ip_server.Any(c => ip_host.Contains(c));
                                }
                            }
                        }
                    }
                }

            }
            catch (Exception ex) {
                Debug.WriteLine("CheckIPAddress:" + ex.Message);
                ret = false;
            }

        //    ret = false;

            return ret;
        }

    }
}
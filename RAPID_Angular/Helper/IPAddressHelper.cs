using RAPID_Angular.Controllers;
using System;
using System.Collections.Generic;
using System.Configuration;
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
        // 2.2.2.0 (2022-5-14)   Add method_name for debug
        // 2.2.2.0 (2022-5-14)   Add WhiteList for CheckIPAddress 
        static public bool CheckIPAddress(string host, string method_name = "")
        {

            bool ret = false;

            string check_ip_address_skip = ConfigurationManager.AppSettings["check_ip_address_skip"];
            if (check_ip_address_skip == "1") {
                ret = true;         
            } else {
                try {

                    if (!string.IsNullOrEmpty(host)) {

                        // Check IPAddress 
                        string[] str = host.Split(':');  // if Hostname + portname
                        if (str.Count() > 0) {

                            // Check IPAddress from WhiteList
                            if (!ret) {
                                string check_ip_address_whitelist = ConfigurationManager.AppSettings["check_ip_address_whitelist"];
                                if (!string.IsNullOrEmpty(check_ip_address_whitelist)) {
                                    string[] whitelist = check_ip_address_whitelist.Split(';');
                                    if (whitelist.Length > 0) {
                                        ret = whitelist.Any(c => str[0].Contains(c));
                                    }
                                }
                            }

                            if (!ret) {
                                IPAddress[] ip_host = Dns.GetHostAddresses(str[0]);
                                if (ip_host != null) {
                                    // Check LocalHost IP Address
                                    if (!ret) {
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

                    }

                }
                catch (Exception ex) {

                    if (string.IsNullOrEmpty(method_name)) {
                        method_name = RapidBaseController.GetMethodName();
                    }
                    Debug.WriteLine("CheckIPAddress: {0}; Method: {1}; Host: {2}", ex.Message, method_name, !string.IsNullOrEmpty(host) ? host : "");
                    ret = false;
                }

                // ------------------------------------------------------------------------------------------------------------
                // 2.2.2.0 (2022-5-14)
                // For Debug Purpose
                if (!ret) {

                    if (string.IsNullOrEmpty(method_name)) {
                        method_name = RapidBaseController.GetMethodName();
                    }

                    string desc = string.Format("Method: {0}, Host: {1}", method_name, !string.IsNullOrEmpty(host) ? host : "");
                    LogFile.WriteSearchQuery(null, null, "CheckIPAddress", desc);
                }

            }




            return ret;
        }

    }
}
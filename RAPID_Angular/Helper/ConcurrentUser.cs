using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Diagnostics;

namespace RAPID_Angular.Helper
{
    public class ConcurrentUsersCache
    {
        private readonly object padlock = new object();
        private readonly Dictionary<string, ConcurrentUser> cache = new Dictionary<string, ConcurrentUser>();
        private DateTime lastCleanedAt;

        public int ActivePeriodInMinutes { get; } = Convert.ToInt32(FormsAuthentication.Timeout.TotalMinutes);
        private const int MinutesBetweenCacheClean = 10;

        public List<ConcurrentUser> GetActiveUsers()
        {
            CleanCache();

            var result = new List<ConcurrentUser>();
            lock (padlock) {
                result.AddRange(cache.Select(c => c.Value));
            }
            return result;
        }

        // 2.2.0.0 (2021-11-1)    Bugfix
        private void CleanCache()
        {
            lastCleanedAt = DateTime.Now;
            var cutoffTime = DateTime.Now - TimeSpan.FromMinutes(ActivePeriodInMinutes);
            lock (padlock) {
                var sessionIds = cache.Where(c => c.Value.LastActive < cutoffTime && c.Value.IsLogOut).Select(au => au.Key).ToList();
                foreach (var sessionId in sessionIds) {
                    cache.Remove(sessionId);
                }
            }
        }

        public void Remove(string session_id)
        {
            lock (padlock) {
                Debug.WriteLine("++++Remove: {0}; {1}" , session_id, DateTime.Now);
                var users = cache.Where(c => c.Value.SessionId == session_id).Select(au => au.Value).ToList();
                foreach(var user in users) {
                    user.IsLogOut = true;
                }
            }
            
        }

        public void AddOrUpdate(string session_id, string user_name)
        {
            lock (padlock) {
                DateTime t = DateTime.Now;
                Debug.WriteLine("++++AddOrUpdate: {0}; {1}" , session_id, t);
                cache[session_id] = new ConcurrentUser {
                    SessionId = session_id,
                    UserName = user_name,
                    LastActive = t 
                };
            }

            if (IsTimeForCacheCleaup()) {
                CleanCache();
            }
        }

        private bool IsTimeForCacheCleaup()
        {
            return lastCleanedAt < DateTime.Now - TimeSpan.FromMinutes(MinutesBetweenCacheClean);
        }
    }

    public class ConcurrentUser
    {
        public string UserName { get; set; }

        public string SessionId { get; set; }

        public DateTime LastActive { get; set; }

        public bool IsLogOut { get; set; } = false;
    }
}
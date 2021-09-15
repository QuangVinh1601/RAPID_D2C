using RAPID_Angular.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Models
{
    public class Paging
    {
        public int count { get; set; }
        public int page_size { get; set; } = 0;
        public int curr_page { get; set; } = 0;
        public int total_page { get; set; } = 0;
        public int item_start { get; set; } = 0;
        public int item_end { get; set; } = 0;

        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        static public Paging Calc(int page_num, int count)
        {
            var pg = new Paging() { count = count, curr_page = page_num};
            if (page_num > 0) {
                RapidSession rs = SessionManager.Get<RapidSession>("rapid_session");
                pg.page_size = (rs != null) ? rs.PAGESIZE : 50;
                if (count > 0) {
                    pg.total_page = count / pg.page_size;
                    if ((count % pg.page_size) != 0) {
                        pg.total_page = pg.total_page + 1;
                    }
                    pg.item_start = pg.page_size * (pg.curr_page - 1) + 1;
                    pg.item_end = pg.page_size * pg.curr_page;
                    if (pg.item_end > pg.count) {
                        pg.item_end = pg.count;
                    }

                    // Check if pg.curr_page > pg.total_page
                    if (pg.curr_page > pg.total_page) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
                }
                else {
                    pg.curr_page = 0;           // 
                }
            }
            return pg;
        }
    }
}
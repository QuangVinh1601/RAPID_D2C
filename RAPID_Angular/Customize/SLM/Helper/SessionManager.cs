using RAPID_Angular.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Helper
{
    #region "SessionManager"
    public partial class SessionManager
    {
        partial void Customize_LoadSession(ref RapidSession rs)
        {
            try {
                if (rs != null) {
                    if (rs._UserId.HasValue) {
                        var db_r = new RL2_Entities();
                        int user_id = rs._UserId.Value;
                        var rec = db_r.Scr_User_PaymentVoucher_CA.Where(c => c.UserId == user_id).FirstOrDefault();
                        if (rec != null) {
                            rs._PV_Creator = ((rec.Creation_CONV.HasValue) ? rec.Creation_CONV.Value : false) | ((rec.Creation_TAK.HasValue) ? rec.Creation_TAK.Value : false);
                            rs._PV_Approval = ((rec.Approval_CONV.HasValue) ? rec.Approval_CONV.Value : false) | ((rec.Approval_TAK.HasValue) ? rec.Approval_TAK.Value : false);
                        }
                    }
                }
            }
            catch (Exception ex) {
                //Debug.WriteLine("SessionManager::Customize_LoadSession " + ex.Message);
            }
        }

        static partial void Customize_CheckPermission(string form_name, CRUD crud, ref bool ret)
        {
            // Customization for SLM ?
            if (form_name == Permission.PaymentVoucher_Creator || form_name == Permission.PaymentVoucher_Approver) {
                ret = GetPVPermission(form_name);
            }
        }

        static partial void Customize_LoadLOVPermission(string form_name, ref LOV_EditFormPermission perm)
        {
            // Customization for SLM ??
            if (form_name == Permission.PaymentVoucher_Creator || form_name == Permission.PaymentVoucher_Approver) {
                bool pv_perm = GetPVPermission(form_name);
                perm = new LOV_EditFormPermission
                {
                    Add = false,
                    View = pv_perm,
                    Edit = pv_perm,
                    Delete = false
                };
            }
        }

        public static bool GetPVPermission(string form_name)
        {
            bool ret = false;
            var rs = Get<RapidSession>("rapid_session");
            if (rs != null) {
                if (form_name == Permission.PaymentVoucher_Creator) {
                    if (rs._PV_Creator.HasValue)
                        ret = rs._PV_Creator.Value;
                }
                else if (form_name == Permission.PaymentVoucher_Approver) {
                    if (rs._PV_Approval.HasValue)
                        ret = rs._PV_Approval.Value;
                }
            }
            return ret;
        }
    }
    #endregion
}
using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular.Controllers
{
    public partial class UserSetupController
    {
        #region"LoadDgcInfo"
        partial void Customize_LoadDgcInfo(ref List<dgcInfo> dgci)
        {
            // 1.4.1.318 (2016-11-23)
            if (dgci != null) {

                var dept = dgci.Where(c => c.binding == "Department").FirstOrDefault();
                int? dept_order = dept.order;

                var func = dgci.Where(c => c.binding == "Function").FirstOrDefault();
                func.header = Resource.dgc_Company;
                int? func_order = func.order;

                dept.order = func_order;
                func.order = dept_order;

            }
        }
        #endregion

        partial void Customize_LoadConfig_Children(ref object children)
        {
            // SLM Customization
            var partial_voucher_conv = new
            {
                dgc = UserPaymentVoucherController.LoadDgcInfo(false),
                cxtMnu = UserPaymentVoucherController.LoadCxtMenu(),
                perm = SessionManager.LoadPermission(Permission.UserSetup, "UserSetup: PaymentVoucherDataGrid: CONV")
            };

            var partial_voucher_tak = new
            {
                dgc = UserPaymentVoucherController.LoadDgcInfo(true),
                cxtMnu = UserPaymentVoucherController.LoadCxtMenu(),
                perm = SessionManager.LoadPermission(Permission.UserSetup, "UserSetup: PaymentVoucherDataGrid: TAK")
            };

            var children_slm = new
            {
                // SLM
                partial_voucher_conv = partial_voucher_conv,
                partial_voucher_tak = partial_voucher_tak

            };


            children = TypeMerger.Merger.Merge(children, children_slm);

        }

    }
}
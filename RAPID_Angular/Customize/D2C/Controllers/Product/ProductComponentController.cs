using RAPID_Angular.Helper;
using RAPID_Angular.Models;
using RAPID_Angular.Resources;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace RAPID_Angular.Controllers
{
    [Permission(form_name = Permission.Product, form_name2 = Permission.Product_BenefitLevel)]
    public partial class ProductComponentController : RapidBaseController
    {
        // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
        #region "GetData"
        [ValidateFormToken]
        public ActionResult GetData(int? productId)
        {
            try {
                if (!productId.HasValue || productId.Value < 0) throw new ArgumentOutOfRangeException();  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR

                var db = new RL2_Entities();
                ObjectContext objContext = ((IObjectContextAdapter)db).ObjectContext;
                ObjectQuery<Scr_Product_ProductComponent> query = new ObjectQuery<Scr_Product_ProductComponent>("RL2_Entities.Scr_Product_ProductComponent", objContext);
                IOrderedQueryable<Scr_Product_ProductComponent> ioq = query.Where(c => c.ProductId == productId)
                                                                            .OrderBy(c => c.BenefitLevel)
                                                                            .ThenBy(c => c.InsuredType)
                                                                            .ThenBy(c => c.PaymentFrequency)
                                                                            .ThenBy(c => c.ComponentName);
                return GetQuerySubData(ioq);
            }
            catch (Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);  // 2.1.5.0 (2021-8-25)  Fix Pen Test: APPLICATION ERROR
            }
            
        }
        #endregion


        #region"LoadDgcInfo"
        static public List<dgcInfo> LoadDgcInfo()
        {

            // Default Order
            List<dgcInfo> dgci = new List<dgcInfo> {

                new dgcInfo { order=1, header=Resource.dgc_BenefitLevel, binding="BenefitLevel", width="150", readOnly="true" },
                new dgcInfo { order=2, header=Resource.dgc_InsuredType, binding="InsuredType", width="150", readOnly="true" },
                new dgcInfo { order=3, header=Resource.dgc_PaymentFrequency, binding="PaymentFrequency", width="150", readOnly="true" },
                new dgcInfo { order=4, header=Resource.dgc_ComponentName, binding="ComponentName", width="150", readOnly="true" },
                new dgcInfo { order=5, header=Resource.dgc_ComponentShortName, binding="ComponentShortName", width="150", readOnly="true" },
                new dgcInfo { order=6, header=Resource.dgc_FaceAmount, binding="FaceAmount", width="150", readOnly="true", datatype="Number", format="n2" },
                new dgcInfo { order=7, header=Resource.dgc_ComponentPremium, binding="ComponentPremium", width="150", readOnly="true", datatype="Number", format="n2" },
                new dgcInfo { order=8, header=Resource.dgc_ValueOfNewBusiness, binding="ValueOfNewBusiness", width="150", readOnly="true", datatype="Number", format="n2" },
                new dgcInfo { order=9, header=Resource.dgc_AgeFrom, binding="AgeFrom", width="150", readOnly="true" },
                new dgcInfo { order=10, header=Resource.dgc_AgeTo, binding="AgeTo", width="150", readOnly="true" },
                new dgcInfo { order=11, header=Resource.dgc_ComponentNameFamilia, binding="ComponentNameFamilia", width="150", readOnly="true" },
                new dgcInfo { order=12, header=Resource.dgc_ComponentShortNameFamilia, binding="ComponentShortNameFamilia", width="150", readOnly="true" },
                new dgcInfo { order=13, header=Resource.dgc_ProfitCenterCode, binding="ProfitCenterCode", width="150", readOnly="true" },
                new dgcInfo { order=14, header=Resource.dgc_PLOB, binding="PLOB", width="150", readOnly="true" },

            };


            // Revise Order and Width based on UserProfile
            string edit_form = "Product_Component";
            SetDgcOrder_Width(ref dgci, edit_form);


            // Send Result
            return dgci.OrderBy(c => c.order).ToList();
        }






        #endregion
    }
}
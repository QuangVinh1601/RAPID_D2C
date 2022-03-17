using RAPID_Angular.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RAPID_Angular
{
    public partial class PermissionConfig
    {
        static partial void Customize_LoadData(List<PermissionData> data)
        {
            if (data != null) {
                var data1 = new List<PermissionData> {

                    // Contact
                    new PermissionData( Permission.Contact_Address, "loadautocompleteaddress4", CRUD.Update ),
                    new PermissionData( Permission.Contact_Address, "loadautocompletepostcode", CRUD.Update ),
                    new PermissionData( Permission.Contact_Address, "validate_postalcode_eii", CRUD.Update ),

                    // SFU
                    new PermissionData( Permission.SalesFileUpload, "loadautocompleteaddress4", CRUD.Update ),
                    new PermissionData( Permission.SalesFileUpload, "loadautocompletepostcode", CRUD.Update ),
                };
                data.AddRange(data1);
            }
        }
    }
}
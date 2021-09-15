// For SLM Version, not devired from appCtrlClaimPayment
app.controller('appCtrlClaimPayment_SLM', ['$timeout', '$filter', '$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($timeout, $filter, $controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubDataGrid', { $scope: $scope });

        $scope.cvPayment = [];
        $scope.clm_pymt = {};


        $scope.dgSetup = {
            height: "175px",
            selMode: "Row"
        };

        // Edit Form Button. Always Enable.
        $scope.isEnabled = {
            confirm: true,
            cancel: true
        };

        // Search Contact 
        //$scope.SearchContact.control_name = "payment";    // No need to "SearchContact."
        $scope.nric = null;

        // Create ePayment record
        $scope.epayment = {};

        $scope.parent = $scope.$parent.$parent.$parent;     // navCtrl

        // Context Menu
        $scope.cxtMnu = $scope.partial_pay.cxtMnu;       //  Context Menu

        $scope.dgCtrlName = "dgPayment";                 //  Refer to ctrlName of gridWrapper 
        $scope.editFormName = "edit_payment";              //  Refer to Edit Form Name

        // ----------------------------------------------------------------------------------------------------------------------
        // Get Data
        $scope.eventGetData = "claimpayment:getdata";
        $scope.urlGetData = "ClaimPayment/GetData";
        $scope.cvItemsName = "cvPayment";

        // Add New 
        $scope.eventRequestAddNew = "claimpayment:request_addnew";
        $scope.titleAddNew = "msg_title_Insert_ClaimPayment";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";

        $scope.urlValidateAddNew = "ClaimPayment/ValidateAddNew";
        $scope.urlAddNew = "ClaimPayment/AddNew";

        // ----------------------------------------------------------------------------------------------------------------------
        $scope.master_index_key = "ClaimId";
        $scope.index_key = "id";

        $scope.mvcController = "ClaimPayment";

        // -------------------------------------------------------------------------------------------------------
        $scope.SubSelected = {};            // Seleted Item from Sub datagrid

        // -----------------------------------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();

        // ------------------------------------------------------------------------------------------------------------------------
        $scope.isApproval = function () {
            var ret = false;
            if ($scope.Selected) {
                ret = ($scope.Selected.AssessmentStatus_Key == "IDX_CLAIMASSESSMENTSTATUS_APPROVED");
            }
            return ret;
        };

        // ------------------------------------------------------------------------------------------------------------------------
        $scope.isTotalFundEqual = function () {
            var ret = true;
            if ($scope.SubSelected) {
                //var total_fund = +($scope.ClaimAssessment.Total_Fund).toFixed(2);
                //var final_amount_payable = +($scope.ClaimAssessment.FinalAmountPayable).toFixed(2);

                var total_fund = $scope.SubSelected.Total_Fund;
                var amount = $scope.SubSelected.Amount;
                ret = (total_fund == amount);
            }
            return ret;
        };

        $scope.onFundValueChanged = function () {
            if ($scope.SubSelected) {
                var rec = $scope.SubSelected;

                // Prevent from non-numeric values
                if (isNaN(rec.Tabarru_Fund))
                    rec.Tabarru_Fund = 0.0;
                if (isNaN(rec.PA_Fund))
                    rec.PA_Fund = 0.0;
                if (isNaN(rec.ShareHolder_Fund))
                    rec.ShareHolder_Fund = 0.0;

                // Total Fund
                rec.Total_Fund = +(rec.Tabarru_Fund + rec.PA_Fund + rec.ShareHolder_Fund).toFixed(2);

            }
        }

        // ------------------------------------------------------------------------------------------------------------------------
        $scope.isOFSPaymentMethod = function (v, k) {
            var ret = false;
            if (v && k) {
                if (k == GetOFSPaymentMethod_Key(v))
                    return true;
            }
            return ret;
        };

        function GetOFSPaymentMethod_Key(value) {
            var key = null;
            if (value && $scope.lov_ofspaymentmethod) {
                var lst = $filter('filter')($scope.lov_ofspaymentmethod, { value: value }, true);
                if (lst.length > 0)
                    key = lst[0].key;
            }
            return key;
        };

        // ------------------------------------------------------------------------------------------------------------------------
        // Get Data
        $scope.getData_Clean = function () {
            $scope.cvPayment = [];
            $scope.clm_pymt = {};
            $scope.lov_alt_accnt = [];
        };

        $scope.callback_GetData = function (response, option) {
            // Fetch Data to related CollectionView
            var data = _service.parseDateFormat(response.data);
            $scope.cvPayment = new wijmo.collections.CollectionView(data.data);
            $scope.clm_pymt = data.clm_pymt;
            $scope.lov_alt_accnt = data.lov_alt_accnt;

            //// Highlight back to previous item in the datagrid.
            //if (option != undefined) {
            //    if (option !== null && $scope.dgCtrlName !== null && $scope.cvItemsName !== null) {
            //        _service.selectGridRecordByIdx($scope[$scope.dgCtrlName], $scope[$scope.cvItemsName], option);
            //    }
            //}
        };

        //-------------------------------------------------------------------------------------------------------------------------
        // ItemFormatter
        $scope.dgItemFormatter = function (panel, r, c, cell) {
            if (panel.cellType == wijmo.grid.CellType.Cell) {
                var col = panel.columns[c];
                var path = col._binding._path;
                var fld = ["PV_Status"];
                if (_service.contains(fld, path)) {
                    $(cell).addClass("grid-col-blue-text");
                } 
            }
        };

        // --------------------------------------------------------------------------------------------------------------------------
        // Contact Selected

        $scope.onContactSelected = function (contact) {
            if ($scope.SearchContact.option === "cheque") {
                $scope.onContactSelected_Cheque(contact);
            } else if ($scope.SearchContact.option === "epayment") {
                $scope.onContactSelected_ePayment(contact);
            }
        };

        $scope.onContactSelected_Cheque = function (contact) {
            if (contact) {
                $scope.SubSelected.OFS_ChequeContactId = contact.ContactId;            // Save ContactId from Cheque Payee
                $scope.SubSelected.AccountHolder = contact.WholeName;
                $scope.SubSelected.AccountHolderId = contact.IntegrationId;

                // Remind if Address is empty for selected Contact
                if (_service.isNullOrWhitespace(contact.Address1) &&
                    _service.isNullOrWhitespace(contact.Address2) &&
                    _service.isNullOrWhitespace(contact.Address3) &&
                    _service.isNullOrWhitespace(contact.Address4)) {
                    var content = 'msg_msg_Contact_AddressBlank|' + contact.WholeName + '|' + contact.ContactId;
                    var data = {
                        convert: true,
                        icon: 'info',
                        title: 'msg_title_Insert_ChequePayee',
                        content: content,
                        button1: 'btn_OK'
                    };
                    _service.promptMessageBox(data);
                }

            }
        };

        $scope.onContactSelected_ePayment = function (contact) {
            if (contact) {
                $scope.epayment.ContactId = contact.ContactId;
                $scope.epayment.AccountHolder = contact.WholeName;
                $scope.epayment.AccountHolderId = contact.IntegrationId;
                $scope.epayment.Address1 = contact.Address1;
                $scope.epayment.Address2 = contact.Address2;
                $scope.epayment.Address3 = contact.Address3;
                $scope.epayment.Address4 = contact.Address4;
                $scope.epayment.PostCode = contact.PostCode;
                $scope.epayment.State = contact.State;
                $scope.epayment.Country = contact.Country;
                $scope.epayment.EmailAddress = contact.EmailAddress;
                $scope.epayment.CellPhoneNo = contact.CellPhoneNo;
                $scope.epayment.WorkPhoneNo = contact.WorkPhoneNo;
                $scope.epayment.HomePhoneNo = contact.HomePhoneNo;

                // Remind if Address is empty for selected Contact
                if (_service.isNullOrWhitespace(contact.Address1) &&
                    _service.isNullOrWhitespace(contact.Address2) &&
                    _service.isNullOrWhitespace(contact.Address3) &&
                    _service.isNullOrWhitespace(contact.Address4)) {
                    var content = 'msg_msg_Contact_AddressBlank|' + contact.WholeName + '|' + contact.ContactId;
                    var data = {
                        convert: true,
                        icon: 'info',
                        title: 'msg_title_Insert_ePaymentAccount',
                        content: content,
                        button1: 'btn_OK'
                    };
                    _service.promptMessageBox(data);
                }
            }
        };

        // -------------------------------------------------------------------------------------------------------------------------
        // Hide all popup boxes
        $scope.hidePopupControls = function () {

            // Hide Contact Search Box
            if ($scope.SearchContact.epayment) {
                $scope.SearchContact.epayment.hide();
            }

            if ($scope.SearchContact.cheque) {
                $scope.SearchContact.cheque.hide();
            }
         
        };


        // -------------------------------------------------------------------------------------------------------------------------
        // Context Menu
        $scope.menuItemFormatter = function (row) {
            var items = _service.cxtMenuItemFormatter($scope.cxtMnu, row);

            // Check selected Transaction whenever can submit CNR
            // e.g. CHEQUE, PV Status = Paid, and not CNR before.  
            if (row > -1) {
                var cv = $scope[$scope.cvItemsName];
                var rec = cv.items[row];
                var header = null;
                if ((rec.cnr_id == null) &&
                    (rec.OFS_PaymentMethod_lk === "IDX_OFSPAYMENTMETHOD_CHEQUE") &&
                    (rec.PV_Status_lk === "IDX_PAYMENTVOUCHERSTATUS_PAID")) {

                    // append Seperator
                    header = _enum.cxtMenuHeader.seperator;
                    items.push({ header: header });

                    // append CNR Submission Menu item
                    var cnr_submission = _service.loadResourceString("popup_menuCNRSubmission");

                    if ($scope.partial_pay.perm.c == true) {
                        header = _service.stringFormat(_enum.cxtMenuHeader.enable_item, cnr_submission);
                        items.push({ header: header, action: "cnr", row: row });
                    } else {
                        header = _service.stringFormat(_enum.cxtMenuHeader.disable_item, cnr_submission);
                        items.push({ header: header });
                    }
                }
            }

            return items;
        };

        $scope.onClickContextMenu = function (s, e) {
            var action = s.selectedItem.action;
            var row = s.selectedItem.row;
            switch (action) {
                case "addnew":
                    $scope.onClickAddNew();
                    break;
                case "edit":
                    $scope.onClickUpdate(row);
                    break;
                case "cnr":                 // SLM OFS CNR
                    $scope.onClickCNR(row);
                    break;
            }
        };

        // -------------------------------------------------------------------------------------------------------------------------
        // CNR
        $scope.isCNR = false;

        $scope.onClickCNR = function (row) {
            if (row > -1) {
               var cv = $scope[$scope.cvItemsName];
               var rec = cv.items[row];                 
               $http({
                   method: 'POST',
                   url: 'ClaimPayment/Validate_PV_Creation',
                   headers: $scope.tokenHeader,
                   data: { rec: rec }
               }).then(function (response) {
                   var data = response.data;
                   if (!data.isOK) {
                       _service.promptMessageBox(data);
                   } else {
                       $scope.doRequestCNR(rec);
                   }
               }, function (response) {

               });
            }
        };

        $scope.doRequestCNR = function (e) {
            var data = {
                convert: true,
                clickAction1: "claimpayment:request_cnr",
                clickOption1: e,
                icon: 'warning',
                title: 'msg_title_CNR',
                content: 'msg_msg_ConfirmCNR',
                button1: 'btn_Yes',
                button2: 'btn_No',
                style_btn1: '',
                style_btn2: ''
            };
            _service.promptMessageBox(data);
        };

        $scope.$on('claimpayment:request_cnr', function (s, e) {
            $http({
                method: 'POST',
                url: 'ClaimPayment/CNRRecord',
                headers: $scope.tokenHeader,
                data: { cnr: e }
            }).then(function (response) {
                $scope.operMode = _enum.CRUD.Create;
                data = _service.parseDateFormat(response.data);
                if (!data.isOK) {
                    _service.promptMessageBox(data);
                } else {
                    $scope.operMode = _enum.CRUD.Create;
                    $scope.isCNR = true;
                    $scope.SubSelected = data.data;
                    $scope.clm_pymt = data.clm_pymt;
                    $scope.nric = data.nric;

                    _service.showPopup($scope[$scope.editFormName]);
                }
            }, function (response) {

            });
        });




        // ---------------------------------------------------------------------------------------------------------
        // Add New
        $scope.doRequestAddNew = function (e) {
            // Load New Record with default value
            var params = {};
            params[$scope.master_index_key] = $scope.Selected[$scope.master_index_key];

            $scope.isCNR = false;

         //   $scope.lov_alt_accnt = [];

            _service.ajax('GET', $scope.url.appPath, $scope.mvcController, "NewRecord", $scope.tokenHeader, params).then(function (data) {
                if (data) {
                    $scope.operMode = _enum.CRUD.Create;
                    data = _service.parseDateFormat(data);
                    $scope.SubSelected = data.data;
                    $scope.nric = data.nric;
                  //  $scope.lov_alt_accnt = data.lov_alt_accnt;
                   _service.showPopup($scope[$scope.editFormName]);


                   // If No ePayment Account Setup
                   $timeout(function () {
                       // And non-CNR case ?
                       if ($scope.lov_alt_accnt.length == 0) {

                           $scope.$emit("messageBox:show",
                          {
                              clickAction1: 'claimpayment:add_epayment_account',
                              clickOption1: null,
                              clickAction2: 'claimpayment:use_cheque',
                              clickOption2: null,
                              convert: true,
                              icon: 'info',
                              title: 'msg_title_Insert_ClaimPayment',
                              content: 'msg_msg_ClaimPayment_OFS_No_ePaymentAccount',
                              button1: 'btn_Yes',
                              button2: 'btn_No',
                              style_btn1: '',
                              style_btn2: ''
                          });

                       }
                   }, 1000);

                   

                }
            });
        };

        $scope.confirmAddNew = function () {
            Validate($scope.urlValidateAddNew, $scope.urlAddNew);
        };

        

        // ---------------------------------------------------------------------------------------------------------
        // Common Private fuction

        // Validate
        function Validate(urlValidate, urlSave) {
            $scope.isRunning = true;
            $http({
                method: 'POST',
                url: urlValidate,
                headers: $scope.tokenHeader,
                data: { rec1: $scope.SubSelected, rec2: $scope.clm_pymt}
            }).then(function (response) {
                CallBack_Validate(response.data, urlSave);
                $scope.isRunning = false;
            }, function (response) {

            });
        }

        function CallBack_Validate(data, urlSave) {
            if (!data.isOK) {
                _service.promptMessageBox(data);
            } else {
                Save(urlSave);
            }
        }

        // Save
        function Save(urlSave) {
            $scope.isRunning = true;
            $http({
                method: 'POST',
                url: urlSave,
                headers: $scope.tokenHeader,
                data: { rec1: $scope.SubSelected, rec2: $scope.clm_pymt }
            }).then(function (response) {
                $scope.isRunning = false;
                $scope.callback_Action(response.data);      // Generic CallBack Handle
            }, function (response) {

            });
        }


        // --------------------------------------------------------------------------------------------------------------------------
        // Invoke ePayment Account Create Modal Form
        $scope.$on('claimpayment:add_epayment_account', function (s, e) {
            $scope.create_epayment();
        });

        $scope.create_epayment = function () {
            var params = {};
            params[$scope.master_index_key] = $scope.Selected[$scope.master_index_key];

            $scope.epayment = {};

            _service.ajax('GET', $scope.url.appPath, $scope.mvcController, "NewRecord_ePayment", $scope.tokenHeader, params).then(function (data) {
                if (data) {
                    $scope.epayment = _service.parseDateFormat(data);
                    _service.showPopup($scope.edit_create_epayment);
                }
            });
        };

        $scope.onClickCancel_epayment = function (s, e) {
            _service.hidePopup($scope.edit_create_epayment);
        };

        $scope.onClickConfirm_epayment = function (s, e) {
            ValidateAddNew_ePayment();
        };

        function ValidateAddNew_ePayment()
        {
            // Validate new ePayment account
            $scope.isRunning = true;
            $http({
                method: 'POST',
                url: "ClaimPayment/ValidateAddNew_ePayment",
                headers: $scope.tokenHeader,
                data: { rec1: $scope.epayment, rec2: null }
            }).then(function (response) {
                var data = response.data;
                if (!data.isOK) {
                    _service.promptMessageBox(data);
                } else {
                    // Save add new ePayment account
                    SaveAddNew_ePayment();
                }
                $scope.isRunning = false;
            }, function (response) {

            });

        };
        
        function SaveAddNew_ePayment()
        {
            // Save new ePayment Account
            $scope.isRunning = true;
            $http({
                method: 'POST',
                url: "ClaimPayment/AddNew_ePayment",
                headers: $scope.tokenHeader,
                data: { rec1: $scope.epayment, rec2: null }
            }).then(function (response) {
                var data = response.data;
                if (!data.isOK) {
                    _service.promptMessageBox(data);
                } else {
                    // Refresh ePayment Account listing and pick default one
                    if (data.lov_alt_accnt) {
                        $scope.lov_alt_accnt = data.lov_alt_accnt;
                        if ($scope.SubSelected && $scope.lov_alt_accnt) {
                            var lst = $filter('filter')($scope.lov_alt_accnt, { isdefault: true }, true);
                            if (lst.length > 0)
                                $scope.SubSelected.PolicyAltAccountId = lst[0].id;
                        }
                    }
                }
                _service.hidePopup($scope.edit_create_epayment);
                $scope.isRunning = false;
            }, function (response) {

            });

        }

        // ----------------------------------------------------------------------------------------------------------------------------
        // Create Claim Payment paid by CHEQUE
        $scope.$on('claimpayment:use_cheque', function (s, e) {
            if ($scope.SubSelected && $scope.lov_ofspaymentmethod) {
                var lst = $filter('filter')($scope.lov_ofspaymentmethod, { key: "IDX_OFSPAYMENTMETHOD_CHEQUE" }, true);
                if (lst.length > 0)
                    $scope.SubSelected.OFS_PaymentMethod = lst[0].value;
            }
        });

        // ------------------------------------------------------------------------------------------------
        // OFS Payment Method
        $scope.onOFSPaymentMethodChanged = function (payment_method) {
            if ($scope.isOFSPaymentMethod(payment_method, 'IDX_OFSPAYMENTMETHOD_CHEQUE')) {
                ResetAccountHolder();
            }
        };

        function ResetAccountHolder() {
            if ($scope.SubSelected) {
                $scope.SubSelected.OFS_ChequeContactId = null;
                $scope.SubSelected.AccountHolder = null;
                $scope.SubSelected.AccountHolderId = null;
            }
        }

        // ---------------------------------------------------------------------------------------------------------------
        // Get ePayment Account by OFS_PolicyAltAccountId
        $scope.ePaymentAccount = function (id) {
            var ret = "";
            if (id && $scope.lov_alt_accnt) {
                var lst = $filter('filter')($scope.lov_alt_accnt, { id: id }, true);
                if (lst.length > 0) {
                    ret = lst[0].value;
                }
            }
            return ret;
        };

    }]);
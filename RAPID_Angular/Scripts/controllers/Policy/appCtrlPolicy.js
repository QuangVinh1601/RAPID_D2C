//'use strict';     // 2.2.0.0 (2021-9-18)

// add controller to app module
app.controller('appCtrlPolicy', ['$interval', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function ($interval, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('baseCtrlMainDataGrid', { $scope: $scope });

        // ------------------------------------------------------------------------------------------------------
        // Grid Config
        $scope.dgSetup = {
            autoHeight: {
                isEnabled: true,
                minHeight: 225,
                offHeightAdj: 35,
                offHeightAdjSM: 35,
                offsetElements: ['#navContainer', '#tabcontent']
            },
            selMode: "Row"
        };


        $scope.eventMainGridScrollIntoView = "datagrid:scrollintoview";

        $interval(function () {
            $scope.$broadcast("datagrid:resize", "policy");                    // Resize flexgrid
            $scope.$broadcast($scope.eventMainGridScrollIntoView, "policy");   // Main Datagrid Record Scroll into view  (1.9.3.0 (2018-5-16))
        }, 250);

        $scope.mvcController = "Policy"
        $scope.master_index_key = "PolicyId";
        $scope.effDate_key = "TransEffDate_";
     

        // -----------------------------------------------------------------------------------------------------------
        // Service Request
        $scope.eventServiceRequestAddNew = "policyservicerequest:request_addnew";

        // Cancel
        $scope.eventCancel = "policy:cancel";


        // -------------------------------------------------------------------------------------------------------------
        // Update
        $scope.eventUpdate = "policy:update";
        $scope.eventUpdateSR = "policy:update:servicerequest";
        $scope.urlValidateUpdate = "Policy/ValidateUpdate";
        $scope.urlUpdate = "Policy/Update";


        // ---------------------------------------------------------------------------------------------------------------
        // POLICY
        $scope.urlReCalcPrem = "Policy/ReCalculatePremium";
        $scope.isRecalcPrem = false;
        $scope.recalcPremEffDate = null;            // 2.1.3.0 (2021-4-20)
        $scope.lst_prem = [];

        $scope.isBackBenefitLevel = false;
        $scope.isBackPaymentFreq = false;

        $scope.eventIndvCorrespondence = "policy:individual_correspondence";

        $scope.isEnabled.forceToCancel = false;

        $scope.isByPassEffDateMsg = true;

      

        // -----------------------------------------------------------------------------------------------------------------
        // Run Init Event Listener
        $scope.initEvtListener();

        // ----------------------------------------------------------------------------------------------------------
        $scope.initStageCustomize = function () {

            $scope.isBackBenefitLevel = false;
            $scope.isBackPaymentFreq = false;

            $scope.isSkipCheck_PolicyStatusChanged = false;     // 2.0.10.0 (2019-11-29)

            $scope.isEnabled.forceToCancel = false;
            $scope.isRecalcPrem = false;
            $scope.lst_prem = [];

            $scope.isByPassEffDateMsg = true;
           
            // hide Premium Waived box
            $scope.enabledPremWaived(false);


        };


        // ------------------------------------------------------------------------------------------------------
        // Value Changed Customize : Add Options

        $scope.isSkipCheck_PolicyStatusChanged = false;     // 2.0.10.0 (2019-11-29)

        $scope.valueChangedCustomize = function (newVal, oldVal) {

            // --------------------------------------------------------------------------------
            // Check whenever has EffDateMsg Popup
            $scope.checkEffDatePopup(newVal, oldVal);

            // --------------------------------------------------------------------------------
            // Policy Status Changed 
            if (!angular.equals(newVal.Status, oldVal.Status)) {

                // 2.0.10.0 (2019-11-29)
                if (!$scope.isSkipCheck_PolicyStatusChanged) {

                    // Insert Policy Status Change Options
                    var option1 = { key: 'status_prev', value: oldVal.Status };
                    if (!_service.contains($scope.editItem.options, option1)) {
                        $scope.editItem.options.push(option1);
                    }

                    var option2 = { key: 'status_lk_prev', value: oldVal.Status_LookupKey };
                    if (!_service.contains($scope.editItem.options, option2)) {
                        $scope.editItem.options.push(option2);
                    }

                    $scope.changePolicyStatus();        // 2.0.12.0 (2020-5-27)
                }

                $scope.isSkipCheck_PolicyStatusChanged = false;     // Check Next Time
            }

            // --------------------------------------------------------------------------------
            // Benefit Level Changed
            if (!angular.equals(newVal.BenefitLevel, oldVal.BenefitLevel)) {
                if (!$scope.isBackBenefitLevel)
                    ChangeBenefitLevel();
                $scope.isBackBenefitLevel = false;
            }

            // -------------------------------------------------------------------------------
            // Payment Frequency Changed
            if (!angular.equals(newVal.PaymentFrequency, oldVal.PaymentFrequency)
                && newVal.PaymentFrequency && oldVal.PaymentFrequency) {            // 1.9.2.0
                ChangePaymentFrequency(newVal, oldVal);
            }

            // -------------------------------------------------------------------------------
            // Account Type Changed
            if (!angular.equals(newVal.AccountType, oldVal.AccountType)) {
                ChangeAccountType(newVal, oldVal);
            }

            // -------------------------------------------------------------------------------
            // Account Number Changed
            if (!angular.equals(newVal.AccountNum, oldVal.AccountNum)) {
                ChangeAccountNumber(newVal, oldVal);
              
            }

        }


        // ------------------------------------------------------------------------------------------------------------------
        // Policy Status Changed
        // 2.0.12.0 (2020-5-27)
        // 2.1.0.0  (2020-8-25)
        // 2.2.3.0  (2022-11-28)    AppScan Fix: Blind Xpath Injection
        $scope.changePolicyStatus = function() {
            if (!angular.equals($scope.Selected.Status, $scope.editItem.oldVal.Status)) {

                // 1.9.8.0 (2018-8-3)  Update Status_LookupKey
                if ($scope.lov_policy_status && $scope.Selected) {
                    var lst = $filter('filter')($scope.lov_policy_status, function (x) {
                        if (x.prev_status_key && x.cur_status_value) {
                            return (x.prev_status_key == $scope.Selected._pv_status_lk) && (x.cur_status_value == $scope.Selected.Status);
                        }
                    });
                    if (lst.length > 0) {
                        $scope.Selected.Status_LookupKey = lst[0].cur_status_key;
                    }
                }

                // 2.0.12.0 (2020-5-27)
                var data = {
                    rec1: _service.encryptRecordFields($scope.Selected),   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    rec2: $scope.editItem.options
                };
                if ($scope.changePolicyStatusIsAllow(data) == true) {

                    // 2.2.3.0 (2022-11-28)  AppScan Fix: Blind Xpath Injection
                    var data_enc = {
                        rec: CryptoJS.AES.encrypt(JSON.stringify(data), $scope.secret).toString()
                    };

                    $http({
                        method: 'POST',
                        url: 'Policy/ChangePolicyStatus',
                        headers: $scope.tokenHeader,
                        data: data_enc                      // 2.2.3.0 (2022-11-28)
                    }).then(function (response) {
                        if (response.data) {
                            var data = response.data;

                            // Insert option for Check Cancel Refund during Policy Update Validate
                            if (data.isRefundValidate) {
                                var option = { key: 'cancel_refund', value: true };
                                if (!_service.contains($scope.editItem.options, option)) {
                                    $scope.editItem.options.push(option);
                                }
                            }

                            // Prompt Message box or Change Value for policy Status change
                            if (data.isPrompt) {

                                var option1 = {};
                                if (data.changed) {
                                    option1.changed = data.changed;
                                }
                                if (data.reminder) {
                                    option1.reminder = data.reminder;
                                }
                                if (data.isPremWaived) {
                                    option1.isPremWaived = true;
                                }

                                data.clickAction1 = "policy:changestatus_yes";
                                data.clickOption1 = option1;
                                data.clickAction2 = "policy:changestatus_no";
                                data.clickOption2 = { Status: $scope.editItem.oldVal.Status };

                                _service.promptMessageBox(data);
                            }

                        }
                    }, function (response) {

                    });
                }
                
            }
        }

        // Check whenver allow to change Policy Status for some case. (make scope function that can be overriden by Devired controller)
        // 2.0.12.0 (2020-5-27)
        $scope.changePolicyStatusIsAllow = function (data) {
            return true;
        };


        $rootScope.$on("policy:changestatus_yes", function (s, e) {
            $scope.confirmChangeStatus(e);
        });


        $rootScope.$on("policy:changestatus_no", function (s, e) {
            $scope.cancelChangeStatus(e);
        });

        // Confirm Change Status (make scope function that can be overriden by Devired controller)
        $scope.confirmChangeStatus = function (e) {
            if (e) {
                if (e.changed) {
                    var changed = _service.parseDateFormat(e.changed);
                    $scope.selectedChangeValues(changed);       // 2.0.12.0 (2020-5-27)
                }

                if (e.isPremWaived) {
                    $scope.enabledPremWaived(true);                  // Popup Premium Waived Box
                }

                if (e.reminder) {
                    _service.promptMessageBox(e.reminder);
                }
            }
        };

        // Cancel Change Status (make scope function that can be overriden by Devired controller)
        $scope.cancelChangeStatus = function (e) {

            if (e) {
                var changed = _service.parseDateFormat(e);
                $scope.selectedChangeValues(changed);       // 2.0.12.0 (2020-5-27)
            }

        };


        // ------------------------------------------------------------------------------------------------------------------
        // Account Type Changed
        function ChangeAccountType(newVal, oldVal)
        {
            // ----------------------------------------------------------------
            // Common for All Project
            // 2.1.0.0 (2020-8-25)
            if ($scope.lov_accounttype) {
                var accType = newVal.AccountType;
                var prodCode = newVal.ProductCode;
                var lst1 = $filter('filter')($scope.lov_accounttype, function (x) {         // case insensitive
                    var ret = false;
                    if (x && accType && prodCode) {
                        if (x.value && x.prod_code) {
                            ret = (x.value.toLowerCase() == accType.toLowerCase()) &&
                             (x.prod_code.toLowerCase() == prodCode.toLowerCase());
                        }
                    }
                    return ret;
                });
                if (lst1[0]) {
                    var key = lst1[0].key_cardtype;

                    // ------------------------------------------------
                    // Set Card Expiry Date NULL for Non Card Type
                    if (key != "IDX_CARDTYPE_CREDITCARD" && key != "IDX_CARDTYPE_AMEX") {
                        $scope.Selected.CardExpDate = null;
                    }

                    // -------------------------------------------------
                    // Set Bank Code and Account Number NULL for Cash
                    if (key == "IDX_CARDTYPE_CASH") {
                        $scope.Selected.BankCode = string.Empty;
                        $scope.Selected.AccountNum = string.Empty;
                    }

                }
            }
            //-------------------------------------------------------------------
            // This can be overriden by other devired controller
            $scope.changeAccountType(newVal, oldVal);

        }
       
        $scope.changeAccountType = function (newVal, oldVal) {
           // This can be overriden by other devired controller
        };

        // ------------------------------------------------------------------------------------------------------------------
        // Account Number Changed
        function ChangeAccountNumber(newVal, oldVal) {
            $scope.changeAccountNumber(newVal, oldVal);
        };
        
        $scope.changeAccountNumber = function (newVal, oldVal) {
            // This can be overriden by other devired controller
        };

       
        // ------------------------------------------------------------------------------------------------------------------
        // Payment Frequency Changed
        function ChangePaymentFrequency(newVal, oldVal) {

            if (!$scope.isBackPaymentFreq) {

                // Insert Payment Frequency Change Options
                var pf_option = { key: 'paymentfrequency_prev', value: oldVal.PaymentFrequency };
                if (!_service.contains($scope.editItem.options, pf_option)) {
                    $scope.editItem.options.push(pf_option);
                }

                // TransEff Date  should be BillToDate ?
                var te_option = { key: 'te_date', value: newVal.BillToDate };
                if (!_service.contains($scope.editItem.options, te_option)) {
                    $scope.editItem.options.push(te_option);
                }


                // Calculate ReCalculatePremium
                ReCalculatePremium();

            }

            // ---------------------------------------------------
            // Customize here
            $scope.changePaymentFrequency(newVal, oldVal);
            // ------------------------------------------------------

            $scope.isBackPaymentFreq = false;



        };
      
        $scope.changePaymentFrequency = function (newVal, oldVal) {
           
        };

        // ------------------------------------------------------------------------------------------------------------------
        // Benefit Level Changed
        function ChangeBenefitLevel() {

            // 2.1.1.0 (2021-10-27)    AppScan Fix: Blind Xpath Injection
            var data = {
                rec: CryptoJS.AES.encrypt(JSON.stringify(_service.encryptRecordFields($scope.Selected)), $scope.secret).toString()
            };

            $http({
                method: 'POST',
                url: 'Policy/ChangeBenefitLevel',
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                if (response.data) {
                    var data = response.data;
                    if (data.isOK) {
                        ReCalculatePremium();      
                    } else {
                        if (data.isBack) {
                            $scope.isBackBenefitLevel = true;
                            $scope.isBackPaymentFreq = true;
                            $scope.Selected.BenefitLevel = $scope.editItem.oldVal.BenefitLevel;             // Fall Back Original Benefit Level
                            $scope.Selected.PaymentFrequency = $scope.editItem.oldVal.PaymentFrequency;     // Fall Back Original Payment Freq
                        }


                       // $scope.isEnabled.forceToCancel = true;            // Only Allow Cancel 
                        _service.promptMessageBox(data);        // Error

                    }
                }
            }, function (response) {

            });
        }

        // ------------------------------------------------------------------------------------------------------------------
        // ReCalculate Premium
        function ReCalculatePremium() {

            var data = {
                rec1: _service.encryptRecordFields($scope.Selected),   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: $scope.editItem.options
            };

            // 2.2.3.0 (2022-12-10)    AppScan Fix: Blind Xpath Injection
            var data_enc = {
                rec: CryptoJS.AES.encrypt(JSON.stringify(data), $scope.secret).toString()
            };


            $http({
                method: 'POST',
                url: $scope.urlReCalcPrem,
                headers: $scope.tokenHeader,
                data: data_enc
            }).then(function (response) {
                if (response.data) {
                    var data = _service.parseDateFormat(response.data);
                    if (data.isOK) {
                        // Reflect new premium at UI.
                        if (data.changed) {
                            $scope.selectedChangeValues(data.changed);                       // 2.0.12.0 (2020-5-27)
                            $scope.isRecalcPrem = true;
                            $scope.recalcPremEffDate = $scope.Selected.BillToDate;      // 2.1.3.0  (2021-4-20)
                        }
                        // Store PolicyContacts Informaton
                        $scope.lst_prem = [];
                        if (data.lst_prem) {
                            $scope.lst_prem = data.lst_prem;
                        }

                        // 2.1.3.0 (2021-4-20)
                        // Effective Date and Reminder
                        if (data.eff) {
                            if (data.eff.reminder)
                                $scope.recalcPremReminder(data.eff.reminder);
                            if (data.eff.date)
                                $scope.recalcPremEffDate = data.eff.date;
                        }

                    } else {
                        $scope.isEnabled.forceToCancel = true;            // Only Allow Cancel 
                        _service.promptMessageBox(data);        // Error

                    }
                }
            }, function (response) {

            });
        }

        // ------------------------------------------------------------------------------------------------------------------
        // 2.1.3.0 (2021-4-20)
        $scope.recalcPremReminder = function (reminder) {
            $scope.$emit("messageBox:show",
           {
               convert: true,
               icon: 'warning',
               title: 'msg_title_ChangeBenefitLevel',
               content: reminder,
               button1: 'btn_OK',
               style_btn1: '',
           });
        };

        // ------------------------------------------------------------------------------------------------------------------
        // 2.0.12.0 (2020-5-27)  Change Scope Function
        $scope.selectedChangeValues = function(changed)
        {
            var keys = Object.keys(changed);
            var length = keys.length;
            for (var i = 0; i < length; i++) {
                var name = keys[i];
                $scope.Selected[name] = changed[name];
            }
        }

        // ------------------------------------------------------------------------------------------------------------------
        // Premium Waived 
        // SLM ??
        $scope.isPremWaived = false;
        $scope.enabledPremWaived = function (enabled) {

            $scope.isPremWaived = enabled;

            // Show/Hide dialogs._partial_premwaived
            if ($scope.dialogs.partial_premwaived) {
                if (enabled)
                    $scope.dialogs.partial_premwaived.show(false);
                else
                    $scope.dialogs.partial_premwaived.hide();
            }

        };

        // -----------------------------------------------------------------------------------------------------------------
        // Item Formatter
        $scope.dgItemFormatter = function (panel, r, c, cell) {
            // ProductCode and PolicyHolder has hyperlink for Policy.
            if (panel.cellType == wijmo.grid.CellType.Cell) {
                var col = panel.columns[c];
                if (col._binding._path == 'PolicyHolderName') {
                    var def = $scope.dgColumns.filter(function (x) { return x.binding == 'PolicyHolderName' });
                    if (def[0]) {
                        if (def[0].href == true) {
                            var id = $scope.cvPaging._view[r].PolicyHolderId;
                            cell.innerHTML = "<div><a ng-click='onPolicyHolderClick(" + id + ")'>" + cell.innerHTML + "</a></div>";
                            $compile(cell)($scope);   // link element to $scope and then ng-click will work.   
                        }
                    }
                } else if (col._binding._path == 'ProductCode') {
                    var def = $scope.dgColumns.filter(function (x) { return x.binding == 'ProductCode' });
                    if (def[0]) {
                        if (def[0].href == true) {
                            cell.innerHTML = "<div><a ng-click='onProductCodeClick(\"" + cell.innerHTML + "\")'>" + cell.innerHTML + "</a></div>";
                            $compile(cell)($scope);   // link element to $scope and then ng-click will work.   
                        }
                    }
                }
            }
        }

        // 2.1.5.0 (2021-9-1)  Add Token
        $scope.onPolicyHolderClick = function (id) {
            var qs = "id=" + id;
            $scope.LocHrefWithToken(qs, "Contact");
        }

        // 2.1.5.0 (2021-9-1)  Add Token
        $scope.onProductCodeClick = function (prod_code) {
            var qs = "prod_code=" + prod_code;
            $scope.LocHrefWithToken(qs, "Product");
        }

        // -----------------------------------------------------------------------------------------------------
        // Update

        // Override with validation part
        $scope.confirmUpdate = function () {
            $scope.confirmUpdateCustomize();     // 1.9.5.0 (2018-7-4)
            Validate($scope.urlValidateUpdate, $scope.eventUpdate);
        }

        // 1.9.5.0 (2018-7-4)
        $scope.confirmUpdateCustomize = function () {
            // This should be overriden by devired controller.
        };

        // -------------------------------------------------------------------------------------------------------
        // Common Private Function
        function Validate(urlValidate, nextEvent) {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            // 2.1.5.0 (2021-9-8)    AppScan Fix: Unecrypted Connection
            var data = {                                
                rec1: _service.encryptRecordFields($scope.Selected),
                rec2: $scope.editItem.options
            };

            $http({
                method: 'POST',
                url: urlValidate,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                $('html, body').css("cursor", "auto");                  // 1.9.7.0 (2018-7-27)
                $scope.callback_Validate(response.data, nextEvent);     // 2.0.10.0 (2019-11-29)
            }, function (response) {
                $('html, body').css("cursor", "auto");                  // 1.9.7.0 (2018-7-27)
            });

        };

        // 2.0.10.0 (2019-11-29) change to $scope.callback_Validate
        $scope.callback_Validate = function(data, nextEvent) {

            // Put nextEvent into e.event;
            var e = {};
            e.event = nextEvent;

            // This may return updated Policy Record
            if (data.rec) {
                $scope.Selected = _service.parseDateFormat(_service.decryptRecordFields(data.rec));     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unecrypted Connection
                /*$scope.Selected = _service.parseDateFormat(data.rec);*/
            }

            if (!data.isOK) {
                // For some case, this is only warning (but not error) and hence we insert action and option here.
                if (data.nextEvent) {
                    data.clickAction1 = "tranEffDtDlg:show";                // Click Yes for Invoke popup TranEffDate dialog
                    data.clickOption1 = e;                                  // then next action
                }
                _service.promptMessageBox(data);
            } else {
                if (angular.equals($scope.operMode, _enum.CRUD.Update)) {
                    if (!data.isRefundRemind) {
                        if ($scope.isByPassEffDateMsg)
                            $scope.updateSR(null);                              // Update Policy Directly
                        else {
                            if ($scope.isRecalcPrem == true) {                  
                                e.effDate = $scope.recalcPremEffDate;           // 2.1.3.0 (2021-4-20)
                            }
                            $scope.$emit("tranEffDtDlg:show", e);               // Invoke popup TranEffDate Dialog
                        }
                    }
                    else {
                        data.clickAction1 = "tranEffDtDlg:show";                // Click Yes for Invoke popup TranEffDate dialog
                        data.clickOption1 = e;                                  // then next action
                        _service.promptMessageBox(data);
                    }
                }
            }

        };

        // 1.9.2.0 (2018-5-4) Add rec4
        $scope.updateSR = function (e) {

            // Data
            var data = {};

            // ---------------------------------------------------------------------------------------------------
            // Policy Record
            data.rec1 = $scope.Selected;

            // Update Transaction Effective Date
            if ($scope.transEffDtDlg.date) {
                if (data.rec1.hasOwnProperty($scope.effDate_key)) {
                    data.rec1[$scope.effDate_key] = $scope.transEffDtDlg.date;
                }
            }

            // Insert new Policy Status LookupKey (for Policy Status Changed)
            var prev_status_key = $scope.editItem.options.filter(function (r) { return r.key == "status_lk_prev"; });
            var prev_status_value = $scope.editItem.options.filter(function (r) { return r.key == "status_prev"; });
            if ($scope.lov_policy_status && prev_status_key.length > 0 && prev_status_value.length > 0) {
                var lst = $filter('filter')($scope.lov_policy_status,
                        {
                            prev_status_key: prev_status_key[0].value,
                            prev_status_value: prev_status_value[0].value,
                            cur_status_value: $scope.Selected.Status
                        }, true);
                if (lst.length > 0) {
                    data.rec1.Status_LookupKey = lst[0].cur_status_key;
                }
            }
            data.rec1 = _service.encryptRecordFields(data.rec1);              // 2.1.5.0 (2021-9-8)    AppScan Fix: Unecrypted Connection


            // --------------------------------------------------------------------------------------------------------
            // Policy Service Request (if exists)
            data.rec2 = e;

            // --------------------------------------------------------------------------------------------------------
            // Individual Premiums Changes (for Payment Frequency, Benefit Level Change)
            data.rec3 = ($scope.lst_prem.length > 0) ? $scope.lst_prem : null;          // 1.9.2.0
            
            // ---------------------------------------------------------------------------------------------------------
            // Reinstatement (if exists)
            if ($scope.reinstate) {
                data.rec4 = ($scope.reinstate.policy_id && $scope.reinstate.total_outstanding_amt) ? $scope.reinstate : null;
            }

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            // Save Data
            $http({
                method: 'POST',
                url: $scope.urlUpdate,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                $scope.callback_Action(response.data);
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        };

        // ----------------------------------------------------------------------------------------------------------------
        // POLICY OWN FUNCTION

        // Check whenever EffDateMsg popup
        $scope.checkEffDatePopup = function (newVal, oldVal) {
            // Excluding Correspondence Type 
            if ($scope.isByPassEffDateMsg == true &&
                angular.equals(newVal.CorrespondenceType, oldVal.CorrespondenceType)) {
                $scope.isByPassEffDateMsg = false;
            }
        };

        // 2.0.8.0 (2019-7-24)  IDX_CARDTYPE_NONCREDITCARD readonly
        // Set IsReadOnly Account Number Input expect some specified Account Type for example, IDX_CARDTYPE_TOKEN , IDX_CARDTYPE_CASH
        // Issue: Press BACKSPACE causing postback when text input is ReadOnly
        // 2.1.0.0 (2020-8-25)
        $scope.isReadOnlyAccountNum = function (accType, prodCode) {
            var isReadOnly = false;
            
            if (accType && prodCode && $scope.lov_accounttype) {
                var lst1 = $filter('filter')($scope.lov_accounttype, function (x) {         // case insensitive
                    var ret = false;
                    if (x && accType && prodCode) {
                        if (x.value && x.prod_code) {
                            ret = (x.value.toLowerCase() == accType.toLowerCase()) &&
                              (x.prod_code.toLowerCase() == prodCode.toLowerCase());
                        }
                    }
                    return ret;
                });
                if (lst1.length > 0) {
                    var key = lst1[0].key_cardtype;
                    if (key == 'IDX_CARDTYPE_TOKEN' || key == 'IDX_CARDTYPE_CASH' || key == 'IDX_CARDTYPE_NONCREDITCARD')      // 2.0.8.0 (2019-7-24)
                        isReadOnly = true;
                }
            }
           
            return isReadOnly;
        }

        // ---------------------------------------------------------------------------------------------------------------------
        // Individual Correspondence Print
        $scope.onIndvCorrespondence = function () {
            // 2.0.3.0 (2018-11-30)  Printing only allow at Read mode
            // 2.2.0.0 (2021-9-29)   Parameter change to policyId 
            if (angular.equals($scope.operMode, _enum.CRUD.Read)) {
                var data = {
                    policyId: $scope.Selected.PolicyId
                };
                $http({
                    method: 'POST',
                    url: 'Policy/CheckCorrespondence',
                    headers: $scope.tokenHeader,
                    data: data
                }).then(function (response) {
                    var data = _service.parseDateFormat(response.data);
                    if (!data.isOK) {
                        _service.promptMessageBox(data);
                    } else {
                        $scope.$emit("messageBox:show",
                           {
                               clickAction1: $scope.eventIndvCorrespondence,
                               clickOption1: data.indv_corr,
                               convert: true,
                               icon: 'info',
                               title: 'msg_title_PrintCorrespondence',
                               content: 'msg_msg_ConfirmPrintCorresponence',
                               button1: 'btn_Yes',
                               button2: 'btn_No',
                               style_btn1: '',
                               style_btn2: ''
                           });
                    }
                }, function (response) {

                });
            }
        };

        // 2.1.4.0 (2021-7-23) Query String only need policyId
        // 2.1.5.0 (2021-9-1)  Add Token
        $scope.$on($scope.eventIndvCorrespondence, function (s, e) {
            if (e) {
                var qs = "id=" + e.id;
                $scope.LocHrefWithToken(qs, "IndividualCorrespondence");
            }
        });

        // 2.0.3.0 (2018-11-30) 
        // 2.1.0.0 (2020-8-25)
        // Check whenever show Print... Hyperlink
        $scope.showPrint = function (corrType) {
            var show = false;
            if (corrType != null && $scope.permCorr && $scope.lov_correspondencetype) {
                var value = corrType.trim();
                var lst = $filter('filter')($scope.lov_correspondencetype, function (x) {
                    var ret = false;
                    if (x) {
                        if (x.value) {
                            ret = (x.value == value);
                        }
                    }
                    return ret;
                });

                if (lst.length > 0 && $scope.permCorr.u) {
                    show = true;
                }
            }
           return show;
        }

        // --------------------------------------------------------------------------------------------------------------------------
        // Workaround for IE using datalist not refresh ng-model when item selected
        $scope.onBankCodeBlur = function ($event) {
            var target = $event.target;
            if (target) {
                if (target.value) {
                    if (!angular.equals($scope.Selected.BankCode, target.value)) {
                        $scope.Selected.BankCode = target.value;
                    }
                   
                }
            }
        }

        // ---------------------------------------------------------------------------------------------------------------------------
        // 1.9.2.0 (2018-5-3)
        // REINSTATEMENT HANDLER
        $scope.reinstate_dlg = {edit_reinstate_calc: null};

        $scope.reinstate = {
            policy_id: null,
            reinstatement_date: $scope.today,
            scheduled_bill_date: $scope.today,
            premium_waived: false,
            total_outstanding_amt: null
        };

        // ---------------------------------------------------------------------------------------------------------------------------
        // Check current Policy Status whenever this is eligible for Reinstatement
        $scope.hasReinstate = function () {
            var ret = false;
            if($scope.Selected && $scope.permReins){
                ret = (($scope.Selected.Status_LookupKey == "IDX_POLICYSTATUS_LAPSED") && ($scope.permReins.u));
            }
            return ret;
        };

        // ---------------------------------------------------------------------------------------------------------------------------
        // Formation of Reinstatement PreCalculation Message
        $scope.msgReinstatementPreCalc = function () {
            return _service.stringFormat(_service.loadResourceString("msg_msg_ReinstatementPreCalculation"), $scope.Selected.PolicyNumber);
        };

        // ---------------------------------------------------------------------------------------------------------------------------
        // Prompt Up Reinstatement Pre-Calculation Box
        $scope.onClickCalcReinstate = function () {

            $scope.reinstate = {
                policy_id: $scope.Selected.PolicyId,
                reinstatement_date: $scope.today,
                scheduled_bill_date: $scope.today,
                premium_waived: false,
                total_outstanding_amt: null
            };
            $scope.resetTotalOutstandingAmt();                      // 2.0.7.0 (2019-6-3)
            _service.showPopup($scope.reinstate_dlg.edit_reinstate_calc);
        };

        // ---------------------------------------------------------------------------------------------------------------------------
        // Close Reinstatement Pre-Calculation Box
        $scope.onCancelReinstate = function () {

            // Reset these two fields
            $scope.reinstate.policy_id = null;
            $scope.resetTotalOutstandingAmt();                      // 2.0.7.0 (2019-6-3)

            _service.hidePopup($scope.reinstate_dlg.edit_reinstate_calc);
        };

        // ---------------------------------------------------------------------------------------------------------------------------
        // Reset Total Outstanding Amount
        $scope.resetTotalOutstandingAmt = function () {
            $scope.reinstate.total_outstanding_amt = null;
        };
        $scope.$watch('reinstate.reinstatement_date', function (newVal, oldVal, scope) {
            $scope.resetTotalOutstandingAmt();                      // 2.0.7.0 (2019-6-3)
        });

        // ---------------------------------------------------------------------------------------------------------------------------
        // Calculate Total Outstanding Amount
        $scope.onReinstatementCalc = function () {
            $http({
                method: 'POST',
                url: 'Policy/ReinstatememtCalc',
                headers: $scope.tokenHeader,
                data: { data: $scope.reinstate }
            }).then(function (response) {
                if (response.data) {
                    var data = response.data;
                    if (data) {
                        $scope.reinstate.total_outstanding_amt = data.total_outstanding_amt;
                    }
                }
            }, function (response) {

            });
        };

        // ----------------------------------------------------------------------------------------------------------------------------
        // Do Reinstatement
        $scope.onDoReinstatement = function () {
            $scope.Selected.Status = _service.loadResourceString("status_reinstate");
            _service.hidePopup($scope.reinstate_dlg.edit_reinstate_calc);
        };

        // ------------------------------------------------------------------------------------------------------------------------------
        // 2.0.1.0 (2018-8-28) 
        // In order to fix the issue that ng-option with filtering which lov data doesn't match with ng-model cause ng-model updated as null.
        // 1) ng-option is not used with filter
        // 2) lov data filter when dgSelectionChanged
        // 3) disable select when lov data not matched with ng-model as indicator
        $scope.getDetailsData = function (rec) {
            $scope.ddl_change(rec);
            $scope.getChangePlanDetails(rec);  // 2.1.3.0 (2021-4-30)
        };

        $scope.ddl_change = function (rec) {
            $scope.ddl_accounttype($scope.lov_accounttype, rec.AccountType, rec.ProductCode);
            $scope.ddl_benefitlevel($scope.lov_benefitLevel, rec.BenefitLevel, rec.ProductCode);
            $scope.ddl_campaigncode($scope.lov_campaigncode, rec.CampaignCode, rec.ProductCode);
            $scope.ddl_paymentfreq($scope.lov_paymentfreq, rec.PaymentFrequency, rec.ProductCode, rec.BenefitLevel, rec.Coverage);
        };

        // ------------------------------------------------------------------------------------------------------------------------------
        // Account Type
        // 2.1.0.0 (2020-8-23) Handle Null Value
        $scope.lov_accounttype_f = [];
        $scope.nm_accounttype = false;
        $scope.ddl_accounttype = function (lov, value, prod_code ) {
            if (lov && prod_code) {
                $scope.lov_accounttype_f = [];
                $scope.nm_accounttype = false;
                lov.forEach(function (x) {
                    // 2.1.0.0 (2020-8-23) Handle Null Value
                    if (x.prod_code) {
                        if (x.prod_code.toLowerCase() == prod_code.toLowerCase()) {
                            $scope.lov_accounttype_f.push(x.value);
                        }
                    }
                });
                if ($scope.lov_accounttype_f.indexOf(value) < 0 ) {
                    $scope.lov_accounttype_f.push(value);
                    $scope.nm_accounttype = true;
                }
            }
        };
        
        // ------------------------------------------------------------------------------------------------------------------------------
        // Benefit Level
        // 2.1.0.0 (2020-8-23) Handle Null Value
        $scope.lov_benefitlevel_f = [];
        $scope.nm_benefitlevel = false;
        $scope.ddl_benefitlevel = function (lov, value, prod_code) {
            if (lov && prod_code) {
                $scope.lov_benefitlevel_f = [];
                $scope.nm_benefitlevel = false;
                lov.forEach(function (x) {
                    // 2.1.0.0 (2020-8-23) Handle Null Value
                    if (x.prod_code) {
                        if (x.prod_code.toLowerCase() == prod_code.toLowerCase()) {
                            $scope.lov_benefitlevel_f.push(x.value);
                        }
                    }
                });
                if ($scope.lov_benefitlevel_f.indexOf(value) < 0) {
                    $scope.lov_benefitlevel_f.push(value);
                    $scope.nm_benefitlevel = true;
                }
            }
        };

        // ------------------------------------------------------------------------------------------------------------------------------
        // Payment Frequency
        // 2.1.0.0 (2020-8-23) Handle Null Value
        $scope.lov_paymentfreq_f = [];
        $scope.nm_paymentfreq = false;
        $scope.ddl_paymentfreq = function (lov, value, prod_code, benefit_level, coverage ) {
            if (lov && prod_code && benefit_level && coverage) {
                $scope.lov_paymentfreq_f = [];
                $scope.nm_paymentfreq = false;
                lov.forEach(function (x) {
                    // 2.1.0.0 (2020-8-23) Handle Null Value
                    if (x.prod_code && x.benefit_level && x.coverage) {
                        if ((x.prod_code.toLowerCase() == prod_code.toLowerCase()) &&
                            (x.benefit_level.toLowerCase() == benefit_level.toLowerCase()) &&
                            (x.coverage.toLowerCase() == coverage.toLowerCase())) {
                            $scope.lov_paymentfreq_f.push(x.value);
                        }
                    }
                });

                if ($scope.lov_paymentfreq_f.indexOf(value) < 0) {
                    $scope.lov_paymentfreq_f.push(value);
                    $scope.nm_paymentfreq = true;
                }
            }
        };

        // ------------------------------------------------------------------------------------------------------------------------------
        // Campaign
        // 2.1.0.0 (2020-8-23) Handle Null Value
        $scope.lov_campaigncode_f = [];
        $scope.nm_campaigncode = false;
        $scope.ddl_campaigncode = function (lov, value, prod_code) {
            if (lov && prod_code) {
                $scope.lov_campaigncode_f = [];
                $scope.nm_campaigncode = false;
                lov.forEach(function (x) {
                    // 2.1.0.0 (2020-8-23) Handle Null Value
                    if (x.prod_code) {
                        if (x.prod_code.toLowerCase() == prod_code.toLowerCase()) {
                            $scope.lov_campaigncode_f.push(x.value);
                        }
                    }
                });
                if ($scope.lov_campaigncode_f.indexOf(value) < 0) {
                    $scope.lov_campaigncode_f.push(value);
                    $scope.nm_campaigncode = true;
                }
            }
        };

        // ------------------------------------------------------------------------------------------------------------------------------
        // 2.0.3.0 (2018-11-21)  Check Account Type
        // 2.1.0.0 (2020-8-23) Handle Null Value
        $scope.checkAccountType = function (accType, prodCode, accTypelk) {
            var ret = false;
            if (accType && prodCode && $scope.lov_accounttype) {
                var lst1 = $filter('filter')($scope.lov_accounttype, function (x) {         // case insensitive
                    var ret = false;
                    if (x && accType && prodCode) {
                        if (x.prod_code && x.value) {
                            ret = (x.value.toLowerCase() == accType.toLowerCase()) &&
                              (x.prod_code.toLowerCase() == prodCode.toLowerCase());
                        }
                    }
                    return ret;
                });
                if (lst1.length > 0) {
                    ret = (lst1[0].key === accTypelk);
                }
            }
            return ret;
        };

        // 2.1.0.0 (2020-8-23) Handle Null Value
        $scope.getAccountTypeKey = function (rec) {
            var key = null;
            if (rec && $scope.lov_accounttype) {
                var lst = $filter('filter')($scope.lov_accounttype, function (x) {         // case insensitive
                    var ret = false;
                    if (x && rec) {
                        // 2.1.0.0 (2020-8-23) Handle Null Value
                        if (x.prod_code && x.value) {
                            ret = (x.value.toLowerCase() == rec.AccountType.toLowerCase()) &&
                              (x.prod_code.toLowerCase() == rec.ProductCode.toLowerCase());
                        }
                    }
                    return ret;
                });
                if (lst.length > 0)
                    key = lst[0].key;
            }
            return key;
        };


        // -----------------------------------------------------------------------------------------------------------------------------------
        // 2.1.3.0 (2021-4-15)  Change Plan Details Enhancement (ChangePlanOption)

        $scope.dgSetupInsuredPending = {
            height: "175px",
            selMode: "Row"
        };

        $scope.cv_insured_pending = [];
        $scope.insured_pending = null;
        $scope.benlv = null;

        $scope.getChangePlanDetails = function (rec) {
            $scope.cv_insured_pending = [];
            $scope.benlv = null;
            if ($scope.syscfg.chg_plan_opt == '1' && rec.PendingChangeBenefitLevel_) {
                $http({
                    method: 'POST',
                    url: 'Policy/ChangePlanDetails',
                    headers: $scope.tokenHeader,
                    data: { policyId: rec.PolicyId }
                }).then(function (response) {
                    var data = _service.parseDateFormat(response.data);
                    if (data.cfg && !$scope.insured_pending) {
                        $scope.insured_pending = data.cfg;
                    }
                    if (data.benlv) {
                        $scope.benlv = data.benlv;
                    }
                    if (data.lst) {
                        _service.decryptFields(data.lst);
                        $scope.cv_insured_pending = new wijmo.collections.CollectionView(data.lst);
                        if (typeof $scope.cv_insured_pending.refresh !== "undefined")           // 1.9.3.0 (2018-5-30)
                            $scope.cv_insured_pending.refresh();
                    }
                }, function (response) {
                });
            }
        };

        $scope.$on('policychangeplan:getdata', function (s, e) {
            if (typeof $scope.cv_insured_pending.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                $scope.cv_insured_pending.refresh();
        });

        $scope.showTabChangePlanDetails = function () {
            var ret = false;
            if ($scope.Selected.PendingChangeBenefitLevel_) {
                ret = true;
            } else {
                // 2.3.0 Bootstrap upgrade 5  (li.active => a.active)
                var anchor = $('#MainTab a.active');
                if (anchor) {
                    if (anchor[0].id === "a_tab_change_plan_details") {
                        $('#MainTab li:eq(0) a').tab('show');
                    }
                }
            }
            return ret;
        };

        $scope.getTabChangePlanDetailsClass = function () {
            return "change-plan-details-tab-with-span";
        };

        $scope.eventCancelChangePlan = "pol_change_plan:cancel";
        $scope.eventCancelChangePlan_SR = "pol_change_plan:cancel:sr";

        $scope.onCancelChangePlan = function () {
            $scope.$emit("messageBox:show",
            {
                clickAction1: $scope.eventCancelChangePlan,
                clickOption1: null,
                convert: true,
                icon: 'warning',
                title: 'msg_title_Update_Policy',
                content: 'msg_msg_CancelChangePlan',
                button1: 'btn_Yes',
                button2: 'btn_No',
                style_btn1: '',
                style_btn2: ''
            });

        };

        $scope.$on($scope.eventCancelChangePlan, function (s, e) {
            var e = {
                event: $scope.eventCancelChangePlan_SR,
                servicetype: $scope.sr.type,
                //servicesubtype: $scope.partial_beneficiary.sr.subtype
            };
            $rootScope.$broadcast("policyservicerequest:request_addnew", e);
        });

        $scope.$on($scope.eventCancelChangePlan_SR, function (s, e) {

            // Save Data
            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)
            $http({
                method: 'POST',
                url: 'Policy/CancelChangePlan',
                headers: $scope.tokenHeader,
                data: e
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                var data = response.data;
                if (!data.isOK) {
                    _service.promptMessageBox(data);
                }

                // After Refresh Data, select the original record
                var e = { 
                    formId: $scope.formId,
                    refresh: {id: $scope.Selected.PolicyId}
                };
                $scope.initStage();
                $scope.watchSelected = false;    //  Disable Watch before resuming original item
                $scope.$emit('mainform:refreshdata', e);

            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        });

        $scope.dgItemFormatter_InsuredPending = function (panel, r, c, cell) {
            // InsuredName has hyperlink.
            if (panel.cellType == wijmo.grid.CellType.Cell) {
                var col = panel.columns[c];
                if (col._binding._path == 'InsuredName') {
                    var def = $scope.insured_pending.dgc.filter(function (x) { return x.binding == 'InsuredName' });
                    if (def[0]) {
                        if (def[0].href == true) {
                            var id = $scope.cv_insured_pending._view[r].ContactId;
                            cell.innerHTML = "<div><a ng-click='onContactClick_IP(" + id + ")'>" + cell.innerHTML + "</a></div>";
                            $compile(cell)($scope);   // link element to $scope and then ng-click will work.   
                        }
                    }
                } else if (col._binding._path == 'TerminationDate') {
                    $(cell).addClass("grid-col-red-text");
                } else if (col._binding._path == 'OperationMode') {
                    var color = 'black';
                    var row = panel.rows[r];
                    var mode_id = row._data.ModeId;
                    if (mode_id == 1) {
                        color = 'green';
                    } else if (mode_id == 2) {
                        color = 'red';
                    }
                    cell.innerHTML = '<div style="color:' + color + '">' + cell.innerHTML + '</div>';
                }
            }
        }

        // 2.1.5.0 (2021-9-2)
        $scope.onContactClick_IP = function (id) {
            var qs = "id=" + id;
            $scope.LocHrefWithToken(qs, "Contact");
        }

    }]);


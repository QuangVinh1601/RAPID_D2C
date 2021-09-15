app.controller('appCtrlPolicyBilling_SLM', ['$filter', '$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($filter, $controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('appCtrlPolicyBilling', { $scope: $scope });



        // SLM
        // -------------------------------------------------------------------------------------------------

        // ItemFormatter
        $scope.dgItemFormatter = function (panel, r, c, cell) {
            if (panel.cellType == wijmo.grid.CellType.Cell) {
                var col = panel.columns[c];
                var path = col._binding._path;
                var ofs1 = ["Tabarru_Fund",
                            "PA_Fund",
                            "ShareHolder_Fund",
                            "OFS_InvoiceNumber",
                            "OFS_PaymentMethod",
                            "PaymentVoucherStatus",
                            "PaymentVoucherCreator",
                            "PaymentVoucherApprover"];
                var ofs2 = ["SurrenderFeeTotal",
                            "SurrenderFee",
                            "SurrenderFeeTax"];

                if (_service.contains(ofs1, path)){
                    $(cell).addClass("grid-col-blue-text");
                } else if (_service.contains(ofs2, path)) {
                    // Clear content if amount = 0.00 for SurrenderFeeTotal, SurrenderFee and SurrenderFeeTax
                    var cv = $scope[$scope.cvItemsName];
                    if (cv) {
                        var rec = cv._view[r];
                        if (rec) {
                            var amount = rec[path];
                            if (amount === 0.00) {
                                cell.innerHTML = "";                
                            }
                        }
                    }
                    $(cell).addClass("grid-col-red-text");

                } else if (path == "ClaimNumber") {
                    var id = $scope.claimId($scope.cvBilling._view[r]);
                    if (id) {
                        cell.innerHTML = "<div><a ng-click='onClaimNumberClick(" + id + ")'>" + cell.innerHTML + "</a></div>";
                        $compile(cell)($scope);   // link element to $scope and then ng-click will work. 
                    }
                }
            }
        };

        $scope.onClaimNumberClick = function (id) {
            var url = $scope.url.appPath + "Claim?id=" + id + "&related_case=true";
            window.location.href = encodeURI(url);
        }

        // ClaimId that the user has right to access
        $scope.claimId = function (rec) {
            var id = null;
            var def = $scope.partial_billing.dgc.filter(function (x) { return x.binding == "ClaimNumber" });
            if (def[0]) {
                if (def[0].href == true) {
                    id = rec.ClaimId;
                }
            }
            return id;
        };

        // Cancel Button
        $scope.onClickCancel = function (s, e) {

            // SLM
            $scope.isCNR = false;

            // Hide Contact Search Box
            $scope.hidePopupControls();

            // Refresh Data
            if (angular.equals($scope.operMode, _enum.CRUD.Create)) {
                var params = {};
                params[$scope.master_index_key] = $scope.SubSelected[$scope.master_index_key];
                $scope.getData(params);
            }

            _service.hidePopup($scope[$scope.editFormName]);
            $scope.operMode = _enum.CRUD.Read;
        };

        // Confirm AddNew
        $scope.confirmAddNew = function () {
            // -----------------------------------------------------------------------------------------------
            // SLM Version Customize
            // Validate PV Creation Right firstly and then Validate Record
            $http({
                method: 'POST',
                url: 'PolicyBilling/Validate_PVCreation',
                headers: $scope.tokenHeader,
                data: $scope.getBillingData()
            }).then(function (response) {
                var data = response.data;
                if (!data.isOK) {
                    _service.promptMessageBox(data);
                } else {
                    $scope.validate($scope.urlValidateAddNew, $scope.urlAddNew);
                }
            }, function (response) {

            });
        };


        // -------------------------------------------------------------------------------------------------
        // Billing Type Change
        $scope.onBillingTypeChanged = function () {
            if ($scope.SubSelected) {
                var key = GetBillingType_Key($scope.SubSelected.BillingType);
                if (key !== null) {
                    switch (key) {
                        case "IDX_INVOICETYPE_DEBIT-ADJUSTMENT":
                            BillingTypeChanged_DebitAdjustment();
                            break;
                        case "IDX_INVOICETYPE_CREDIT-ADJUSTMENT":
                            BillingTypeChanged_CreditAdjustment();
                            break;
                        case "IDX_INVOICETYPE_BENEFIT-SURRENDERPAYMENT":
                            BillingTypeChanged_SurrenderPayment();
                            break;
                        case "IDX_INVOICETYPE_BENEFIT-MATURITY":
                            BillingTypeChanged_Maturity();
                            break;
                        case "IDX_INVOICETYPE_NOCLAIMBONUS":
                            BillingTypeChanged_NoClaimBonus();
                            break;
                        case "IDX_INVOICETYPE_BENEFIT-GENERALSURPLUSPAYMENT":
                            BillingTypeChanged_GeneralSurplus();
                            break;
                        case "IDX_INVOICETYPE_SUSPENSE-PAYMENT":
                            BillingTypeChanged_SuspenseRefund();
                            break;
                        default:
                            $scope.SubSelected.PartialPremium = true;
                    }

                    // Reset these values for all cases
                    $scope.SubSelected.PettyCash = false;
                    $scope.SubSelected.OFS_PaymentTypeDesc = null;
                    $scope.hasClaimCaseWarning = false;
                }

                // Refresh Edit form position at center.
                if ($scope.editFormName)
                    $scope[$scope.editFormName].invalidate(false);

            }

        };


        function GetBillingType_Key(value) {
            var key = null;
            if (value && $scope.lov_billingtype_all) {
                var lst = $filter('filter')($scope.lov_billingtype_all, function (x) {         // case insensitive
                    var ret = false;
                    if (x && value) {
                        ret = (x.value.toLowerCase() == value.toLowerCase());
                    }
                    return ret;
                });
                if (lst.length > 0)
                    key = lst[0].key;
            }
            return key;
        };

        // Debit Adjustment
        function BillingTypeChanged_DebitAdjustment() {
            $scope.isEnabledPartialPremium = false;
            $scope.SubSelected.PartialPremium = true;        // Partial Premium
            ResetPremiumsZero();                             // Reset Premiums
        };

        // Credit Adjustment
        function BillingTypeChanged_CreditAdjustment() {
            $scope.isEnabledPartialPremium = true;
            $scope.SubSelected.PartialPremium = false;       // Partial Premium
            ResetPremiumsZero();                             // Reset Premiums
            $scope.onClickResetAll(false);                        // Unselect All in Paid Debit Refund datagrid
        };

        // Surrender Payment
        function BillingTypeChanged_SurrenderPayment() {
            $scope.isEnabledPartialPremium = false;
            $scope.SubSelected.PartialPremium = true;        // Partial Premium
            ResetPremiumsZero();                             // Reset Premiums

            // Check Surrender Value in Policy
            if ($scope.Selected.SurrenderValue > 0.0) {
                $scope.SubSelected.Amount = $scope.Selected.SurrenderValue;
                UpdateSurrenderAmount();
            }

        };

        // Benefit Maturity
        function BillingTypeChanged_Maturity() {
            $scope.isEnabledPartialPremium = false;
            $scope.SubSelected.PartialPremium = true;        // Partial Premium
            ResetPremiumsZero();                             // Reset Premiums

            // Check Surrender Value in Policy
            if ($scope.Selected.SurrenderValue > 0.0) {
                $scope.SubSelected.Amount = $scope.Selected.SurrenderValue;
            }

        };

        // No Claim Bonus
        function BillingTypeChanged_NoClaimBonus() {
            $scope.isEnabledPartialPremium = false;
            $scope.SubSelected.PartialPremium = true;        // Partial Premium
            ResetPremiumsZero();                             // Reset Premiums

            // Check Surrender Value in Policy
            if ($scope.Selected.SurrenderValue > 0.0) {
                $scope.SubSelected.Amount = $scope.Selected.SurrenderValue;
            }

        };

        // General Surplus
        function BillingTypeChanged_GeneralSurplus() {
            $scope.isEnabledPartialPremium = false;
            $scope.SubSelected.PartialPremium = true;        // Partial Premium
            ResetPremiumsZero();                             // Reset Premiums
        };

        // Suspense Refund
        function BillingTypeChanged_SuspenseRefund() {
            $scope.isEnabledPartialPremium = false;
            $scope.SubSelected.PartialPremium = true;        // Partial Premium
            ResetPremiumsZero();                             // Reset Premiums
            if ($scope.Selected.PremiumExcessAccount_) {
                if ($scope.Selected.PremiumExcessAccount_ > 0.0) {
                    $scope.SubSelected.Amount = $scope.Selected.PremiumExcessAccount_;
                }
            }
        };

        // Update Surrender Amount
        function UpdateSurrenderAmount() {
            var surrender_fee = 0.0;
            var surrender_fee_total = 0.0;
            var surrender_fee_tax = 0.0;


            if ($scope.Selected.EffectiveDate && $scope.Selected.PaidToDate && $scope.SubSelected.Amount > 0.0) {

                var surrender_amount = $scope.SubSelected.Amount;
                var policy_month = ($scope.Selected.PaidToDate.getFullYear() - $scope.Selected.EffectiveDate.getFullYear()) * 12
                                        + ($scope.Selected.PaidToDate.getMonth() - $scope.Selected.EffectiveDate.getMonth());

                // Year 1 Fee: 250.0; Afterwards : 50.0
                surrender_fee = (policy_month <= 12) ? 250.0 : 50.0;
                surrender_fee_tax = +(surrender_fee * 0.06).toFixed(2);
                surrender_fee_total = +(surrender_fee + surrender_fee_tax).toFixed(2);


                // If Surrender Value is insufficient to deduct Total Surrender Fee, Adjust all Surrender Fee values
                if (surrender_amount < surrender_fee_total) {
                    surrender_fee_total = +surrender_amount.toFixed(2);
                    surrender_fee_tax = +(surrender_amount * 0.06 / 1.06).toFixed(2);
                    surrender_fee = +(surrender_amount - surrender_fee_tax).toFixed(2);
                }

            }


            $scope.SubSelected.SurrenderFeeTotal = surrender_fee_total;
            $scope.SubSelected.SurrenderFeeTax = surrender_fee_tax;
            $scope.SubSelected.SurrenderFee = surrender_fee;

        };


        // Reset Premiums and Date From and Date To
        function ResetPremiumsZero() {
            $scope.SubSelected.Amount = 0.0;
            $scope.SubSelected.TaxablePremiumAmount = 0.0;
            $scope.SubSelected.TaxAmount = 0.0;
            $scope.SubSelected.PremiumDateFrom = $scope.today;
            $scope.SubSelected.PremiumDateTo = $scope.today;

            $scope.SubSelected.SurrenderFee = 0.0;
            $scope.SubSelected.SurrenderFeeTax = 0.0;
            $scope.SubSelected.SurrenderFeeTotal = 0.0;

        };

        // ----------------------------------------------------------------------------------------------
        // Surrender Fee Change
        $scope.onSurrenderFeeChanged = function () {
            var surrender_fee = $scope.SubSelected.SurrenderFee;
            var surrender_fee_total = 0.0;
            var surrender_fee_tax = 0.0;


            if (surrender_fee > 0.0) {
                surrender_fee_tax = +(surrender_fee * 0.06).toFixed(2);
                surrender_fee_total = +(surrender_fee + surrender_fee_tax).toFixed(2);
            }


            $scope.SubSelected.SurrenderFeeTax = surrender_fee_tax;
            $scope.SubSelected.SurrenderFeeTotal = surrender_fee_total;
        };

        // ----------------------------------------------------------------------------------------------
        // Partial Premium Change
        $scope.isEnabledPartialPremium = false;

        $scope.onPartialPremiumChanged = function () {
            if ($scope.isEnabledPartialPremium && $scope.SubSelected && $scope.lov_billingtype_all) {
                var value = $scope.SubSelected.BillingType;
                var lst = $filter('filter')($scope.lov_billingtype_all, function (x) {         // case insensitive
                    var ret = false;
                    if (x && value) {
                        ret = (x.value.toLowerCase() == value.toLowerCase());
                    }
                    return ret;
                });
                if (lst.length > 0) {
                    var key = lst[0].key;
                    if (key == "IDX_INVOICETYPE_CREDIT-ADJUSTMENT") {
                        ResetPremiumsZero();                             // Reset Premiums
                        $scope.onClickResetAll(false);                   // Unselect All in Paid Debit Refund datagrid
                    }
                }
            }
        };

        // -----------------------------------------------------------------------------------------------
        // SLM 
        function GetOFSPaymentMethod_Key(value) {
            var key = null;
            if (value && $scope.lov_ofspaymentmethod) {
                var lst = $filter('filter')($scope.lov_ofspaymentmethod, { value: value }, true);
                if (lst.length > 0)
                    key = lst[0].key;
            }
            return key;
        };

        $scope.SearchContact_FormName = "search_contact_billing";    // Search Contact Form

        $scope.hasClaimCaseWarning = false;

        $scope.isBillingType = function (v, k) {
            var ret = false;
            if (v && k && $scope.lov_billingtype_all) {
                var lst = $filter('filter')($scope.lov_billingtype_all, function (x) {         // case insensitive
                    var ret = false;
                    if (x && v && k) {
                        ret = (x.value.toLowerCase() == v.toLowerCase()) &&
                              (x.key.toLowerCase() == k.toLowerCase());
                    }
                    return ret;
                });
                if (lst.length > 0) {
                    ret = true;
                }
            }
            return ret;
        }

        $scope.isOFSPaymentMethod = function (v, k) {
            var ret = false;
            if (v && k) {
                if (k == GetOFSPaymentMethod_Key(v))
                    return true;
            }
            return ret;
        }
       


        // ----------------------------------------------------------------------------------------------
        // Get ePayment Account Listing
        $scope.lov_alt_accnt = [];
        $scope.$on("policybilling:get_alt_accnt", function (s, e) {

            $scope.lov_alt_accnt = [];  // Clear Prev Data before getting current one.
            $http({
                url: "PolicyBilling/GetAltAccount",
                method: "GET",
                params: { "policyId": e.PolicyId },
                headers: $scope.tokenHeader
            })
          .then(function (response) {
              if (response.data) {
                  $scope.lov_alt_accnt = response.data;
              }
          })
           .finally(function () {

           });


        });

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


        $scope.filterPaymentType = function (billing_type) {
            var key = "";
            if (billing_type && $scope.lov_billingtype) {
                var lst = $filter('filter')($scope.lov_billingtype, function (x) {         // case insensitive
                    var ret = false;
                    if (x && billing_type) {
                        ret = (x.value.toLowerCase() == billing_type.toLowerCase());
                    }
                    return ret;
                }
);
                if (lst.length > 0) {
                    key = lst[0].type;
                }
            }
            return function (item) {
                return item.type === key || item.type === "*";
            };
        };


        // ------------------------------------------------------------------------------------------------
        // OFS Payment Method
        $scope.onOFSPaymentMethodChanged = function (payment_method) {
            if ($scope.isOFSPaymentMethod(payment_method, 'IDX_OFSPAYMENTMETHOD_CHEQUE')) {
                ResetAccountHolder();
            }
        };

        // -----------------------------------------------------------------------------------------------
        // Petty Cash
        $scope.onPettyCashChanged = function () {
            ResetAccountHolder();
        };

        function ResetAccountHolder() {
            if ($scope.SubSelected) {
                $scope.SubSelected.ContactId = null;
                $scope.SubSelected.OFS_ChequeContactId = null;
                $scope.SubSelected.AccountHolder = null;
                $scope.SubSelected.AccountHolderId = null;
            }
        }


        // -----------------------------------------------------------------------------------------------
        // Staff Name Changed

        $scope.$watchCollection('SubSelected.AccountHolder', function (newVal, oldVal, scope) {
            if (newVal && $scope.lov_ofspettycashstaff && $scope.SubSelected.PettyCash == true) {
                var lst = $filter('filter')($scope.lov_ofspettycashstaff, function (x) {         // case insensitive
                    var ret = false;
                    if (x && newVal) {
                        ret = (x.name.toLowerCase() == newVal.toLowerCase());
                    }
                    return ret;
                });
                if (lst.length > 0) {
                    $scope.SubSelected.AccountHolderId = lst[0].nric;
                }
            }
        });

        //// Workaround for IE using datalist not refresh ng-model when item selected
        //$scope.onStaffNameBlur = function ($event) {
        //    var target = $event.target;
        //    if (target) {
        //        if (target.value) {
        //            if (!angular.equals(target.value, $scope.Selected.BankCode)) {
        //                $scope.Selected.BankCode = target.value;
        //            }
        //        }
        //    }
        //}

       
        //$scope.onStaffNameChanged = function ($event) {

        //    //// Workaround for IE using datalist not refresh ng-model when item selected
        //    //var target = $event.target;
        //    //if (target) {
        //    //    if (target.value) {
        //    //        if (!angular.equals(target.value, $scope.SubSelected.AccountHolder)) {
        //    //            $scope.SubSelected.AccountHolder = target.value;
        //    //            //alert($scope.SubSelected.AccountHolder);
        //    //        }
        //    //    }
        //    //}

        //    //var name = $scope.SubSelected.AccountHolder;
        //    //if (name && $scope.lov_ofspettycashstaff) {
        //    //    var lst = $filter('filter')($scope.lov_ofspettycashstaff, { name: name }, true);
        //    //    if (lst.length > 0) {
        //    //        $scope.SubSelected.AccountHolderId = lst[0].nric;
        //    //    }
        //    //}
        //};

        //
        $scope.totalRefundAmount = function () {
            var total = 0.00;
            if ($scope.cvPaidDebit) {
                if ($scope.cvPaidDebit.sourceCollection.length > 0) {
                    var len = $scope.cvPaidDebit.sourceCollection.length;
                    for (var i = 0; i < len; i++) {
                        var rec = $scope.cvPaidDebit.sourceCollection[i];
                        if (rec.IsRefunded)
                            total += rec.ActualAmount;
                    }
                }
            }
            return total;
        };

        // -------------------------------------------------------------------------------------------------
        // CHEQUE Contact Search

        $scope.onContactSelected = function (contact) {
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

        // --------------------------------------------------------------------------------------------------------
        // PaidDebit DataGrid IsRefund or RoP_Pct  update
        $scope.cellEditEnded_PaidDebit = function (s, e) {
            if (s && e) {
                var row = e._rng._row;
                var col = e._rng._col;
                if (row > -1 && col > -1 && $scope.cvPaidDebit && $scope.dgColumns_PaidDebit) {
                    var header = s._cols[col]._hdr;
                    var lst = $filter('filter')($scope.dgColumns_PaidDebit, { header: header }, true);
                    if (lst.length > 0) {
                        var rec = $scope.cvPaidDebit.sourceCollection[row];
                        var binding = lst[0].binding;
                        if (binding == "IsRefunded") {
                            CheckHasClaimCase(rec);
                            UpdateActualAmount(s, rec);
                        } else if (binding == "RoP_Pct") {
                            CheckHasClaimCase(rec);
                            CalcRoPAmount(rec);
                            UpdateActualAmount(s, rec);
                        }
                    }
                }
            }

        };

        // Prompt Warning if this is approved claims detected.
        function CheckHasClaimCase(rec) {
            if ($scope.hasClaimCaseWarning == false) {
                if (rec.HasClaimCase) {
                    $scope.hasClaimCaseWarning = true;
                    var data = {
                        convert: true,
                        icon: 'warning',
                        title: 'msg_title_RefundPaidTransaction',
                        content: 'msg_msg_RoP_Refund_ApprovalClaim',
                        button1: 'btn_OK'
                    };
                    _service.promptMessageBox(data);
                }
            }
        };

        function CalcRoPAmount(rec) {

            // 2 decimal places
            var taxable_prem_amt = +(rec.TaxablePremiumAmount * rec.RoP_Pct / 100.0).toFixed(2);  
            var tax_amt = +(taxable_prem_amt * rec.PolicyTaxPercent / 100.0).toFixed(2);  
            var net = +((rec.Amount - rec.TaxAmount) * rec.RoP_Pct / 100.0).toFixed(2);
            var amt = +(net + tax_amt).toFixed(2);  

            // RoP_TaxablePremiumAmount
            rec.RoP_TaxablePremiumAmount = taxable_prem_amt;

            // RoP_TaxAmount
            rec.RoP_TaxAmount = tax_amt;

            // RoP_Amount
            rec.RoP_Amount = amt;
        };

        function UpdateActualAmount(s, rec) {

            // Update Actual Refund Amount Field
            rec.ActualAmount = (rec.IsRefunded) ? rec.RoP_Amount : 0.0;

            // Refresh datagrid 
            $scope.cvPaidDebit.refresh();
            s.refresh(true);

            // Refresh All Fields
            UpdateRefundPremiums();
        };

        // Update SubSelected fields : Amount, TaxablePremiumAmount, TaxAmount, PremiumDateFrom and PremiumDateTo
        function UpdateRefundPremiums() {

            if ($scope.SubSelected) {

                var amount = 0.00;
                var taxable_premium = 0.00;
                var tax = 0.00;
                var date_from = null;
                var date_to = null;

                if ($scope.cvPaidDebit) {
                    if ($scope.cvPaidDebit.sourceCollection.length > 0) {
                        var len = $scope.cvPaidDebit.sourceCollection.length;
                        for (var i = 0; i < len; i++) {
                            var rec = $scope.cvPaidDebit.sourceCollection[i];
                            if (rec.IsRefunded) {
                                amount += rec.RoP_Amount;
                                taxable_premium += rec.RoP_TaxablePremiumAmount;
                                tax += rec.RoP_TaxAmount;

                                if (date_from == null) {
                                    date_from = rec.PremiumDateFrom;
                                } else {
                                    if (date_from > rec.PremiumDateFrom)
                                        date_from = rec.PremiumDateFrom;
                                }

                                if (date_to == null) {
                                    date_to = rec.PremiumDateTo;
                                } else {
                                    if (date_to < rec.PremiumDateTo)
                                        date_to = rec.PremiumDateTo;
                                }

                            }
                        }
                    }
                }

                $scope.SubSelected.Amount = amount;
                $scope.SubSelected.TaxablePremiumAmount = taxable_premium;
                $scope.SubSelected.TaxAmount = tax;
                $scope.SubSelected.PremiumDateFrom = (date_from == null) ? $scope.today : date_from;
                $scope.SubSelected.PremiumDateTo = (date_to == null) ? $scope.today : date_to;
            }

        };

        // ---------------------------------------------------------------------------------------------------
        // Select All
        $scope.onClickSelectAll = function () {
            if ($scope.cvPaidDebit) {
                var len = $scope.cvPaidDebit.sourceCollection.length;
                for (var i = 0; i < len; i++) {
                    var rec = $scope.cvPaidDebit.sourceCollection[i];
                    rec.IsRefunded = true;
                    rec.ActualAmount = rec.RoP_Amount;
                }
                $scope.cvPaidDebit.refresh();
                UpdateRefundPremiums();
            }
        };

        // --------------------------------------------------------------------------------------------------
        // Reset All
        $scope.onClickResetAll = function (update) {
            if ($scope.cvPaidDebit) {
                var len = $scope.cvPaidDebit.sourceCollection.length;
                for (var i = 0; i < len; i++) {
                    var rec = $scope.cvPaidDebit.sourceCollection[i];
                    rec.IsRefunded = false;
                    rec.ActualAmount = 0.0;
                }
                $scope.cvPaidDebit.refresh();

                if (update)
                    UpdateRefundPremiums();
            }
        };

        // --------------------------------------------------------------------------------------------------
        // PaidDebit DataGrid ItemFormatter
        $scope.dgItemFormatter_PaidDebit = function (panel, r, c, cell) {
            if (panel.cellType == wijmo.grid.CellType.Cell) {
                var col = panel.columns[c];
                if (col._binding._path == 'IsRefunded') {
                    $(cell).addClass("grid-col-edit");
                } else if (col._binding._path == 'RoP_Pct') {
                    $(cell).addClass("grid-col-edit");
                }
            } else if (panel.cellType == wijmo.grid.CellType.ColumnHeader) {
                var col = panel.columns[c];
                if (col._binding._path == 'IsRefunded') {
                    $(cell).addClass("grid-col-edit-header");
                } else if (col._binding._path == 'RoP_Pct') {
                    $(cell).addClass("grid-col-edit-header");
                   
                }
            }
        };

        // ------------------------------------------------------------------------------------------------------
        // SLM OFS Customize
        $scope.menuItemFormatter = function (row) {
            var items = _service.cxtMenuItemFormatter($scope.cxtMnu, row);

            // Check selected Transaction whenever can submit CNR
            // e.g. CHEQUE, PV Status = Paid, and not CNR before.  (not IDX_INVOICETYPE_BENEFIT-CLAIMPAYMENT)
            if (row > -1) {
                var cv = $scope[$scope.cvItemsName];
                var rec = cv.items[row];
                var billingtype_key = GetBillingType_Key(rec.BillingType);
                var header = null;
                if ((rec.CNRBillingId == null) &&
                    (rec.OFS_PaymentMethod_lk === "IDX_OFSPAYMENTMETHOD_CHEQUE") &&
                    (rec.PaymentVoucherStatus_lk === "IDX_PAYMENTVOUCHERSTATUS_PAID") &&
                    (billingtype_key !== "IDX_INVOICETYPE_BENEFIT-CLAIMPAYMENT")) {

                    // append Seperator
                    header = _enum.cxtMenuHeader.seperator;
                    items.push({ header: header });

                    // append CNR Submission Menu item
                    var cnr_submission = _service.loadResourceString("popup_menuCNRSubmission");

                    if ($scope.partial_billing.perm.c == true) {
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
                    var data = {
                        convert: true,
                        clickAction1: "policybilling:request_cnr",
                        clickOption1: row,
                        icon: 'warning',
                        title: 'msg_title_CNR',
                        content: 'msg_msg_ConfirmCNR',
                        button1: 'btn_Yes',
                        button2: 'btn_No',
                        style_btn1: '',
                        style_btn2: ''
                    };
                    _service.promptMessageBox(data);

                    break;
            }
        };

        // ----------------------------------------------------------------------------------------------------
        // CNR
        $scope.isCNR = false;
        $scope.isChequeOK = true;

        $rootScope.$on("policybilling:request_cnr", function (s, e) {

            if (e > -1) {
                var rec = $scope.cvBilling.sourceCollection[e];
                var params = { billingId: rec.BillingId };

                _service.ajax('GET', $scope.url.appPath, $scope.mvcController, "CNRRecord", $scope.tokenHeader, params).then(function (data) {
                    if (data) {
                        if (data.isOK) {
                            if (data.data) {

                                // Data
                                $scope.operMode = _enum.CRUD.Create;

                                $scope.isCNR = true;

                                $scope.SubSelected = _service.parseDateFormat(data.data);

                                $scope.billingOptions = [{ key: 'cnr_billingid', value: rec.BillingId }];              // Insert CNR Billing Id into option

                                _service.showPopup($scope[$scope.editFormName]);

                               

                            }
                        } else {
                            _service.promptMessageBox(data);
                        }
                    }
                });
            }
        });

    }]);
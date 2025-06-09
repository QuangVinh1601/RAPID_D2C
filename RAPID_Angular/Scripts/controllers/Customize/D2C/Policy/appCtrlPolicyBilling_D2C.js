app.controller('appCtrlPolicyBilling_D2C', ['$filter', '$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($filter, $controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('appCtrlPolicyBilling', { $scope: $scope });

        // 1.9.4.0 (2018-5-31)  Bug fix : collectionView use "items" instead of "sourceCollection"

        // 2.2.1.0 (2022-1-14)  EII
        // 2.3.2.0 (2025-6-6)   BSOMPO
        if ($scope.client.toLowerCase() == "eii") {
            $scope.urlGetData = "PolicyBilling/GetData_EII";
        } else if ($scope.client.toLowerCase() == "bsompo") {
            $scope.urlGetData = "PolicyBilling/GetData_BSOMPO";
        }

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
                        case "IDX_INVOICETYPE_SUSPENSE-DEPOSIT":        // D2C
                            BillingTypeChanged_SuspenseDeposit();
                            break;
                        default:
                            $scope.SubSelected.PartialPremium = true;
                    }
                }

                // Refresh Edit form position at center.
                if ($scope.editFormName)
                    $scope[$scope.editFormName].invalidate(false);
            }
        };

        // 2.1.0 (2020-8-25)
        function GetBillingType_Key(value) {
            var key = null;
            if (value && $scope.lov_billingtype_all) {
                var lst = $filter('filter')($scope.lov_billingtype_all, function (x) {         // case insensitive
                    var ret = false;
                    if (x && value) {
                        if (x.value) {
                            ret = (x.value.toLowerCase() == value.toLowerCase());
                        }
                    }
                    return ret;
                });
                if (lst.length > 0)
                    key = lst[0].key;
            }
            return key;
        };

        // Suspense Deposit
        function BillingTypeChanged_SuspenseDeposit() {
            $scope.isEnabledPartialPremium = false;
            $scope.SubSelected.PartialPremium = true;        // Partial Premium
            ResetPremiumsZero();                             // Reset Premiums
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
            $scope.onClickResetAll(false);                   // Unselect All in Paid Debit Refund datagrid
        };

        // 2.2.1.0 (2022-2-11)      EII
        // Reset Premiums and Date From and Date To
        function ResetPremiumsZero() {
            $scope.SubSelected.Amount = 0.0;
            $scope.SubSelected.TaxablePremiumAmount = 0.0;
            $scope.SubSelected.TaxAmount = 0.0;
            $scope.SubSelected.PremiumDateFrom = $scope.today;
            $scope.SubSelected.PremiumDateTo = $scope.today;

            // 2.2.1.0 (2022-2-11)      EII
            if ($scope.client.toLowerCase() == "eii") {
                $scope.SubSelected.OriginalAmount = 0.0;
            }
        };

        // -------------------------------------------------------------------------------------------------
        // Total Refund Amount
        $scope.totalRefundAmount = function () {
            var total = 0.00;
            if ($scope.cvPaidDebit) {
                if ($scope.cvPaidDebit.items.length > 0) {
                    var len = $scope.cvPaidDebit.items.length;
                    for (var i = 0; i < len; i++) {
                        var rec = $scope.cvPaidDebit.items[i];
                        if (rec.IsRefunded)
                            total += rec.ActualAmount;
                    }
                }
            }
            return total;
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
                        var rec = $scope.cvPaidDebit.items[row];
                        var binding = lst[0].binding;
                        if (binding == "IsRefunded") {
                            UpdateActualAmount(s, rec);
                        }
                    }
                }
            }
        };

        function UpdateActualAmount(s, rec) {

            // Update Actual Refund Amount Field
            rec.ActualAmount = (rec.IsRefunded) ? rec.Amount : 0.0;

            // Refresh datagrid 
            if (typeof $scope.cvPaidDebit.refresh !== "undefined")        // 1.9.3.0 (2018-5-30)
                $scope.cvPaidDebit.refresh();
            s.refresh(true);

            // Refresh All Fields
            UpdateRefundPremiums();
        };

        // 2.2.1.0 (2022-2-11)      EII
        // Update SubSelected fields : Amount, TaxablePremiumAmount, TaxAmount, PremiumDateFrom and PremiumDateTo
        function UpdateRefundPremiums() {

            if ($scope.SubSelected) {

                var amount = 0.00;
                var taxable_premium = 0.00;
                var tax = 0.00;
                var date_from = null;
                var date_to = null;

                if ($scope.cvPaidDebit) {
                    if ($scope.cvPaidDebit.items.length > 0) {
                        var len = $scope.cvPaidDebit.items.length;
                        for (var i = 0; i < len; i++) {
                            var rec = $scope.cvPaidDebit.items[i];
                            if (rec.IsRefunded) {
                                amount += rec.Amount;
                                taxable_premium += rec.TaxablePremiumAmount;
                                tax += rec.TaxAmount;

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
                // 2.2.1.0 (2022-2-11)      EII
                if ($scope.client.toLowerCase() == "eii") {
                    $scope.SubSelected.OriginalAmount = amount;
                    $scope.updateAmounts_EII();         // 2.2.3.0 (2022-11-2)
                } else {
                    $scope.SubSelected.Amount = amount;
                    $scope.SubSelected.TaxablePremiumAmount = taxable_premium;
                    $scope.SubSelected.TaxAmount = tax;
                }

                $scope.SubSelected.PremiumDateFrom = (date_from == null) ? $scope.today : date_from;
                $scope.SubSelected.PremiumDateTo = (date_to == null) ? $scope.today : date_to;
                
            }

        };

        // 2.2.3.0 (2022-11-2)
        $scope.updateAmounts_EII = function () {
            if ($scope.SubSelected.EndorsementFee < 0)
                $scope.SubSelected.EndorsementFee = 0;
            $scope.SubSelected.Amount = $scope.SubSelected.OriginalAmount - $scope.SubSelected.EndorsementFee;
            if ($scope.SubSelected.Amount < 0)
                $scope.SubSelected.Amount = 0;
        };


        // ---------------------------------------------------------------------------------------------------
        // Select All
        $scope.onClickSelectAll = function () {
            if ($scope.cvPaidDebit) {
                var len = $scope.cvPaidDebit.items.length;
                for (var i = 0; i < len; i++) {
                    var rec = $scope.cvPaidDebit.items[i];
                    rec.IsRefunded = true;
                    rec.ActualAmount = rec.Amount;
                }
                if (typeof $scope.cvPaidDebit.refresh !== "undefined")        // 1.9.3.0 (2018-5-30)
                    $scope.cvPaidDebit.refresh();
                UpdateRefundPremiums();
            }
        };

        // --------------------------------------------------------------------------------------------------
        // Reset All
        $scope.onClickResetAll = function (update) {
            if ($scope.cvPaidDebit) {
                var len = $scope.cvPaidDebit.items.length;
                for (var i = 0; i < len; i++) {
                    var rec = $scope.cvPaidDebit.items[i];
                    rec.IsRefunded = false;
                    rec.ActualAmount = 0.0;
                }
                if (typeof $scope.cvPaidDebit.refresh !== "undefined")        // 1.9.3.0 (2018-5-30)
                    $scope.cvPaidDebit.refresh();

                if (update)
                    UpdateRefundPremiums();
            }
        };

        // ----------------------------------------------------------------------------------------------
        // 2.0.3.0 (2018-11-16)
        // Partial Premium Change
        $scope.isEnabledPartialPremium = false;

        // 2.1.0 (2020-8-25)
        $scope.onPartialPremiumChanged = function () {
            if ($scope.isEnabledPartialPremium && $scope.SubSelected && $scope.lov_billingtype_all) {
                var value = $scope.SubSelected.BillingType;
                var lst = $filter('filter')($scope.lov_billingtype_all, function (x) {         // case insensitive
                    var ret = false;
                    if (x && value) {
                        if (x.value) {
                            ret = (x.value.toLowerCase() == value.toLowerCase());
                        }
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

        // --------------------------------------------------------------------------------------------------
        // 2.2.1.0 (2022-2-16)      EII
        $scope.onChangeBankCode = function () {
            if ($scope.SubSelected && $scope.lov_available_banks) {
                var value = $scope.SubSelected.BankCodeValue;
                var lst = $filter('filter')($scope.lov_available_banks, function (x) {         // case insensitive
                    var ret = false;
                    if (x && value) {
                        if (x.value) {
                            ret = (x.value.toLowerCase() == value.toLowerCase());
                        }
                    }
                    return ret;
                });
                if (lst.length > 0) {
                    $scope.SubSelected.BankCode = lst[0].BankCode;
                    $scope.SubSelected.BranchCode = lst[0].BankName;
                }
            }
        };

    }]);
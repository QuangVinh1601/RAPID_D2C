app.controller('appCtrlPolicy_SLM', ['$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function ($filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('appCtrlPolicy', { $scope: $scope });


        // ---------------------------------------------------------------------------------------------------------
        // SLM Version Customization

        $scope.prorata = {
            inProgress: false,
            paymentFreq: null,
            changeDate: null,
            result: null
        };
        $scope.isUpdatingPurgeAccountNum = false;

        // ---------------------------------------------------------------------------------------------------------
        // Check whenever EffDateMsg popup
        $scope.checkEffDatePopup = function (newVal, oldVal) {
            // SLM
            // Excluding Correspondence Type and ePolicyFulfillmemt
            if ($scope.isByPassEffDateMsg == true && 
                angular.equals(newVal.CorrespondenceType, oldVal.CorrespondenceType) && 
                angular.equals(newVal.ePolicyFulfillment, oldVal.ePolicyFulfillment)) {
                $scope.isByPassEffDateMsg = false;
            }
        };


        // ----------------------------------------------------------------------------------------------------------
        $scope.initStageCustomize = function () {

            $scope.isBackBenefitLevel = false;
            $scope.isBackPaymentFreq = false;

            $scope.isEnabled.forceToCancel = false;
            $scope.isRecalcPrem = false;
            $scope.lst_prem = [];

            $scope.isByPassEffDateMsg = true;

            // close expanders if they are open.
            $scope.closeExpanders();

            // hide Premium Waived box
            $scope.enabledPremWaived(false);


            // SLM Customize
            $scope.isUpdatingPurgeAccountNum = false;
        };


        // --------------------------------------------------------------------------------------------------------
        // Payment Frequency Changed
        $scope.changePaymentFrequency = function (newVal, oldVal) {
            if (!$scope.isBackPaymentFreq) {
                IsShowProRata();
            }
        };


        // --------------------------------------------------------------------------------------------------------
        // Account Number Changed
        $scope.changeAccountNumber = function (newVal, oldVal) {
            EditPurgeAccountNumber($scope.editItem.oldVal.AccountType);
        };


        // -------------------------------------------------------------------------------------------------------
        // Account Type Changed
        $scope.changeAccountType = function (newVal, oldVal) {
            EditPurgeAccountType($scope.editItem.oldVal.AccountType, oldVal.AccountType, newVal.AccountType);
        };


        // ---------------------------------------------------------------------------------------------------------
        // 1)  Prorata Calculation
        function IsShowProRata() {
            $http({
                method: 'POST',
                url: 'Policy/IsShowProRata',
                headers: $scope.tokenHeader,
                data: {
                    pol_status_key: $scope.Selected.Status_LookupKey,
                    pf_prev: $scope.editItem.oldVal.PaymentFrequency,
                    pf_curr: $scope.Selected.PaymentFrequency
                }
            }).then(function (response) {
                if (response.data.isOK) {
                    $scope.prorata = {
                        inProgress: true,
                        paymentFreq: $scope.Selected.PaymentFrequency,
                        changeDate: $scope.Selected.PaidToDate,
                        result: null
                    };
                    ProRataCalc();
                    _service.showPopup($scope.dialogs.prorataCalc);
                }

            }, function (response) {

            });


        }

        function ProRataCalc() {

            $scope.prorata.result = _service.loadResourceString("pro_rata_calc_inprogress");

            $http({
                method: 'POST',
                url: 'Policy/ProRataCalc',
                headers: $scope.tokenHeader,
                data: { rec: $scope.Selected, change_date: $scope.prorata.changeDate }
            }).then(function (response) {
                if (response.data) {
                    $scope.prorata.inProgress = false;
                    $scope.prorata.result = response.data.result;
                }

            }, function (response) {

            });
        }

        $scope.onClickProRataCancel = function () {
            _service.hidePopup($scope.dialogs.prorataCalc);
        };

        $scope.onClickProRataCalc = function () {
            ProRataCalc();
        };


        // 2) Purge Account Type 
        function EditPurgeAccountType(acc_type, acc_type_prev, acc_type_curr) {
            if (!$scope.isUpdatingPurgeAccountNum) {
                $http({
                    method: 'POST',
                    url: 'Policy/CheckPurgeAccountType',
                    headers: $scope.tokenHeader,
                    data: {
                        acc_type: acc_type,
                        acc_type_prev: acc_type_prev,
                        acc_type_curr: acc_type_curr
                    }
                }).then(function (response) {
                    var data = response.data;
                    if (!data.isOK) {
                        _service.promptMessageBox(data);
                        $scope.isUpdatingPurgeAccountNum = true;
                    }
                }, function (response) {

                });
            }
        }


        // 3) Purge Account Number
        function EditPurgeAccountNumber(acc_type) {
            if (!$scope.isUpdatingPurgeAccountNum) {
                $http({
                    method: 'POST',
                    url: 'Policy/CheckPurgeAccountType',
                    headers: $scope.tokenHeader,
                    data: {
                        acc_type: acc_type
                    }
                }).then(function (response) {
                    var data = response.data;
                    if (!data.isOK) {
                        _service.promptMessageBox(data);
                        $scope.isUpdatingPurgeAccountNum = true;
                    }
                }, function (response) {

                });
            }
        }

    }]);
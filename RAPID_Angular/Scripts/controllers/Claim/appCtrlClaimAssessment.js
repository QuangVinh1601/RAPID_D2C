app.controller('appCtrlClaimAssessment', ['$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubEditForm', { $scope: $scope });

        $scope.ClaimAssessment = [];

        $scope.perm = $scope.partial_assm.perm;      // Permission

        // -------------------------------------------------------------------------------------------------------
        // Get Data 
        $scope.eventGetData = "claimassessment:getdata";
        $scope.urlGetData = "ClaimAssessment/GetData";      // 2.1.0 (2020-9-21)
        $scope.cvItemName = "ClaimAssessment";          // Refer to CollectionView key

        $scope.master_index_key = "ClaimId";
        $scope.index_key = "AssessmentId";


        // -----------------------------------------------------------------------------------------------------
        // Service Request

        // Update
        $scope.urlUpdate = "ClaimAssessment/Update";

        // Cancel
        $scope.eventCancel = "claimassessment:cancel";


        // -------------------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();

        // -------------------------------------------------------------------------------------------------------
        // Value Changed Customize 
        $scope.valueChangedCustomize = function (newVal, oldVal) {
           
            // ----------------------------------------------------------------------------------------------------
            // Number of Month of Premium
            if (!angular.equals(newVal.NumPremiumDeductedMonth, oldVal.NumPremiumDeductedMonth)) {
                $scope.onNumPremMonthChanged();
            }

        }

        // ------------------------------------------------------------------------------------------------------
        // Premium Refund/Deducted Radio Button Group
        $scope.onCheckedRbGroup = function (value) {
            if ($scope.ClaimAssessment) {
                var rec = $scope.ClaimAssessment;
                if (value === "rbNone") {
                    rec.rbNone = true;
                    rec.rbDeductPrem = false;
                    rec.rbRefundPrem = false;
                    rec.IsRefundPremium = false;
                    rec.IsDeductedPremium = false;
                    rec.NumPremiumDeductedMonth = 0;
                    rec.TotalDeductedPremium = 0.0;
                    rec.TotalRefundPremium = 0.0;
                } else if (value === "rbDeductPrem") {
                    rec.rbNone = false;
                    rec.rbDeductPrem = true;
                    rec.rbRefundPrem = false;
                    rec.IsRefundPremium = false;
                    rec.IsDeductedPremium = true;
                    rec.NumPremiumDeductedMonth = 0;
                    rec.TotalDeductedPremium = 0.0;
                    rec.TotalRefundPremium = 0.0;
                } else if (value === "rbRefundPrem") {
                    rec.rbNone = false;
                    rec.rbDeductPrem = false;
                    rec.rbRefundPrem = true;
                    rec.IsRefundPremium = true;
                    rec.IsDeductedPremium = false;
                    rec.NumPremiumDeductedMonth = 0;
                    rec.TotalDeductedPremium = 0.0;
                    rec.TotalRefundPremium = 0.0;
                }
            }
        }

        // ------------------------------------------------------------------------------------------------------
        // Number of Month of Prem
        $scope.onNumPremMonthChanged = function () {
            if ($scope.ClaimAssessment) {
                var rec = $scope.ClaimAssessment;
                if (rec.GrossPremium) {
                    if (rec.IsDeductedPremium === true && rec.IsRefundPremium === false) {
                        rec.TotalRefundPremium = 0.0;
                        rec.TotalDeductedPremium = +(+(rec.GrossPremium).toFixed(2) * rec.NumPremiumDeductedMonth).toFixed(2);
                    } else if (rec.IsDeductedPremium === false && rec.IsRefundPremium === true) {
                        rec.TotalDeductedPremium = 0.0;
                        rec.TotalRefundPremium = +(+(rec.GrossPremium).toFixed(2) * rec.NumPremiumDeductedMonth).toFixed(2);
                    } else {
                        rec.TotalRefundPremium = 0.0;
                        rec.TotalDeductedPremium = 0.0;
                    }
                }

                // Update Final Amount Payable
                $scope.onAmountPayableChanged();
            }
        };
        
        // ------------------------------------------------------------------------------------------------------
        // Change Total Deducted / Total Refund Premium / Approved Amount
        $scope.onAmountPayableChanged = function () {
            if ($scope.ClaimAssessment) {
                var rec = $scope.ClaimAssessment;

                // Prevent from non-numeric values
                if (isNaN(rec.ApprovedAmountPayable))
                    rec.ApprovedAmountPayable = 0.0;
                if (isNaN(rec.TotalDeductedPremium))
                    rec.TotalDeductedPremium = 0.0;
                if (isNaN(rec.TotalRefundPremium))
                    rec.TotalRefundPremium = 0.0;

                // Final Amount Payable
                rec.FinalAmountPayable = +(rec.ApprovedAmountPayable - rec.TotalDeductedPremium + rec.TotalRefundPremium).toFixed(2);

            }
        };

        // -------------------------------------------------------------------------------------------------------
        // Assessment Status Change
        $scope.onAssessmentStatusChanged = function () {
            // Customize per project.
        };


        // --------------------------------------------------------------------------------------------------------
        // CONFIRM

        // 2.1.0.0 (2020-9-21)
        $scope.onClickConfirm = function () {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            var data = {
                rec1: _service.encryptRecordFields($scope[$scope.cvItemName]),      // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: $scope.editItem.options
            };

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


        // ------------------------------------------------------------------------------------------------------
        // CallBack Action
        // 2.1.0.0 (2020-9-21)
        $scope.callback_Action = function (data) {
            if (!data.isOK) {
                if (data.isDetectChanged) {
                    //if (data.selected)
                    //    _service.updateMasterSelected($scope, $scope.parent, data.selected);
                    if (data.rec) {
                        var rec = _service.parseDateFormat(_service.decryptRecordFields(data.rec));     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                        $scope.ClaimAssessment = rec;
                        $scope.editItem.oldVal = rec;
                        $scope.isEnabled = {
                            confirm: false,
                            cancel: true
                        };
                    }
                }
                _service.promptMessageBox(data);
            } else {
                var params = {};
                params[$scope.master_index_key] = $scope.Selected[$scope.master_index_key];
                $scope.getData(params);

                if (data.selected)
                    _service.updateMasterSelected($scope, $scope.parent, _service.decryptRecordFields(data.selected));  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                _service.initStage($scope, $scope.parent);

                $scope.editItem.options = [];       // 2.1.0.0 (2020-9-21)

                $scope.operMode = _enum.CRUD.Read;
            }
        };

    }]);

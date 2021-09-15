app.controller('appCtrlClaimAssessment_SLM', ['$filter', '$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($filter, $controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('appCtrlClaimAssessment', { $scope: $scope });

        // ------------------------------------------------------------------------------------------------------
        // SLM
        $scope.isReadOnly = function () {
            var ret = false;
            if ($scope.ClaimAssessment) {
                var statuses = ["IDX_CLAIMASSESSMENTSTATUS_APPROVED",
                                "IDX_CLAIMASSESSMENTSTATUS_DECLINED",
                                "IDX_CLAIMASSESSMENTSTATUS_EX-GRATIA"];
                ret = _service.contains(statuses, $scope.ClaimAssessment.AssessmentStatus_LookupKey);
            }
            return ret;
        };

        $scope.onFundValueChanged = function () {
            if ($scope.ClaimAssessment) {
                var rec = $scope.ClaimAssessment;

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

        $scope.isTotalFundEqual = function () {
            var ret = true;
            if ($scope.ClaimAssessment) {
                //var total_fund = +($scope.ClaimAssessment.Total_Fund).toFixed(2);
                //var final_amount_payable = +($scope.ClaimAssessment.FinalAmountPayable).toFixed(2);

                var total_fund = $scope.ClaimAssessment.Total_Fund;
                var final_amount_payable = $scope.ClaimAssessment.FinalAmountPayable;
                ret = (total_fund == final_amount_payable);
            }
            return ret;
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


                // -------------------------------------------------------------------------------------------------
                // SLM 
                if (!isNaN(rec.FinalAmountPayable) && !isNaN(rec.Total_Fund)) {
                    if ((rec.FinalAmountPayable !== rec.Total_Fund) && !$scope.isReadOnly()) {
                        rec.Tabarru_Fund = rec.FinalAmountPayable;
                        rec.PA_Fund = 0.0;
                        rec.ShareHolder_Fund = 0.0;
                        rec.Total_Fund = rec.FinalAmountPayable;
                    }
                }

            }
        };

        // -------------------------------------------------------------------------------------------------------
        // Assessment Status Change
        $scope.onAssessmentStatusChanged = function () {
            if ($scope.ClaimAssessment) {
                var rec = $scope.ClaimAssessment;
                var statuses = ["IDX_CLAIMASSESSMENTSTATUS_APPROVED",
                                "IDX_CLAIMASSESSMENTSTATUS_DECLINED",
                                "IDX_CLAIMASSESSMENTSTATUS_EX-GRATIA"];
                var key = GetAssessmentStatus_Key(rec.AssessmentStatus);
                if (_service.contains(statuses, key)) {
                    // Set Assessment Start Date and End Date as Today if they are NULL
                    if (!rec.StartDate)
                        rec.StartDate = $scope.today;
                    if (!rec.EndDate)
                        rec.EndDate = $scope.today;
                }
            }
        };

        function GetAssessmentStatus_Key(value) {
            var key = null;
            if (value && $scope.lov_assessmentstatus) {
                var lst = $filter('filter')($scope.lov_assessmentstatus, { value: value }, true);
                if (lst.length > 0)
                    key = lst[0].key;
            }
            return key;
        };


    }]);
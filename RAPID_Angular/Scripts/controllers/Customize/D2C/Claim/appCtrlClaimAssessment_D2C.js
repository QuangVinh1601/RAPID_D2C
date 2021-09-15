app.controller('appCtrlClaimAssessment_D2C', ['$filter', '$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($filter, $controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('appCtrlClaimAssessment', { $scope: $scope });


        // -------------------------------------------------------------------------------------------------------
        // Assessment Status Change
        $scope.onAssessmentStatusChanged = function () {
            if ($scope.ClaimAssessment) {
                var rec = $scope.ClaimAssessment;
                var statuses1 = ["IDX_CLAIMASSESSMENTSTATUS_APPROVED",
                                 "IDX_CLAIMASSESSMENTSTATUS_REJECT",
                                 "IDX_CLAIMASSESSMENTSTATUS_EX-GRATIA"];
                var key = GetAssessmentStatus_Key(rec.AssessmentStatus);
                if (_service.contains(statuses1, key)) {
                    // Set Assessment Start Date and End Date as Today if they are NULL
                    if (!rec.StartDate)
                        rec.StartDate = $scope.today;
                    if (!rec.EndDate)
                        rec.EndDate = $scope.today;
                    // 1.2.3.96  (2012-9-18)   Set Claim Note Empty is Aprroved
                    // 1.2.3.104 (2012-11-19)  Claim Note is kept to be enabled regardless of assessment status
                    if (key !== "IDX_CLAIMASSESSMENTSTATUS_REJECT") {
                        rec.AssessmentDeclineReason = GetDeclineReason_Value("IDX_CLAIMDECLINEREASON_NULL");
                    }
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

        function GetDeclineReason_Value(key) {
            var value = null;
            if (key && $scope.lov_declinereason) {
                var lst = $filter('filter')($scope.lov_declinereason, { key: key }, true);
                if (lst.length > 0)
                    value = lst[0].value;
            }
            return value;
        }


        // ---------------------------------------------------------------------------------------------------------
        // 2.1.2.0 (2021-3-19)
        $scope.isReadOnly = function () {
            var ret = false;
            if ($scope.ClaimAssessment) {
                var statuses = ["IDX_CLAIMASSESSMENTSTATUS_APPROVED",
                                "IDX_CLAIMASSESSMENTSTATUS_DECLINED",
                                "IDX_CLAIMASSESSMENTSTATUS_EX-GRATIA"];
                ret = _service.contains(statuses, $scope.ClaimAssessment.AssessmentStatus_LookupKey);
            }
            //if ($scope.client.toLowerCase() == 'bsompo') {
            //    if ($scope.ClaimAssessment) {
            //        var statuses = ["IDX_CLAIMASSESSMENTSTATUS_APPROVED",
            //                        "IDX_CLAIMASSESSMENTSTATUS_DECLINED",
            //                        "IDX_CLAIMASSESSMENTSTATUS_EX-GRATIA"];
            //        ret = _service.contains(statuses, $scope.ClaimAssessment.AssessmentStatus_LookupKey);
            //    }
            //}
            return ret;
        };


    }]);
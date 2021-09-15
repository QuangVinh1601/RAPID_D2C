app.controller('appCtrlPolicyBeneficiary_D2C', ['$filter', '$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($filter, $controller, $scope, $rootScope, $http, $compile, _enum, _service)  {
        $controller('appCtrlPolicyBeneficiary', { $scope: $scope });


        // ----------------------------------------------------------------------------------------------------------------------------
        // 2.0.6.0 (2019-3-21)   BSOMPO  If Change Beneficiary Type to Trustee, then enforce Benef % to ZERO 
        $scope.onBeneficiaryTypeChange = function () {
            if ($scope.SubSelected) {
                if ($scope.client.toLowerCase() == "bsompo" &&
                    $scope.getBeneficiaryTypeKey($scope.SubSelected.BeneficiaryType) == "IDX_BENEFICIARYTYPE_TRUSTEE" &&
                    $scope.partial_beneficiary.perm.u) {
                    $scope.SubSelected.Percentage = 0.0;
                }
            }
        };

        // 2.0.6.0 (2019-3-21) BSOMPO If Change Beneficiary Type to Trustee, then Benef % widget disabled
        $scope.isEnableBenefPerct = function () {
            var ret = true;
            if ($scope.SubSelected) {
                if ($scope.client.toLowerCase() == "bsompo" &&
                    $scope.getBeneficiaryTypeKey($scope.SubSelected.BeneficiaryType) == "IDX_BENEFICIARYTYPE_TRUSTEE" &&
                    $scope.partial_beneficiary.perm.u) {
                    ret = false;
                }
            }
            return ret;
        };

    }]);

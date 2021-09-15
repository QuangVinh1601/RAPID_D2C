app.controller('appCtrlPolicyBeneficiary_SLM', ['$filter', '$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($filter, $controller, $scope, $rootScope, $http, $compile, _enum, _service)  {
        $controller('appCtrlPolicyBeneficiary', { $scope: $scope });

        // ----------------------------------------------------------------------------------------------
        // SLM

        // Group Edit Mode
        $scope.doRequestAddNew_Grp = function () {
            var params = { policyId: $scope.Selected.PolicyId };
            _service.ajax('GET', $scope.url.appPath, $scope.mvcController, "GrpEditInit", $scope.tokenHeader, params).then(function (data) {
                if (data) {
                    if (data.lov_beneficiarytype)
                        $scope.lov_beneficiarytype = data.lov_beneficiarytype;
                    if (!data.isOK) {
                        data.clickAction1 = "policybeneficiary:request_addnew:grp_edit";
                        data.clickOption1 = null;
                        _service.promptMessageBox(data);
                    } else
                        $scope.showEdit_Beneficiary_GrpEdit();
                }
            });
        };

        $scope.$on("policybeneficiary:request_addnew:grp_edit", function (s, e) {
            $scope.showEdit_Beneficiary_GrpEdit();
        });




    }]);

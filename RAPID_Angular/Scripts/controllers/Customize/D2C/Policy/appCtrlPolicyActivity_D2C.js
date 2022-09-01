app.controller('appCtrlPolicyActivity_D2C', ['$controller', '$scope', function ($controller, $scope) {
    $controller('appCtrlPolicyActivity', { $scope: $scope });

    // ----------------------------------------------------------------------------------------------------
    // 2.0.10.0 (2019-12-2)    BSOMPO
    // 2.2.2.0  (2022-8-18)    EII
    if ($scope.client) {
        if ($scope.client.toLowerCase() == "bsompo") {
            $scope.urlGetData = "PolicyActivity/GetData_BSOMPO";
        } else if ($scope.client.toLowerCase() == "eii") {
            $scope.urlGetData = "PolicyActivity/GetData_EII";
        }
    }
    

}]);

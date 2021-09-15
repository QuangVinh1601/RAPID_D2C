app.controller('appCtrlPolicyActivity_D2C', ['$controller', '$scope', function ($controller, $scope) {
    $controller('appCtrlPolicyActivity', { $scope: $scope });

    // ----------------------------------------------------------------------------------------------------
    // 2.0.10.0 (2019-12-2)    BSOMPO
    if ($scope.client) {
        if ($scope.client.toLowerCase() == "bsompo") {
            $scope.urlGetData = "PolicyActivity/GetData_BSOMPO";
        }
    }
    

}]);

app.controller('appCtrlPolicyTransaction_D2C', ['$controller', '$scope', function ($controller, $scope) {
    $controller('appCtrlPolicyTransaction', { $scope: $scope });

    // 2.2.1.0 (2022-1-14)  EII
    if ($scope.client.toLowerCase() == "eii") {
        $scope.urlGetData = "PolicyTransaction/GetData_EII";
    }


}]);

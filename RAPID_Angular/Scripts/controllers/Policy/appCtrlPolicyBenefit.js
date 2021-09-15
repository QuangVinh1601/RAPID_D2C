
'use strict';

app.controller('appCtrlPolicyBenefit', ['$controller', '$scope', '$compile', function ($controller, $scope, $compile) {
    $controller('baseCtrlSubDataGrid', { $scope: $scope });


    $scope.cvBenefit = [];          // WC 2021-5-4 

    $scope.dgSetup = {
        height: "275px",
        selMode: "Row"
    };

    // ----------------------------------------------------------------------------------------------------------------------
    // Get Data
    $scope.eventGetData = "policybenefit:getdata";
    $scope.urlGetData = "PolicyBenefit/GetData";
    $scope.cvItemsName = "cvBenefit";

    // ----------------------------------------------------------------------------------------------
    // Init Event Listener
    $scope.initEvtListener();

}]);


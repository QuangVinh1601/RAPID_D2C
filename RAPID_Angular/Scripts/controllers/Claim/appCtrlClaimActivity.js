'use strict';


app.controller('appCtrlClaimActivity', ['$controller', '$scope', '$compile', function ($controller, $scope, $compile) {
    $controller('baseCtrlSubDataGrid', { $scope: $scope });


    $scope.showButtons = false;




    $scope.cvActivity = [];

    $scope.dgSetup = {
        height: "275px",
        selMode: "Row"
    };





    // ----------------------------------------------------------------------------------------------------------------------
    // Get Data
    $scope.eventGetData = "claimactivity:getdata";
    $scope.urlGetData = "ClaimActivity/GetData";
    $scope.cvItemsName = "cvActivity";

    // ----------------------------------------------------------------------------------------------
    // Init Event Listener
    $scope.initEvtListener();

}]);

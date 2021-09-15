'use strict';


app.controller('appCtrlProductClaimSetup', ['$controller', '$scope', '$compile', function ($controller, $scope, $compile) {
    $controller('baseCtrlSubDataGrid', { $scope: $scope });



    $scope.cvClaimSetup = [];

    $scope.dgSetup = {
        height: "200px",
        selMode: "Row"
    };



    // ----------------------------------------------------------------------------------------------------------------------
    // Get Data
    $scope.eventGetData = "productclaimsetupdetails:getdata";
    $scope.urlGetData = "ProductClaimClaimSetup/GetData";
    $scope.cvItemsName = "cvClaimSetup";


    $scope.master_index_key = "BenefitLevelId";
    $scope.index_key = "BenefitCodeClaimId";


    // ----------------------------------------------------------------------------------------------------------------------
    // Clean Data
    $scope.$on("productclaimsetupdetails:cleandata", function (s, e) {
        $scope.getData_Clean();
    });

    // ----------------------------------------------------------------------------------------------
    // Init Event Listener
    $scope.initEvtListener();

}]);

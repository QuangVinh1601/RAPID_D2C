app.controller('appCtrlContactBillings', ['$controller', '$scope', function ($controller, $scope) {
    $controller('baseCtrlSubDataGrid', { $scope: $scope });


    $scope.cvBilling = [];

    $scope.dgSetup = {
        height: "300px",
        selMode: "Row"
    };

    $scope.eventGetData = "contactbillings:getdata";
    $scope.urlGetData = "ContactBillings/GetData";
    $scope.cvItemsName = "cvBilling";

    // ----------------------------------------------------------------------------------------------
    // Init Event Listener
    $scope.initEvtListener();



}]);



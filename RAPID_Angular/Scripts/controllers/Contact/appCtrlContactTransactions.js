app.controller('appCtrlContactTransactions', ['$controller', '$scope', function ($controller, $scope) {
    $controller('baseCtrlSubDataGrid', { $scope: $scope });     


    $scope.cvTransaction = [];

    $scope.dgSetup = {
        height: "300px",
        selMode: "Row"
    };

    $scope.eventGetData = "contacttransactions:getdata";
    $scope.urlGetData = "ContactTransactions/GetData";
    $scope.cvItemsName = "cvTransaction";

    // ----------------------------------------------------------------------------------------------
    // Init Event Listener
    $scope.initEvtListener();



}]);




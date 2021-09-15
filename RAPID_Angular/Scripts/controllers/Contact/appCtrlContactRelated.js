app.controller('appCtrlContactRelated', ['$controller', '$scope', function ($controller, $scope) {
    $controller('baseCtrlSubDataGrid', { $scope: $scope });


    $scope.cvRelatedContact = [];

    $scope.dgSetup = {
        height: "300px",
        selMode: "Row"
    };

    $scope.eventGetData = "contactrelated:getdata";
    $scope.urlGetData = "ContactRelated/GetData";
    $scope.cvItemsName = "cvRelatedContact";

    // ----------------------------------------------------------------------------------------------
    // Init Event Listener
    $scope.initEvtListener();



}]);



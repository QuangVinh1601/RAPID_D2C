app.controller('appCtrlContactActivities', ['$controller', '$scope', function ($controller, $scope) {
    $controller('baseCtrlSubDataGrid', { $scope: $scope });


    $scope.cvActivities = [];

    $scope.dgSetup = {
        height: "300px",
        selMode: "Row"
    };

    $scope.eventGetData = "contactactivities:getdata";
    $scope.urlGetData = "ContactActivities/GetData";
    $scope.cvItemsName = "cvActivities";

    // ----------------------------------------------------------------------------------------------
    // Init Event Listener
    $scope.initEvtListener();



}]);


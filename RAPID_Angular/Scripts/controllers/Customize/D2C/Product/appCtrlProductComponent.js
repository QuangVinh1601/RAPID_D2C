app.controller('appCtrlProductComponent', ['$controller', '$scope', function ($controller, $scope) {
    $controller('baseCtrlSubDataGrid', { $scope: $scope });


    $scope.cvProductComponent = [];

    $scope.dgSetup = {
        height: "300px",
        selMode: "Row"
    };



    //$scope.operMode = _enum.CRUD.Read;

    $scope.mvcController = "ProductComponent";

    $scope.eventGetData = "productcomponent:getdata";
    $scope.urlGetData = "ProductComponent/GetData";
    $scope.cvItemsName = "cvProductComponent";

    // ----------------------------------------------------------------------------------------------
    // Init Event Listener
    $scope.initEvtListener();



}]);

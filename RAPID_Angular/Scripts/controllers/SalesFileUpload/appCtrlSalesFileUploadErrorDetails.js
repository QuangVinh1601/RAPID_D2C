


app.controller('appCtrlSalesUploadErrorDetails', ['$controller','$scope', '$rootScope', '$http', '$compile', '_service', '_enum',
    function ($controller, $scope, $rootScope, $http, $compile, _service, _enum) {
    $controller('baseCtrlSubDataGrid', { $scope: $scope });


        $scope.cvSalesUploadErrorDetails = [];

        $scope.dgSetup = {
            height: "275px",
            selMode: "Row"
        };
    

        // ----------------------------------------------------------------------------------------------------------------------
        // Get Data
        $scope.eventGetData = "salesfileuploaderrordetails:getdata";
        $scope.urlGetData = "SalesFileUploadErrorDetails/GetData";
        $scope.cvItemsName = "cvSalesUploadErrorDetails";


        // ---------------------------------------------------------------------------------------------------------------------
        // ItemFormatter
        $scope.dgItemFormatter = function (panel, r, c, cell) {
            if (panel.cellType == wijmo.grid.CellType.Cell) {
                var col = panel.columns[c];
                if (col._binding._path == 'ErrorMessage') {
                    $(cell).addClass("text-danger");
                }
            }
        }

        // ---------------------------------------------------------------------------------------------------------------------
        // CellEditEnding
        $scope.cellEditEnding = function (s, e) {
            e.cancel = true;        // Not Save any edit
        };


        //// ---------------------------------------------------------------------------------------------------------------------
        //// CallBack GetData  (easy for customize)
        //$scope.callback_GetData = function (response, option, option2) {
           
        //    // Fetch Data to related CollectionView
        //    var data = _service.parseDateFormat(response.data);
        //    $scope.cvSalesUploadErrorDetails = new wijmo.collections.CollectionView(data);

        //    //// If there is error message record , turn text color of the tab
        //    //var tab = document.querySelector("#a_tab_error");
        //    //if (tab) {
        //    //    if ($scope.cvSalesUploadErrorDetails.sourceCollection.length > 0) {
        //    //        tab.addClass("tab-error-with-span");
        //    //    } else {
        //    //        tab.removeClass("tab-error-with-span");
        //    //    }
        //    //}


        //};

       


        // ---------------------------------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();

}]);
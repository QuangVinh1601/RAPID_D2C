app.controller('appCtrlPolicyTakafulAllocation', ['$controller', '$scope', '_service',
    function ($controller, $scope, _service) {
    $controller('baseCtrlSubDataGrid', { $scope: $scope });


    $scope.cvTakaful = [];

    $scope.dgSetup = {
        height: "275px",
        selMode: "Row"
    };

    $scope.eventGetData = "policytakaful:getdata";
    $scope.urlGetData = "PolicyTakaful/GetData";
    $scope.cvItemsName = "cvTakaful";

    $scope.master_index_key = "PolicyId";
    $scope.index_key = "TakafulAllocationId";

    // ----------------------------------------------------------------------------------------------
    // Init Event Listener
    $scope.initEvtListener();


    // -------------------------------------------------------------------------------------------------------
    // ItemFormatter
    // Use "ItemFormatter"  better than by CellTemplate
    $scope.dgItemFormatter = function (panel, r, c, cell) {
        //if (panel.cellType == wijmo.grid.CellType.Cell) {
        //    var nullable = ["TabarruChargeAmount",
        //                   "WakalahChargeAmount",
        //                   "ParticipantAmount"];
        //    var col = panel.columns[c];
        //    var path = col._binding._path;
        //    if ( _service.contains(nullable, path)) {
        //        if (_service.isNullOrWhitespace(cell.innerText)) {
        //            cell.innerText = "0.00";
        //        }
              
        //    }
        //}
    };


}]);


app.controller('appCtrlPolicyBenefit_BSOMPO', ['_service', '$controller', '$scope', '$compile', function (_service,$controller, $scope, $compile) {
    $controller('appCtrlPolicyBenefit', { $scope: $scope });


    $scope.urlGetData = "PolicyBenefit/GetData_BSOMPO";
    $scope.ncr_amt = null;
    $scope.anv_date = null;

    $scope.getData_Clean = function () {
        $scope.cvBenefit = [];
        $scope.ncr_amt = null;
        $scope.anv_date = null;
    };

    $scope.callback_GetData = function (response, option, option2) {

        // Fetch Data to related CollectionView
        var data = _service.parseDateFormat(response.data);
        if (data) {
            if(data.lst)
                $scope.cvBenefit = new wijmo.collections.CollectionView(data.lst);
            if (data.ncr_amt)
                $scope.ncr_amt = data.ncr_amt;
            if (data.anv_date)
                $scope.anv_date = data.anv_date;
        }


        // Highlight back to previous item in the datagrid.
        if (option != undefined) {
            if (option !== null && $scope.dgCtrlName !== null && $scope.cvItemsName !== null) {
                _service.selectGridRecordByIdx($scope[$scope.dgCtrlName], $scope[$scope.cvItemsName], option);
            }
        }
    };
    
    // -----------------------------------------------------------------------------------------------
    // ItemFormatter
    // Use "ItemFormatter"  better than by CellTemplate
    $scope.dgItemFormatter = function (panel, r, c, cell) {
        if (panel.cellType == wijmo.grid.CellType.Cell) {
            var col = panel.columns[c];
            if (col._binding._path == 'RemainderBenefitAmount') {
                $(cell).addClass("grid-col-blue-text");
            }
        }
    };

}]);
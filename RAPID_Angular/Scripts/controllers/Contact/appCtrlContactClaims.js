app.controller('appCtrlContactClaims', ['$controller', '$scope', '$compile', function ($controller, $scope, $compile) {
    $controller('baseCtrlSubDataGrid', { $scope: $scope });


    $scope.cvClaims = [];

    $scope.dgSetup = {
        height: "300px",
        selMode: "Row"
    };

    // ----------------------------------------------------------------------------------------------------------------------
    // Get Data
    $scope.eventGetData = "contactclaims:getdata";
    $scope.urlGetData = "ContactClaims/GetData";
    $scope.cvItemsName = "cvClaims";

    // ----------------------------------------------------------------------------------------------
    // Init Event Listener
    $scope.initEvtListener();

    // =======================================================================================================================
    // Overriden Function

    // -----------------------------------------------------------------------------------------------------------------------
    // ItemFormatter
    // Use "ItemFormatter"  better than by CellTemplate
    $scope.dgItemFormatter = function (panel, r, c, cell) {
        if (panel.cellType == wijmo.grid.CellType.Cell) {
            var col = panel.columns[c];

            if (col._binding._path == 'PolicyNumber') {
                var def = $scope.partial_clm.dgc.filter(function (x) { return x.binding == 'PolicyNumber' });
                if (def[0]) {
                    if (def[0].href == true) {
                        var id = $scope.cvClaims._view[r].PolicyId;
                        cell.innerHTML = "<div><a ng-click='onPolicyClick(" + id + ")'>" + cell.innerHTML + "</a></div>";
                        $compile(cell)($scope);   // link element to $scope and then ng-click will work.   
                    }
                }
            } else if (col._binding._path == 'ClaimNumber') {
                var def = $scope.partial_clm.dgc.filter(function (x) { return x.binding == 'ClaimNumber' });
                if (def[0]) {
                    if (def[0].href == true) {
                        var id = $scope.cvClaims._view[r].ClaimId;
                        cell.innerHTML = "<div><a ng-click='onClaimClick(" + id + ")'>" + cell.innerHTML + "</a></div>";
                        $compile(cell)($scope);   // link element to $scope and then ng-click will work.   
                    }
                }
            }
        }
    }

    // 2.1.5.0 (2021-9-2)
    $scope.onPolicyClick = function (id) {
        var qs = "id=" + id;
        $scope.LocHrefWithToken(qs, "Policy");
    }
     // 2.1.5.0 (2021-9-2)
    $scope.onClaimClick = function (id) {
        var qs = "id=" + id;
        $scope.LocHrefWithToken(qs, "Claim");
    }




}]);



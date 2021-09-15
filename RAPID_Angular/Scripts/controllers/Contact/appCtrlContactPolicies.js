app.controller('appCtrlContactPolicies', ['$controller', '$scope', '$compile', function ($controller, $scope, $compile) {
    $controller('baseCtrlSubDataGrid', { $scope: $scope });


    $scope.cvPolicy = [];

    $scope.dgSetup = {
        height: "300px",
        selMode: "Row"
    };

    // ----------------------------------------------------------------------------------------------------------------------
    // Get Data
    $scope.eventGetData = "contactpolicies:getdata";
    $scope.urlGetData = "ContactPolicies/GetData";
    $scope.cvItemsName = "cvPolicy";

    // ----------------------------------------------------------------------------------------------
    // Init Event Listener
    $scope.initEvtListener();

    // =======================================================================================================================
    // Overriden Function

    // -----------------------------------------------------------------------------------------------------------------------
    // ItemFormatter
    // Use "ItemFormatter"  better than by CellTemplate
    $scope.dgItemFormatter = function (panel, r, c, cell) {
        // ProductCode and PolicyNuber has hyperlink.
        if (panel.cellType == wijmo.grid.CellType.Cell) {
            var col = panel.columns[c];
            if (col._binding._path == 'PolicyNumber') {
                var def = $scope.partial_pol.dgc.filter(function (x) { return x.binding == 'PolicyNumber' });
                if (def[0]) {
                    if (def[0].href == true) {
                        var id = $scope.cvPolicy._view[r].PolicyId;
                        cell.innerHTML = "<div><a ng-click='onPolicyClick(" + id + ")'>" + cell.innerHTML + "</a></div>";
                        $compile(cell)($scope);   // link element to $scope and then ng-click will work.   
                    }
                }
            } else if (col._binding._path == 'ProductCode') {
                var def = $scope.partial_pol.dgc.filter(function (x) { return x.binding == 'ProductCode' });
                if (def[0]) {
                    if (def[0].href == true) {
                        cell.innerHTML = "<div><a ng-click='onProductCodeClick(\"" + cell.innerHTML + "\")'>" + cell.innerHTML + "</a></div>";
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

        //      var url = $scope.url.appPath + "Policy?id=" + id;
        ////var url = $scope.url.appPath + "Policy?id=" + id + "&task=PxPayToken";
        //window.location.href = encodeURI(url);
    }

    // 2.1.5.0 (2021-9-2)
    $scope.onProductCodeClick = function (prod_code) {
        var qs = "prod_code=" + prod_code;
        $scope.LocHrefWithToken(qs, "Product");

        //var url = $scope.url.appPath + "Product?prod_code=" + prod_code;
        //window.location.href = encodeURI(url);
    }




}]);




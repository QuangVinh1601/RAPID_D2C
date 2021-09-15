'use strict';


app.controller('appCtrlProductClaimBenefitLevel', ['$controller', '$scope', '$compile', function ($controller, $scope, $compile) {
        $controller('baseCtrlSubDataGrid', { $scope: $scope });

        // 1.9.4.0 (2018-5-31)  Bug fix : collectionView use "items" instead of "sourceCollection"

        $scope.cvClaimBenefitLevel = [];

        $scope.dgSetup = {
            height: "150px",
            selMode: "Row"
        };

        // ----------------------------------------------------------------------------------------------------------------------
        // Get Data
        $scope.eventGetData = "productclaimsetup:getdata";
        $scope.urlGetData = "ProductClaimBenefitLevel/GetData";
        $scope.cvItemsName = "cvClaimBenefitLevel";
        
        // ----------------------------------------------------------------------------------------------------------------------
        // Clean Data before getData
        $scope.getData_Clean = function () {
            $scope[$scope.cvItemsName] = [];
            $scope.selBenefitLevel_Name = null;
            $scope.$broadcast("productclaimsetupdetails:cleandata", null);
        };

        // ----------------------------------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();
  
        // ----------------------------------------------------------------------------------------------------------------------
        // DataGrid Selection Changed
        $scope.selBenefitLevel = null;
        $scope.selBenefitLevel_Name = null;
        $scope.dgSelectionChanged = function (s, e) {
            if (e) {
                var row = e._rng._row;
                if (row > -1) {
                    $scope.selBenefitLevel = $scope.cvClaimBenefitLevel.items[row];
                    if ($scope.selBenefitLevel) {
                        $scope.selBenefitLevel_Name = " (" + $scope.selBenefitLevel.Name  + " - " + $scope.selBenefitLevel.Description  + ")";
                        var params = { benefitLevelId: $scope.selBenefitLevel.BenefitLevelId };
                        $scope.$broadcast("productclaimsetupdetails:getdata", params);
                    } else {
                        $scope.selBenefitLevel_Name = null;
                    }

                }
            }
        }

}]);

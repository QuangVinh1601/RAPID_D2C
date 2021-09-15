// add controller to app module
app.controller('appCtrlAllTransaction', ['$interval', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function($interval, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('baseCtrlMainDataGrid', { $scope: $scope });

        // -------------------------------------------------------------------------------------------------------
        // Grid Config
        $scope.dgSetup = {
            autoHeight: {
                isEnabled: true,
                minHeight: 225,
                offHeightAdj: 35,
                offHeightAdjSM: 35,
                offsetElements: ['#navContainer', '#tabcontent']
            },
            selMode: "Row"
        };
        $interval(function () {
            $scope.$broadcast("datagrid:resize", "alltransaction");          // Resize flexgrid
            $scope.mainGridScrollIntoView();                         // Main Datagrid Record Scroll into view  (1.9.3.0 (2018-5-16))
        }, 250);

    
        $scope.mvcController = "AllTransaction"
        $scope.master_index_key = "TransactionId";


        // Cancel
        $scope.eventCancel = "alltrans:cancel";


        // Update
        $scope.eventUpdate = "alltrans:update";
        $scope.urlUpdate = "AllTransaction/Update";


        // -----------------------------------------------------------------------------------------------------
        // Update
        $scope.confirmUpdate = function () {
            var data = {
                rec1: _service.encryptRecordFields($scope.Selected),  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: null
            };
            $http({
                method: 'POST',
                url: $scope.urlUpdate,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                $scope.callback_Action(response.data);
            }, function (response) {
               
            });
        }


        // -------------------------------------------------------------------------------------------------------
        $scope.filterProcessingMethod = function (processing_method) {
            return function (x) {
                var ret = false;
                if (x && processing_method) {
                    ret = (x.processing_method.toLowerCase() == processing_method.toLowerCase()) | (x.key === "IDX_BANKREJECTREASON_NULL");
                }
                return ret;
            }
        };

      


        // -------------------------------------------------------------------------------------------------------
        // Run Init Event Listener
        $scope.initEvtListener();



    }]);

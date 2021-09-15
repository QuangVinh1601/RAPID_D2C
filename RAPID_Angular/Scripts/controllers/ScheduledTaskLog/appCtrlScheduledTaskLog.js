// add controller to app module
app.controller('appCtrlScheduledTaskLog', ['$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function($filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('baseCtrlMainDataGrid', { $scope: $scope });


        if ($scope.$parent) {
            $scope.$parent.setShowSearchBar(false);
            $scope.$parent.setShowFooterBar(false);
        }


        $scope.mainGrid = null;

        // ------------------------------------------------------------------------------------------------------
        // Grid Config
        $scope.dgSetup = {
            autoHeight: {
                isEnabled: true,
                minHeight: 500,
                offHeightAdj: 100,
                offHeightAdjSM: 100,
            },
            selMode: "Row"
        };

        $scope.mvcController = "ScheduledTaskLog"
        $scope.master_index_key = "ProcessLogId";

        // -----------------------------------------------------------------------------------------------------
        // Auto Size Rows
        $scope.resizedColumn = function (s, e) {
            if (s && e) {
                var i = e._rng._col;
                if (i > -1) {
                    var col = s._cols[i];
                    if (col) {
                        if (col._binding._path) {
                            var def = $scope.dgColumns.filter(function (x) { return x.binding == col._binding._path });
                            if (def[0]) {
                                if (def[0].wordWrap == "true") {
                                    if (s._rows) {
                                        var len = s.rows.length;
                                        if (len > 0) {
                                            s.autoSizeRows(0, len - 1, false);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        };

        $scope.$watch('mainGrid.rows.length', function () {
            if ($scope.mainGrid) {
                var len = $scope.mainGrid.rows.length;
                if (len > 0) {
                    $scope.mainGrid.autoSizeRows(0, len-1, false);
                }
            }
        });
        

        // -----------------------------------------------------------------------------------------------------
        // Refresh Data
        $scope.refreshData = function () {
            $scope.cvPaging = [];

            $scope.$emit('mainform:refreshdata', null);
        };

        // -----------------------------------------------------------------------------------------------------
        // Run Init Event Listener
        $scope.initEvtListener();

    }]);

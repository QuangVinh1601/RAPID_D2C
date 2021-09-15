'use strict';

// add controller to app module
app.controller('appCtrlExportBillFile', ['$interval', 'Upload', '$timeout', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function ($interval, Upload, $timeout, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {

        // ------------------------------------------------------------------------------------------------------------------
        $interval(function () {
            $scope.$broadcast("datagrid:resize", "task_event");           // Resize flexgrid
            $scope.$broadcast("datagrid:resize", "temp_storage");         // Resize flexgrid
        }, 250);

        // ------------------------------------------------------------------------------------------------------------------
        // Container tab
        $scope.onClickTab = function (tabId) {
            switch (tabId) {
                case 'tab_export_event':
                    $scope.$broadcast("exportbillfile:export_event", null);
                    break;
                case 'tab_temp_storage':
                    $scope.$broadcast("exportbillfile:temp_storage", null);
                    break;
            }
        };

        //// ------------------------------------------------------------------------------------------------------------------
        //$rootScope.showAllUsers = false;            // Set as global variable from Staging Table
        //$rootScope.isConfirmShowAllUsers = false;   // Set as global variable from Staging Table
        //$rootScope.isPreCheck = false;              // Set as global variable from Error PreCheck


        //// -------------------------------------------------------------------------------------------------------------------
        //$scope.$on("sfu:precheckerror", function (s, e) {
        //    // go to Precheck Tab (this is the third tab).
        //    $('#sfuTab li:eq(2) a').tab('show');
        //    $scope.$broadcast("sfu:tab_salesuploadprecheck", null);
        //});





    }]);
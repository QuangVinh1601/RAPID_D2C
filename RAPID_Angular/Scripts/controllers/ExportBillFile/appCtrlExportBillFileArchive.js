'use strict';


app.controller('appCtrlExportBillFileArchive', ['$filter', '_service', '$controller', '$rootScope', '$scope', '$compile', '$http',
    function ($filter, _service, $controller, $rootScope, $scope, $compile, $http) {
        $controller('baseCtrlMainDataGridArchive', { $scope: $scope });


        $scope.mvcController = "ExportBillFileArchive";
        $scope.master_index_key = "id";


        $scope.eventRequestDelete = "exportbillfile:deletefiles";
        $scope.urlDelete = "ExportBillFileArchive/DeleteArchiveFiles";


        // ---------------------------------------------------------------------------------------------------------------------
        // Tab Click
        $scope.$on("exportbillfile:temp_storage", function (s, e) {
            $scope.$emit("mainform:currentform", $scope.formId);         // Change to Current Form
            if ($scope.cvPaging) {
                if (typeof $scope.cvPaging.refresh !== "undefined")        // 1.9.3.0 (2018-5-30)
                    $scope.cvPaging.refresh();
            }
        });


        // ---------------------------------------------------------------------------------------------------------------------
        // Refreshing Table
        $scope.refreshTable = function () {
            $scope.watchSelected = false;    //  Disable Watch before resuming original item
            var option = {
                formId: $scope.formId
            };
            $scope.$emit('mainform:refreshdata', option);
        };

        // ---------------------------------------------------------------------------------------------------------------------
        // Run Init Event Listener
        $scope.initEvtListener();


    }]);
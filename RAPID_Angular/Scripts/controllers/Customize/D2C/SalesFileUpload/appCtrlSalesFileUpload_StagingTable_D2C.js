app.controller('appCtrlSalesFileUpload_StagingTable_D2C', ['Upload', '$timeout', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function (Upload, $timeout, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('appCtrlSalesFileUpload_StagingTable', { $scope: $scope });


        // ---------------------------------------------------------------------------------------------------------------------
        // Home Content Address Tab
        // Show the tab for Main-Insured only
        $scope.showTabHomeContactAddr = function () {
            var ret = false;
            if ($scope.Selected.RecordTypeId === 1) {
                ret = true;
            } else {
                // As Product Tab will be hidden, turn to Details Tab if current active tab is "tab_home_content_addr".
                ret = false;
                var tab = $('#MainTab li.active');
                if (tab) {
                    if (tab[0].id === "tab_home_content_addr") {
                           $('#MainTab li:eq(0) a').tab('show');       
                    }
                }
            }
            return ret;
        };


    }]);
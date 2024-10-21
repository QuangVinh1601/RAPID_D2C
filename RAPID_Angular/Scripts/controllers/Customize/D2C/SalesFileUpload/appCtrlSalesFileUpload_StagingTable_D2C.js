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

                // 2.3.0 Bootstrap upgrade 5  (li.active => a.active)
                var anchor = $('#MainTab a.active');
                if (anchor) {
                    if (anchor[0].id === "a_tab_home_content_addr") {
                           $('#MainTab li:eq(0) a').tab('show');       
                    }
                }
            }
            return ret;
        };

        // -----------------------------------------------------------------------------------------------------------------------------
        // 2.2.1.0 (2022-3-15) EII
        // 2.2.2.0 (2022-6-1)  EII
        $scope.setAddressValue = function (rec) {
            if ($scope.client === 'EII' && rec) {

                setTimeout(function () {                    // 2.0.9.0 (2019-11-6)
                    $scope.$broadcast('auto-complete-box:init-value', 'sfu_address4', rec.Address4);
                    $scope.$broadcast('auto-complete-box:init-value', 'sfu_postcode', rec.PostCode);        // 2.2.1.0 (2022-3-11)
                }, 100);
              
            }
        };

        $scope.getDetailsData = function (rec) {
            $scope.setAddressValue(rec);
            $scope.ddl_change(rec);
        };
     
        $scope.initStageCustomize = function () {

            $scope.$parent.$parent.$parent.$parent.lockScreen = false;                                   // Lock Screen
            $scope.$parent.lockScreen = false;

            //setTimeout(function () {                    // 2.0.9.0 (2019-11-6)
            //    if ($scope.Selected) {
            //        $scope.setAddressValue($scope.Selected);
            //    }
            //}, 250);
        };
    }]);
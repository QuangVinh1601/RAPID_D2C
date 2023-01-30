//'use strict';     // 2.2.0.0 (2021-9-18)  

// add controller to app module
app.controller('appCtrlUserSetup', ['$interval', 'Upload', '$timeout', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function ($interval, Upload, $timeout, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {

        // 2.2.4.0 (2023-1-19)
        $scope.$parent.lockScreen = false;          // Parent
        $rootScope.$on('rapid:lock_screen', function (s, e) {
            $scope.$parent.lockScreen = e;
        });


        // ------------------------------------------------------------------------------------------------------------------
        $scope.intervalCallback = function () {
            $scope.$broadcast("datagrid:resize", "usersetup_user");             // Resize flexgrid
            $scope.$broadcast("datagrid:resize", "usersetup_template");         // Resize flexgrid
            $scope.$broadcast("datagrid:resize", "usersetup_role");             // Resize flexgrid
            $scope.$broadcast("datagrid:resize", "usersetup_history");          // Resize flexgrid

            $scope.$broadcast("datagrid:resize", "task_event");                 // Resize flexgrid

            $scope.$broadcast("user:scrollintoview", "user");   // Main Datagrid Record Scroll into view  (1.9.3.0 (2018-5-16))
            $scope.$broadcast("template:scrollintoview", "template");   // Main Datagrid Record Scroll into view  (1.9.3.0 (2018-5-16))
            $scope.$broadcast("role:scrollintoview", "role");   // Main Datagrid Record Scroll into view  (1.9.3.0 (2018-5-16))
        };
       

        // ------------------------------------------------------------------------------------------------------------------
        // Container tab
        $scope.onClickTab = function (tabId) {
            switch (tabId) {
                case 'tab_user':
                    $scope.$broadcast("usersetup:tab_user", null);
                    break;
                case 'tab_template':
                    $scope.$broadcast("usersetup:tab_template", null);
                    break;
                case 'tab_history':
                    $scope.$broadcast("usersetup:tab_history", null);
                    break;
                case 'tab_role':
                    $scope.$broadcast("usersetup:tab_role", null);
                    break;
                case 'tab_recertificationimport':
                    $scope.$broadcast("usersetup:tab_recertificationimport", null);
                    break;
            }
        };

  

        // -----------------------------------------------------------------------------------------------------------------------------      
        $interval(function () { $scope.intervalCallback() }, 250);

    }]);
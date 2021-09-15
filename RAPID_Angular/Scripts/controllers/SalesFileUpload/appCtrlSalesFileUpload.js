

// add controller to app module
app.controller('appCtrlSalesFileUpload', ['$interval', 'Upload', '$timeout', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function ($interval, Upload, $timeout, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {

      

        // -------------------------------------------------------------------------------------------------------------------
        $scope.getTabErrorClass = function () {
            return "tab-error-with-span";
        };

        // ------------------------------------------------------------------------------------------------------------------
        $scope.showPreCheckTab = function () {
            return $rootScope.isPreCheck;
        };


        // ------------------------------------------------------------------------------------------------------------------
        $interval(function () {
            $scope.$broadcast("datagrid:resize", "task_event");          // Resize flexgrid
            $scope.$broadcast("datagrid:resize", "sfu_staging");         // Resize flexgrid
            $scope.$broadcast("datagrid:resize", "precheck_upload");     // Resize flexgrid
            $scope.$broadcast("datagrid:scrollintoview", "sfu_staging");   // Main Datagrid Record Scroll into view  (1.9.3.0 (2018-5-16))
        }, 250);

        // ------------------------------------------------------------------------------------------------------------------
        // SFU Container tab
        $scope.onClickTab = function (tabId) {
            switch (tabId) {
                case 'tab_salesuploadevents':
                    $scope.setShowSearchBar(false);
                    $scope.setShowFooterBar(false);
                    $scope.$broadcast("sfu:tab_salesuploadevents", null);
                    break;
                case 'tab_salesuploadstaging':
                    $scope.setShowSearchBar(true);
                    $scope.setShowFooterBar(false);
                    //$scope.setShowSearchBar(true);
                    //$scope.setShowFooterBar(true);
                    $scope.$broadcast("sfu:tab_salesuploadstaging", null);
                    break;
                case 'tab_salesfilesprecheck':
                    $scope.setShowSearchBar(true);
                    $scope.setShowFooterBar(false);
                    //$scope.setShowSearchBar(true);
                    //$scope.setShowFooterBar(true);      
                    $scope.$broadcast("sfu:tab_salesuploadprecheck", null);
                    break;
            }
          
        };

        // ------------------------------------------------------------------------------------------------------------------
        $rootScope.showAllUsers = false;            // Set as global variable from Staging Table
        $rootScope.isConfirmShowAllUsers = false;   // Set as global variable from Staging Table
        $rootScope.isPreCheck = false;              // Set as global variable from Error PreCheck

        
        // -------------------------------------------------------------------------------------------------------------------
        $scope.$on("sfu:precheckerror", function (s, e) {

            $scope.setShowSearchBar(true);
            $scope.setShowFooterBar(true);

            // go to Precheck Tab (this is the third tab).
            $('#sfuTab li:eq(2) a').tab('show');
            $scope.$broadcast("sfu:tab_salesuploadprecheck", null);
        });

      
        // ------------------------------------------------------------------------------------------------------------------------------------
        // Set Show Seach Bar
        $scope.setShowSearchBar = function (show) {
            if ($scope.$parent) {
                $scope.$parent.setShowSearchBar(show);
            }
        };
       
        $scope.setShowSearchBar(false);
        $scope.setShowFooterBar(false);

    }]);


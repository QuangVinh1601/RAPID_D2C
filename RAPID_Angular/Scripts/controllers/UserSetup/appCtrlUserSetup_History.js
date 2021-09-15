

app.controller('appCtrlUserSetup_History', ['$interval','$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function ($interval, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('baseCtrlMainDataGrid', { $scope: $scope });



        $scope.formId = 'history';
        $scope.cfgName = 'history';           // Set this field ; this is non-primary main form

        $scope.mvcController = "UserHistory"
        $scope.master_index_key = "LogId";



        // -----------------------------------------------------------------------------------------------------
        // Grid Config
        $scope.dgSetup = {
            autoHeight: {
                isEnabled: true,
                minHeight: 500,
                offHeightAdj: 125,
                offHeightAdjSM: 125,
            },
            selMode: "Row"
        };


        // ---------------------------------------------------------------------------------------------------------------------
        // Tab Click
        $scope.$on("usersetup:tab_history", function (s, e) {

            $scope.setShowSearchBar(true);      // 1.9.6.0 (2018-7-10) 
            $scope.setShowFooterBar(true);      // 1.9.6.0 (2018-7-10) 

            // Change to Current Form
            $scope.$emit("mainform:currentform", $scope.formId);         
            
            // Refresh Data
            var e = { formId: $scope.formId };
            $scope.$emit('mainform:refreshdata', e);
           
        });




        // ---------------------------------------------------------------------------------------------------------------------
        // Init Load  (Overload)
        $scope.initLoad = function () {

            var e_m = {
                scope: $scope,
                formId: $scope.formId,
                load_spinner: false                 // No Need Spinner Screen
            };
            if ($scope.cfgName) {
                e_m['cfgName'] = $scope.cfgName;
            }

            $scope.$emit('mainform:loaded', e_m);
        };

        // ----------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();

    }]);
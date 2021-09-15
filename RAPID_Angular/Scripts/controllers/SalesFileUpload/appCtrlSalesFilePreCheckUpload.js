


app.controller('appCtrlSalesUploadPreCheckUpload', ['$controller', '$rootScope', '$scope', '$compile', '$http',
    function ($controller, $rootScope, $scope, $compile, $http) {
        $controller('baseCtrlMainDataGrid', { $scope: $scope });

        $scope.formId = 'precheck_upload';
        $scope.cfgName = 'precheck_upload';           // Set this field ; this is non-primary main form
   
        // ------------------------------------------------------------------------------------------------------------------
        // Grid Config
        $scope.dgSetup = {
            autoHeight: {
                isEnabled: true,
                minHeight: 500,
                offHeightAdj: 100,
                offHeightAdjSM: 100,
                offsetElements: ['#navContainer']
            },
            selMode: "Row"
        };

        $scope.mvcController = "SalesFileUploadPreCheckUpload";
        $scope.master_index_key = "ID_";

        // ---------------------------------------------------------------------------------------------------------------------
        // Tab Click
        $scope.$on("sfu:tab_salesuploadprecheck", function (s, e) {
            $scope.$emit("mainform:currentform", $scope.formId);         // Change to Current Form
            if ($scope.cvPaging) {
                if (typeof $scope.cvPaging.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                    $scope.cvPaging.refresh();
            }
        });

        // ------------------------------------------------------------------------------------------------------------------
        // Pre-Check
        $scope.$on("sfu:tab_salesuploadprecheck:isprecheck", function (s, e) {
            $scope.isShowPreCheckTab();
        });
        $scope.isShowPreCheckTab = function () {
            $http({
                url: "SalesFileUploadPreCheckUpload/IsPreCheck",
                method: "POST",
                headers: $scope.tokenHeader
            })
            .then(function (response) {
                var data = response.data;
                if (data.is_precheck != undefined) {
                    $rootScope.isPreCheck = data.is_precheck;
                }
            })
            .finally(function (response) {
            });
        };

        // ---------------------------------------------------------------------------------------------------------------------
        // Refreshing Data
        $scope.refreshData = function (showAllRec) {
            var option = {
                formId: $scope.formId,
                load_spinner: false                 // No Need Spinner Screen
            };
            if (showAllRec) {
                option['show_all_rec'] = showAllRec;
            }
            $scope.$emit('mainform:refreshdata', option);
        };

        //---------------------------------------------------------------------------------------------------------------------
        // ItemFormatter
        $scope.dgItemFormatter = function (panel, r, c, cell) {
            if (panel.cellType === wijmo.grid.CellType.Cell) {
                var col = panel.columns[c];
                if (col._binding._path === 'ErrorMessage') {
                    cell.innerHTML = '<div class="text-danger" ><span>' + cell.innerHTML + '</span></div>';
                }
            }
        };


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

        // ---------------------------------------------------------------------------------------------------------------------
        // Run Init Event Listener
        $scope.initEvtListener();
        $scope.isShowPreCheckTab();

       
    }]);
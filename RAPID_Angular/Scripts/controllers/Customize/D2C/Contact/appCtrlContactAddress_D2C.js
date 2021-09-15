app.controller('appCtrlContactAddress_D2C', ['$interval', '$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($interval, $controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('appCtrlContactAddress', { $scope: $scope });


        $scope.setAddressValue = function (rec) {
           $scope.$broadcast('auto-complete-box:init-value', 'ac_addr_address4', rec.Address4);
        };


        // -----------------------------------------------------------------------------------------------------
        // Click Update
        $scope.onClickUpdate = function (row) {
            $scope.addr = {
                address4: null
            };
            if (row > -1) {
                $scope.isEnabled.confirm = true;            // 1.9.2.0 (2018-4-19)   Bug Fix
                $scope.SubSelected = null;
                $scope.operMode = _enum.CRUD.Update;
                var cv = $scope[$scope.cvItemsName];
                $scope.SubSelected = cv.items[row];                 // Push Selected Item onto EditForm
                $scope.setAddressValue($scope.SubSelected);
                _service.showPopup($scope[$scope.editFormName]);
            }
        };

        // ------------------------------------------------------------------------------------------------------
        // Click AddNew
        $scope.doRequestAddNew = function (e) {

            $scope.addr = {
                address4: null
            };

            // Load New Record with default value
            var params = {};
            params[$scope.master_index_key] = $scope.Selected[$scope.master_index_key];

            _service.ajax('GET', $scope.url.appPath, $scope.mvcController, "NewRecord", $scope.tokenHeader, params).then(function (data) {
                if (data) {
                    $scope.isEnabled.confirm = true;            // 1.9.2.0 (2018-4-19)   Bug Fix
                    $scope.operMode = _enum.CRUD.Create;
                    var rec = _service.parseDateFormat(_service.decryptRecordFields(data));    // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    $scope.SubSelected = rec;
                    $scope.setAddressValue($scope.SubSelected);
                    _service.showPopup($scope[$scope.editFormName]);

                }
            });
        };


    }]);

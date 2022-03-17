app.controller('appCtrlContactAddress_D2C', ['$interval', '$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($interval, $controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('appCtrlContactAddress', { $scope: $scope });

        /*$scope.postalcode_validate_result = '** Postal Code "1116" does not match with Province "DKI Jakarta" and City "Jakarta Barat".';*/

        $scope.postalcode_validate_result = null;

        $scope.setAddressValue = function (rec) {
            $scope.$broadcast('auto-complete-box:init-value', 'ac_addr_address4', rec.Address4);
            $scope.$broadcast('auto-complete-box:init-value', 'ac_addr_postcode', rec.PostCode);        // 2.2.1.0 (2022-3-11)
        };

        // -----------------------------------------------------------------------------------------------------
        // 2.2.1.0 (2022-3-11)  EII:  Validate Postal Code with City and Province
        $scope.$watchCollection('SubSelected', function (newVal, oldVal, scope) {
            if ($scope.client === "EII") {

                $scope.postalcode_validate_result = null;

                if (newVal && oldVal) {
                    if (!angular.equals(newVal, oldVal)) {
                        if (typeof newVal.PostCode !== 'undefined' && typeof oldVal.PostCode !== 'undefined' &&
                            typeof newVal.Address4 !== 'undefined' && typeof oldVal.Address4 !== 'undefined' &&
                            typeof newVal.State !== 'undefined' && typeof oldVal.State !== 'undefined') {

                            if (!angular.equals(newVal.PostCode, oldVal.PostCode) ||
                                !angular.equals(newVal.Address4, oldVal.Address4) ||
                                !angular.equals(newVal.State, oldVal.State)) {
                                var data = {
                                    Province: newVal.State,
                                    City: newVal.Address4,
                                    PostalCode: newVal.PostCode
                                };

                                $http({
                                    method: 'POST',
                                    url: 'ContactAddress/Validate_PostalCode_EII',
                                    headers: $scope.tokenHeader,
                                    data: data
                                }).then(function (response) {
                                    var data = response.data;
                                    if (data.result) {
                                        $scope.postalcode_validate_result = data.result;
                                    }

                                }, function (response) {
                                   
                                });
                            }
                        }
                    }
                }
            }
        });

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

            _service.ajax('POST', $scope.url.appPath, $scope.mvcController, "NewRecord", $scope.tokenHeader, params).then(function (data) {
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

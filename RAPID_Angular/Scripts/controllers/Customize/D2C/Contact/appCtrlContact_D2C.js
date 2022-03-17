app.controller('appCtrlContact_D2C', ['$interval', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function ($interval, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('appCtrlContact', { $scope: $scope });

        // 2.2.1.0 (2022-3-14)  EII
        $scope.postalcode_validate_result = null;

        // -------------------------------------------------------------------------------------------------------
        // Value Changed Options
        $scope.valueChangedCustomize_CreateMode = function (newVal, oldVal) {
           

            //------------------------------------------------------------------
            // 2.2.1.0 (2022-3-14)  EII
            if ($scope.isCreateMode() && $scope.client === 'EII') {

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


        };







    }]);
app.controller('appCtrlContact_D2C', ['$interval', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function ($interval, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('appCtrlContact', { $scope: $scope });

        // ----------------------------------------------------------------------------------------------------------------------------
        // 2.0.11.0 (2019-12-12)    use autoCompleteBox directive for Address4 and no more code here now.

        //// --------------------------------------------------------------------------------------------------------------------------
        //// Address 4 Handle (For Create Mode Only)
        //$scope.dataUrl = 'ContactAddress/LoadAutoCompleteAddress4';

        ////$scope.addr = {
        ////    address4: null
        ////};

        ////$scope.$watchCollection('addr.address4', function (newVal, oldVal, scope) {
        ////    if ($scope.Selected) {
        ////        if (newVal) {
        ////            if (newVal.description) {
        ////                $scope.Selected.Address4 = newVal.description.s;
        ////            }
        ////        }
        ////    }
        ////});


        //$scope.call_interval_action = function () {
        //    $scope.$broadcast("datagrid:resize", "contact");                    // Resize flexgrid
        //    $scope.$broadcast($scope.eventMainGridScrollIntoView, "contact");   // Main Datagrid Record Scroll into view  (1.9.3.0 (2018-5-16))

        //    // Workaround: it cannot bind $scope variable to autocomplete input value
        //    //if ($scope.Selected) {
        //    //    var addr4 = document.querySelector("input[name=c_ac_addr_address4]");
        //    //    if (addr4) {
        //    //        if ($scope.Selected.Address4 != addr4.value) {
        //    //            $scope.Selected.Address4 = addr4.value;
        //    //        }
        //    //    }
        //    //}

        //};


        //$scope.setAddressValue = function (rec) {
        //    $scope.$broadcast('angucomplete-alt:clearInput');
        //    $scope.$broadcast('angucomplete-alt:changeInput', 'c_ac_addr_address4', rec.Address4);
        //};

        //$scope.onAutoCompleteSearchAddress4_Cnt = function (filter, timeoutPromise) {
        //    var url = $scope.url.appPath + "ContactAddress/LoadAutoCompleteAddress4";
        //    var params = {
        //        filter: filter
        //    };
        //    var config = {
        //        url: url,
        //        method: 'GET',
        //        params: params,
        //        timeout: timeoutPromise,
        //        headers: $scope.tokenHeader
        //    };

        //    return $http(config);
        //};


        //$scope.doRequestAddNew = function (e) {

        //    $scope.addr = {
        //        address4: null
        //    };

        //    _service.ajax('GET', $scope.url.appPath, $scope.mvcController, "NewRecord", $scope.tokenHeader, null).then(function (data) {
        //        if (data) {
        //            $scope.operMode = _enum.CRUD.Create;
        //            data = _service.parseDateFormat(data);

        //            $scope.Selected = data;
        //            $scope.cvPaging.sourceCollection.unshift(data);
        //            if (typeof $scope.cvPaging.refresh !== "undefined")        // 1.9.3.0 (2018-5-30)
        //                $scope.cvPaging.refresh();
        //            $scope.cvPaging.moveCurrentToFirst();

        //            // Go to Details Tab
        //            $scope.gotoDetailsTab($scope);      // From navCtrl

        //            $scope.isEnabled = {
        //                confirm: true,
        //                cancel: true
        //            };
        //            $scope.$parent.lockScreen = true;                                   // Lock Screen
        //        }
        //    });
        //};


    }]);
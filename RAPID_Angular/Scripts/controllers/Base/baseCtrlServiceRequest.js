app.controller('baseCtrlServiceRequest', ['$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubDataGrid', { $scope: $scope });


        // ---------------------------------------------------------------------------------------
        // Click Cancel
        $scope.onClickCancel = function (s, e) {

            // Reply NULL ServiceRequest Record to  related Controller 
            if ($scope.action.event != null) {
                $rootScope.$broadcast($scope.action.event);
            } else {
                // 1.9.2.0 (2018-5-2)   Refresh Data for all cases
                // Refresh Data
                var params = {};
                params[$scope.master_index_key] = $scope.SubSelected[$scope.master_index_key];
                $scope.getData(params);

                //if (angular.equals($scope.operMode, _enum.CRUD.Create)) {
                //    var params = {};
                //    params[$scope.master_index_key] = $scope.SubSelected[$scope.master_index_key];
                //    $scope.getData(params);
                //}

            }
            $scope.action.event = null;
            $scope.operMode = _enum.CRUD.Read;
            _service.hidePopup($scope[$scope.editFormName]);

        };


        // -----------------------------------------------------------------------------------------------------------
        // ADD NEW

        $scope.btnCancel_Disable = false;               // 1.9.2.0 (2018-4-19)

        // 1.9.2.0 (2018-4-19)   Handle ServiceRequest_CancelDisable
        // Request Add New
        $scope.requestAddNew = function (e) {

            // Load New Record from default value
            var params = {};
            params[$scope.master_index_key] = $scope.Selected[$scope.master_index_key];

            _service.ajax('GET', $scope.url.appPath, $scope.mvcController, "NewRecord", $scope.tokenHeader, params).then(function (data) {
                if (data) {

                    // Create Mode
                    $scope.operMode = _enum.CRUD.Create;

                    // Data 
                    if (data.data) {
                        $scope.SubSelected = _service.decryptRecordFields(data.data);  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    }
                    // Contact Name List
                    $scope.lov_contactname = [];
                    if (data.cnts) {
                        $scope.lov_contactname = data.cnts;
                    }

                    // 1.9.2.0 (2018-4-19)
                    $scope.btnCancel_Disable = false;       

                    // If e is null and that mean this is called from other controllers 
                    if (e != null) {
                        // Save Event from other controller
                        if (e.event) {
                            $scope.action.event = e.event;
                        }
                        // If ServiceType has default value from other Controller
                        if (e.servicetype) {
                            $scope.SubSelected.ServiceType = e.servicetype;
                        }
                        // If ServiceSubType has default value from other Controller
                        if (e.servicesubtype) {
                            $scope.SubSelected.ServiceSubType = e.servicesubtype;
                        } else {
                            $scope.SubSelected.ServiceSubType = null;
                        }

                        // 1.9.2.0 (2018-4-19)
                        if ($scope.syscfg) {
                            if ($scope.syscfg.servicerequest_canceldisable) {
                                $scope.btnCancel_Disable = $scope.syscfg.servicerequest_canceldisable;
                            }
                        }

                    }
                    _service.showPopup($scope.edit_servicerequest);
                }
            });
        };


        // 1) ConfirmAddNew 
        $scope.confirmAddNew = function () {
            Validate($scope.urlValidateAddNew, $scope.urlAddNew);
        }

        // ---------------------------------------------------------------------------------------------------------
        // UPDATE
        // Click Update
        $scope.onClickUpdate = function (row) {
            if (row > -1) {
                $scope.btnCancel_Disable = false;                   // 1.9.2.0 (2018-4-19)
                $scope.operMode = _enum.CRUD.Update;
                var cv = $scope[$scope.cvItemsName];
                $scope.SubSelected = cv.items[row];                 // Push Selected Item onto EditForm
                _service.showPopup($scope[$scope.editFormName]);
            }
        };


        // 1) ConfirmUpdate
        $scope.confirmUpdate = function () {
            Validate($scope.urlValidateUpdate, $scope.urlUpdate);
        }


        // --------------------------------------------------------------------------------------------------
        // DELETE
        // 1) RequestDelete
        $scope.requestDelete = function (e) {
            if (e > -1) {
                $scope.operMode = _enum.CRUD.Delete;
                var cv = $scope[$scope.cvItemsName];
                $scope.SubSelected = cv.items[e];                 // Push Selected Item onto EditForm
                Save($scope.urlDelete);
            }
        };


        // ---------------------------------------------------------------------------------------------------------
        // Common Private fuction

        // Validate
        function Validate(urlValidate, urlSave) {
            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)
            var data = {
                rec: _service.encryptRecordFields($scope.SubSelected)     // 2.1.5.0 (2021-9-8)
            };
            $http({
                method: 'POST',
                url: urlValidate,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                CallBack_Validate(response.data, urlSave);
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        }

        function CallBack_Validate(data, urlSave) {
            if (!data.isOK) {
                _service.promptMessageBox(data);
            } else {
                if ($scope.action.event != null) {
                    // Reply valued ServiceRequest Record to  related Controller 
                    $rootScope.$broadcast($scope.action.event, $scope.SubSelected);
                    _service.hidePopup($scope[$scope.editFormName]);
                    $scope.action.event = null;
                    $scope.operMode = _enum.CRUD.Read;
                } else {
                    Save(urlSave);
                }
            }
        }

        // Save
        function Save(urlSave) {
            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)
            var data = {
                rec1: _service.encryptRecordFields($scope.SubSelected),     // 2.1.5.0 (2021-9-8)
                rec2: null
            };
            $http({
                method: 'POST',
                url: urlSave,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                $scope.callback_Action(response.data);      // Generic CallBack Handle
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        }


        // -------------------------------------------------------------------------------------------------------
        // Get Data 
        $scope.getData = function (params, option) {

            // Loading Data.....
            $scope.loadingStatus = _service.loadResourceString("status_LoadingData");

            // Clear existing data firstly
            $scope[$scope.cvItemsName] = [];

            $http({
                url: $scope.urlGetData,
                method: "POST",
                data: params,
                headers: $scope.tokenHeader
            })
           .then(function (response) {

               // Fetch Data to related CollectionView
               if ($scope.cvItemsName != null) {
                   // Data 
                   if (response.data.data) {
                       _service.decryptFields(response.data.data);             // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                       var data = _service.parseDateFormat(response.data.data);
                       $scope[$scope.cvItemsName] = new wijmo.collections.CollectionView(data);
                   }
                   // Contact Name List
                   $scope.lov_contactname = [];
                   if (response.data.cnts) {
                       $scope.lov_contactname = response.data.cnts;
                   }
               }

               // Highlight back to previous item in the datagrid.
               if (option != undefined) {
                   if (option !== null && $scope.dgCtrlName !== null && $scope.cvItemsName !== null) {
                       _service.selectGridRecordByIdx($scope[$scope.dgCtrlName], $scope[$scope.cvItemsName], option);
                   }
               }

           })
            .finally(function () {
                $scope.loadingStatus = "";
            });

        };

        // ----------------------------------------------------------------------------------------------------------------
        // Workaround for IE using datalist not refresh ng-model when item selected
        $scope.onCallerNameBlur = function ($event) {
            var target = $event.target;
            if (target) {
                if (target.value) {
                    if (!angular.equals($scope.SubSelected.CallerName, target.value)) {
                        $scope.SubSelected.CallerName = target.value;
                    }

                }
            }
        }

    }]);

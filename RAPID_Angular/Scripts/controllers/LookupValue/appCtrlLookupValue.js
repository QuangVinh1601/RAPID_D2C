// add controller to app module
app.controller('appCtrlLookupValue', ['$interval', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function($interval, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('baseCtrlMainDataGrid', { $scope: $scope });

        // 1.9.4.0 (2018-5-31)  Bug fix : collectionView use "items" instead of "sourceCollection"

        $scope.dgSetup = {
            autoHeight: {
                isEnabled: true,
                minHeight: 225,
                offHeightAdj: 35,
                offHeightAdjSM: 35,
                offsetElements: ['#navContainer', '#tabcontent']
            },
            selMode: "Row"
        };
        $interval(function () {
            $scope.$broadcast("datagrid:resize", "lookupvalue");          // Resize flexgrid
        }, 250);


        $scope.mvcController = "LookupValue"
        $scope.master_index_key = "LookupListTypeID_";


        // Cancel
        $scope.eventCancel = "lookupvalue:cancel";


        // Update
        $scope.eventUpdate = "lookupvalue:update";
        $scope.urlValidateUpdate = "LookupValue/ValidateUpdate";
        $scope.urlUpdate = "LookupValue/Update";

        // Delete
        $scope.eventRequestDelete = "lookupvalue:delete";
        $scope.titleDelete = "msg_title_Delete_LookupValue";         
        $scope.msgDelete = "msg_msg_Request_DeleteRecord";           


        // Add New 
        $scope.eventRequestAddNew = "lookupvalue:addnew";
        $scope.titleAddNew = "msg_title_Insert_LookupValue";          
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";

        // --------------------------------------------------------------------------------------------------------

        $scope.dgSetupLOV = {
            height: "275px",
            selMode: "Row"
        };

        $scope.urlGetData = "LookupValue/GetData";

        $scope.dgLOV = {
            ctrlName: null
        };


        // --------------------------------------------------------------------------------------------------------
        // Refresh Details Data
        $scope.refreshData = function () {
            if (angular.equals($scope.operMode, _enum.CRUD.Update)) {
                // resume original value and initial stage
                if ($scope.editItem.id > -1 && $scope.editItem.oldVal) {
                    var e = {
                        formId: $scope.formId,
                        refresh: { id: $scope.editItem.oldVal[$scope.master_index_key], field: $scope.master_index_key }
                    };
                    $scope.initStage();
                    $scope.$emit('mainform:refreshdata', e);
                }
            }
        };

        // --------------------------------------------------------------------------------------------------------
        // Click Cancel Buttion
        $scope.cancel = function (e) {
            $scope.refreshData();
        };


        // -------------------------------------------------------------------------------------------------------
        // Click Confirm Button
        $scope.onClickConfirm = function () {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            var data = {
                rec1: _service.encryptRecordFieldsList($scope.cvLOV.items),         // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: _service.encryptRecordFieldsList($scope.cvLOV_Delete)         // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            };

            $http({
                method: 'POST',
                url: $scope.urlValidateUpdate,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)

                var data = response.data;
                if (!data.isOK) {
                    _service.promptMessageBox(data);
                } else {
                    $scope.doUpdate();
                }
               
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        };


        $scope.doUpdate = function () {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            var data = {
                rec1: _service.encryptRecordFieldsList($scope.cvLOV.items),         // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: _service.encryptRecordFieldsList($scope.cvLOV_Delete)         // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            };

            $http({
                method: 'POST',
                url: $scope.urlUpdate,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                var data = response.data;
                if (!data.isOK) {
                    _service.promptMessageBox(data);
                }
                $scope.refreshData();
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });

        };


        // ------------------------------------------------------------------------------------------------------
        // Value Changed
        $scope.onValueChanged = function (newVal, oldVal) {
            // Do Nothing
        }

        // -------------------------------------------------------------------------------------------------------
        $scope.enterEditMode = function () {
            if ($scope.Selected && !angular.equals($scope.operMode, _enum.CRUD.Update)) {
                var index = $scope.cvPaging.items.indexOf($scope.Selected);
                if (index > -1) {
                    $scope.editItem.id = index;
                    $scope.editItem.oldVal = $scope.Selected;
                    $scope.isEnabled = {
                        confirm: true,
                        cancel: true
                    };
                    $scope.$parent.lockScreen = true;                           // Lock Screen
                    $scope.operMode = _enum.CRUD.Update;                        // Enter Edit Mode
                }
            }
        };

        // -------------------------------------------------------------------------------------------------------
        // Get Details Data
        $scope.loadingStatus = "";          // Loading Status
        $scope.cvLOV = [];
        $scope.cvLOV_Delete = [];
        $scope.SubSelected = null;
        $scope.getDetailsData = function (rec) {
            if (rec) {
                // Loading Data.....
                $scope.loadingStatus = _service.loadResourceString("status_LoadingData");

                // Clear existing data firstly
                $scope.getData_Clean();

                // Params
                var params = {
                    id: rec.LookupListTypeID_
                };

                // Do Get Data
                $http({
                    url: $scope.urlGetData,
                    method: "POST",
                    data: params,
                    headers: $scope.tokenHeader
                })
               .then(function (response) {
                   $scope.callback_GetData(response);
               })
                .finally(function () {
                    $scope.loadingStatus = "";
                });
            }
        };

        // --------------------------------------------------------------------------------------------------------
        // Clear Data before getData
        $scope.getData_Clean = function () {
            $scope.cvLOV = [];
            $scope.cvLOV_Delete = [];
            $scope.SubSelected = null;
        };

        // --------------------------------------------------------------------------------------------------------
        // CallBack GetData  (easy for customize)
        $scope.callback_GetData = function (response) {
            // Fetch Data to related CollectionView
            _service.decryptFields(response.data);    // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            var data = _service.parseDateFormat(response.data);
            $scope.cvLOV = new wijmo.collections.CollectionView(data);
            if (data.length > 0) {
                $scope.SubSelected = data[0];
            }
        };

        // --------------------------------------------------------------------------------------------------------
        // Sorting Column for Details flexgrid
        $scope.sortingColumn = function (s, e) {
            // Disable Sorting
            if (e) {
                e.cancel = true;
            }
        };

        // -------------------------------------------------------------------------------------------------------
        // Move Up/Down  Detail Row
        $scope.onMoveRowUp = function () {
            if ($scope.SubSelected && $scope.cvLOV) {
                if ($scope.cvLOV.items) {
                    var index = $scope.cvLOV.items.indexOf($scope.SubSelected);
                    if (index > 0) {
                        var src = index;
                        var dsc = index - 1;

                        // records swap position
                        var rec = $scope.cvLOV.items[src];
                        $scope.cvLOV.items[src] = $scope.cvLOV.items[dsc];
                        $scope.cvLOV.items[dsc] = rec;

                        if (typeof $scope.cvLOV.moveCurrentToPosition !== "undefined")        // 1.9.3.0 (2018-5-30)
                            $scope.cvLOV.moveCurrentToPosition(dsc);
                        if (typeof $scope.cvLOV.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                            $scope.cvLOV.refresh();

                        $scope.enterEditMode();
                    }
                }
            }
        };

        $scope.onMoveRowDown = function () {
            if ($scope.SubSelected && $scope.cvLOV) {
                if ($scope.cvLOV.items) {
                    var index = $scope.cvLOV.items.indexOf($scope.SubSelected);
                    if ((index > -1) && (index < ($scope.cvLOV.items.length - 1))) {
                        var src = index;
                        var dsc = index + 1;

                        // records swap position
                        var rec = $scope.cvLOV.items[src];
                        $scope.cvLOV.items[src] = $scope.cvLOV.items[dsc];
                        $scope.cvLOV.items[dsc] = rec;

                        if (typeof $scope.cvLOV.moveCurrentToPosition !== "undefined")        // 1.9.3.0 (2018-5-30)
                            $scope.cvLOV.moveCurrentToPosition(dsc);
                        if (typeof $scope.cvLOV.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                            $scope.cvLOV.refresh();

                        $scope.enterEditMode();
                    }
                }
            }
        };

        // -------------------------------------------------------------------------------------------------------
        // Detail Row Change
        $scope.dgSelectionChanged_Details = function (s, e) {
            if (e) {
                $scope.SubSelected = s.rows[e._rng._row]._data;
            }
        };

        // -------------------------------------------------------------------------------------------------------
        // Delete Details Row
        $scope.requestDelete = function (e) {
            if ($scope.SubSelected && $scope.cvLOV) {
                if ($scope.cvLOV.items) {
                    var index = $scope.cvLOV.items.indexOf($scope.SubSelected);
                    if (index > -1) {

                        $scope.cvLOV.items.splice(index, 1);     // Remove selected item from cvLOV

                        if($scope.SubSelected.CRUD !== "c")
                            $scope.cvLOV_Delete.push($scope.SubSelected);   // Insert Remove item in cvLOV_Delete

                        if ($scope.cvLOV.items.length > 0) {     // Update Highlighted item
                            $scope.cvLOV.moveCurrentToPosition(index);
                            $scope.SubSelected = $scope.cvLOV.items[index];
                        } else {
                            $scope.SubSelected = null;
                        }

                        if (typeof $scope.cvLOV.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                            $scope.cvLOV.refresh();

                        $scope.enterEditMode();
                    }
                }
            }
        };

        // -------------------------------------------------------------------------------------------------------
        // AddNew Details Row
        $scope.requestAddNew = function (e) {
            if ($scope.cvLOV && $scope.newRec) {                          // where $scope.newRec is loaded when webpage is loaded.
                if ($scope.cvLOV.items && $scope.Selected) {

                    // 2.1.5.0 (2021-9-13)
                    var index = $scope.cvLOV.items.indexOf($scope.SubSelected);
                    index = (index > -1) ? index : 0;                       

                    var newRec = _service.clone($scope.newRec);                     // Clone New Record
                    newRec.LookupListTypeID = $scope.Selected.LookupListTypeID_;    // Insert Master Index

                    $scope.SubSelected = newRec;
                    $scope.cvLOV.items.splice(index, 0, newRec);

                    if (typeof $scope.cvLOV.moveCurrentToPosition !== "undefined")        // 1.9.3.0 (2018-5-30)
                        $scope.cvLOV.moveCurrentToPosition(index);
                    if (typeof $scope.cvLOV.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                        $scope.cvLOV.refresh();

                    $scope.enterEditMode();

                   
                   
                }
            }
        };

        // -------------------------------------------------------------------------------------------------------
        // CellEditEnding (Detail Row)
        $scope.cellEditEnding = function (s, e) {
            if (s && e) {
                var r = e._rng._row;
                var c = e._rng._col;
                if (s.rows && s.columns && r > -1 && c > -1) {
                    var rec = s.rows[r]._data;
                    var binding = s.columns[c]._binding;
                    if (rec && binding) {
                        if (binding._path) {
                            var newVal = rec[binding._path];
                            var oldVal = s.activeEditor.value;
                            if (!angular.equals(newVal, oldVal)) {
                                $scope.enterEditMode();
                            }
                        }
                    }
                }
            }
        };

        // -------------------------------------------------------------------------------------------------------
        // Run Init Event Listener
        $scope.initEvtListener();

    }]);
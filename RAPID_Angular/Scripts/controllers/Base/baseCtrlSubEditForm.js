'use strict';

// add controller to app module
app.controller('baseCtrlSubEditForm', ['$scope', '$rootScope', '$http', '$compile', '_service', '_enum',
    function ($scope, $rootScope, $http, $compile, _service, _enum) {

        // ---------------------------------------------------------------------------------------------------
        $scope.isEnabled = {
            confirm: false,
            cancel: false
        };

        $scope.parent = $scope.$parent.$parent.$parent;  // mainGrid

        $scope.editItem = {
            oldVal: null,               // original unedited item
            options: []                 // special field changed that may need futher action  
        };

        $scope.watchSelected = false;    //  Disable Watch before resuming original item
        $scope.operMode = _enum.CRUD.Read;

        $scope.sr = null;               //  Service Type and ServiceType Value if invoke Service Request
        $scope.perm = null;             //  Permission

        $scope.master_index_key = null;      // e.g. ContactId
        $scope.index_key = null;             // e.g. ContactAttachmentId;
        $scope.effDate_key = null;           // e.g. C_TransEffDate

        // -------------------------------------------------------------------------------------------------------
        // Get Data 
        $scope.eventGetData = null;
        $scope.urlGetData = null;
        $scope.cvItemName = null;          // Refer to CollectionView key

        // -----------------------------------------------------------------------------------------------------
        // Service Request
        $scope.eventServiceRequestAddNew = null;  // e.g. "contactservicerequest:request_addnew"

        // ------------------------------------------------------------------------------------------------------
        // Update
        $scope.eventUpdate = null;          // e.g. contactaddress:update
        $scope.eventUpdateSR = null;        // e.g. contactaddress:update:servicerequest
        $scope.urlValidateUpdate = null;    // e.g. ContactAddress/ValidateUpdate
        $scope.urlUpdate = null;            // e.g. ContactAddress/Update

        // -----------------------------------------------------------------------------------------------------
        // DetectChanged
        $scope.eventDetectChanged = null;   // e.g. contactaddress:detectchanged

        // -----------------------------------------------------------------------------------------------------
        // Cancel

        $scope.eventCancel = null;      // e.g. contactaml:cancel

        // ------------------------------------------------------------------------------------------------------
        // Initialize Events Listener
        $scope.initEvtListener = function () {

            // --------------------------------------------------------------------------------------------------
            // Watch Value Changed
            if ($scope.cvItemName) {
                $scope.$watchCollection(function () { return $scope[$scope.cvItemName] }, function (newVal, oldVal, scope) {
                    $scope.onValueChanged(newVal, oldVal);
                });
            }

            // --------------------------------------------------------------------------------------------------
            // Get Data Event
            if ($scope.eventGetData !== null) {
                $scope.$on($scope.eventGetData, function (s, e) {
                    $scope.getData(e);
                });
            }

            // ---------------------------------------------------------------------------------------------------
            if ($scope.eventUpdate !== null) {
                $scope.$on($scope.eventUpdate, function (s, e) {
                    $scope.update();
                });
            }

            // Update (Service Request) Event
            if ($scope.eventUpdateSR !== null) {
                $rootScope.$on($scope.eventUpdateSR, function (s, e) {
                    $scope.updateSR(e);
                });
            }


            // ---------------------------------------------------------------------------------------------------
            // Cancel Button
            if ($scope.eventCancel !== null) {
                $scope.$on($scope.eventCancel, function (s, e) {
                    $scope.cancel(e);
                });
            }
            
            // ---------------------------------------------------------------------------------------------------
            // Detect Changed Event
            if ($scope.eventDetectChanged !== null) {
                $scope.$on($scope.eventDetectChanged, function (s, e) {
                    $scope.detectChanged(e);
                });
            }

        };

        // -------------------------------------------------------------------------------------------------------
        // Value Changed
        $scope.onValueChanged = function (newVal, oldVal) {
            if ($scope.watchSelected === true) {
                if ($scope.perm.u === true) {                                   // Has update permission
                    if (newVal[$scope.master_index_key] && oldVal[$scope.master_index_key]) {
                        if (angular.equals(newVal[$scope.master_index_key], oldVal[$scope.master_index_key])) {           // 
                            if (!angular.equals(newVal, oldVal)) {
                                if ($scope.operMode === _enum.CRUD.Read) {
                                    $scope.editItem.oldVal = oldVal;        // capture original item before entering Edit mode
                                    $scope.isEnabled = {
                                        confirm: true,
                                        cancel: true
                                    };
                                    $scope.parent.$parent.lockScreen = true;                      // Lock
                                }
                                $scope.operMode = _enum.CRUD.Update;

                                // ----------------------------------------------------
                                // Set Options or other further action here
                                $scope.valueChangedCustomize(newVal, oldVal);

                            }
                        }
                    }
                }
            } else {
                $scope.watchSelected = true;
            }
        };

        // -------------------------------------------------------------------------------------------------------
        // Value Changed Customize : For example, add options here
        $scope.valueChangedCustomize = function (newVal, oldVal) {
            // This should be overriden by devired controller. 
        }

        // -------------------------------------------------------------------------------------------------------
        // Detect Changed
        // This should be overriden by derived controller but only a few controller require this event.
        $scope.detectChanged = function (e) {
            // When user clicks is notified the detect Changed, update MasterData and Child Data
            if (e.main !== undefined && e.child !== undefined) {

                // Resume Confirm Button
                $scope.isEnabled.confirm = true;

                // Update Child 
                if ($scope.cvItemsName != null) {
                    var data1 = _service.parseDateFormat(e.child);
                    $scope[$scope.cvItemsName] = new wijmo.collections.CollectionView(data1);
                }

                // Update Main 
                var data2 = _service.parseDateFormat(e.main);
                _service.updateMasterSelected($scope, $scope.parent, data2);

                // Close Edit Form
                _service.hidePopup($scope[$scope.editFormName]);

                // Resume Read Mode
                $scope.operMode = _enum.CRUD.Read;

            }
        };

        // -------------------------------------------------------------------------------------------------------
        // Get Data 
        $scope.getData = function (params, option) {

            // Clear existing data firstly
            $scope[$scope.cvItemName] = {};

            $http({
                url: $scope.urlGetData,
                method: "POST",
                data: params,
                headers: $scope.tokenHeader
            })
           .then(function (response) {
               var data = _service.parseDateFormat(response.data);
               if (data.length > 0) {
                   var rec = _service.decryptRecordFields(data[0]);     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                   $scope[$scope.cvItemName] = rec;                     // Only single record for DataSegmentation
               } else {
                   $scope[$scope.cvItemName] = {};              // ??
               }
           })
            .finally(function () {
            });
        };

        // -------------------------------------------------------------------------------------------------------
        // CANCEL

        // Click Cancel Button  
        $scope.onClickCancel = function () {
            _service.promptMessageBox(
            {
                clickAction1: $scope.eventCancel,
                clickOption1: null,
                convert: true,
                icon: 'warning',
                title: 'msg_title_Cancel_Changes',
                content: 'msg_msg_Cancel_LostChanges',
                button1: 'btn_Yes',
                button2: 'btn_No',
                style_btn1: '',
                style_btn2: ''
            });
        };

        // Cancel Action
        $scope.cancel = function (e) {
            if ($scope.operMode != _enum.CRUD.Read) {
                // resume original value and initial stage
                if ($scope.editItem.oldVal) {
                    $scope.watchSelected = false;    //  Disable Watch before resuming original item
                    $scope[$scope.cvItemName] = $scope.editItem.oldVal;
                    _service.initStage($scope, $scope.parent);
                }
            }
        };


        // --------------------------------------------------------------------------------------------------------
        // CONFIRM

        $scope.onClickConfirm = function () {
            if (angular.equals($scope.operMode, _enum.CRUD.Update)) {
                // Invoke popup TranEffDate Dialog
                var e = {};
                e.event = $scope.eventUpdate;
                $scope.$emit("tranEffDtDlg:show", e);
            }
        };

        // -----------------------------------------------------------------------------------------------------------
        // UPDATE

        // Update
        $scope.update = function (e) {
            // Invoke Customer Service 
            var e = {
                event: $scope.eventUpdateSR,
                servicetype: $scope.sr.type,
                servicesubtype: $scope.sr.subtype
            };
            $rootScope.$broadcast($scope.eventServiceRequestAddNew, e);

        };

        // Update (Service Request)
        $scope.updateSR = function (e) {
           
            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            // Update Transaction Effective Date
            if ($scope.transEffDtDlg.date) {
                var rec = $scope[$scope.cvItemName];
                if (rec.hasOwnProperty($scope.effDate_key)) {
                    rec[$scope.effDate_key] = $scope.transEffDtDlg.date;
                }
            }

            // Save Data
            var rec1 = _service.encryptRecordFields($scope[$scope.cvItemName]);      // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            var data = {
                rec1: rec1,
                rec2: e
            };

            $http({
                method: 'POST',
                url: $scope.urlUpdate,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                $scope.callback_Action(response.data);
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        };

        // ------------------------------------------------------------------------------------------------------
        // CallBack Action
        $scope.callback_Action = function (data) {

            if (!data.isOK) {

                // Detect Changed Case
                if (data.main !== undefined && data.child !== undefined) {

                    // Disable Confirm Button
                    $scope.isEnabled.confirm = false;

                    // insert DetectChanged Event form MessageBox
                    data.clickAction1 = $scope.eventDetectChanged;
                    data.clickOption1 = { main: data.main, child: data.child };
                }

                _service.promptMessageBox(data);
            } else {
                var params = {};
                params[$scope.master_index_key] = $scope.Selected[$scope.master_index_key];
                $scope.getData(params);

                if (data.selected)
                    _service.updateMasterSelected($scope, $scope.parent, _service.decryptRecordFields(data.selected));  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                _service.initStage($scope, $scope.parent);

                $scope.operMode = _enum.CRUD.Read;
            }
        };

        // -------------------------------------------------------------------------------------------------------
        // Accordion Collapse Shown (get Data)
        $scope.onShownCollapse = function () {
            var params = {};
            params[$scope.master_index_key] = $scope.Selected[$scope.master_index_key];
            $scope.getData(params);
        };



    }]);
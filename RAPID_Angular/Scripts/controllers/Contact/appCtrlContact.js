'use strict';

// add controller to app module
app.controller('appCtrlContact', ['$interval', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function ($interval, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
         $controller('baseCtrlMainDataGrid', { $scope: $scope });

        // ------------------------------------------------------------------------------------------------------
        // Grid Config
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
    
        $scope.eventMainGridScrollIntoView = "datagrid:scrollintoview";

        // 2.0.2.0 (2018-10-10)
        $scope.call_interval_action = function () {
            $scope.$broadcast("datagrid:resize", "contact");                   // Resize flexgrid
            $scope.$broadcast($scope.eventMainGridScrollIntoView, "contact");   // Main Datagrid Record Scroll into view  (1.9.3.0 (2018-5-16))
        };


        $interval(function () {
            $scope.call_interval_action();
        }, 250);


        $scope.mvcController = "Contact"
        $scope.master_index_key = "ContactId";
        $scope.effDate_key = "TransEffDate_";

    

        // -----------------------------------------------------------------------------------------------------
        // Service Request
        $scope.eventServiceRequestAddNew = "contactservicerequest:request_addnew";

        // Cancel
        $scope.eventCancel = "contact:cancel";


        // ------------------------------------------------------------------------------------------------------
        // Add New 
        $scope.eventRequestAddNew = "contact:request_add_new";
        $scope.titleAddNew = "msg_title_Insert_Contact";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";

        $scope.eventAddNewDone = "contact:add_new:done";
        $scope.urlValidateAddNew = "Contact/ValidateAddNew";
        $scope.urlAddNew = "Contact/AddNew";


        // Update
        $scope.eventUpdate = "contact:update";
        $scope.eventUpdateSR = "contact:update:servicerequest";
        $scope.urlValidateUpdate = "Contact/ValidateUpdate";
        $scope.urlUpdate = "Contact/Update";


        // Delete
        $scope.eventRequestDelete = "contact:request_delete";
        $scope.titleDelete = "msg_title_Delete_Contact";
        $scope.msgDelete = "msg_msg_Request_DeleteRecord";

        $scope.eventDelete = "contact:delete";
        $scope.urlDelete = "Contact/Delete";

        // ----------------------------------------------------------------------------------------------
        // Run Init Event Listener
        $scope.initEvtListener();

 
        // -------------------------------------------------------------------------------------------------------
        // Value Changed Options
        $scope.valueChangedCustomize = function (newVal, oldVal) {
            // -----------------------------------------------------
            // BirthDate Changed
            if (!angular.equals(newVal.BirthDate, oldVal.BirthDate)) {
                var dob_option = { key: 'dob_change', value: 'true' };
                if (!_service.contains($scope.editItem.options, dob_option)) {
                    $scope.editItem.options.push(dob_option);
                }
            }
        };

        // --------------------------------------------------------------------------------------------------
        // ADD NEW
        $scope.confirmAddNew = function () {
            Validate($scope.urlValidateAddNew);
        }
      
        $scope.addNew = function (e) {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            // Save Data
            var data = {
                rec: _service.encryptRecordFields($scope.Selected)  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            };
            $http({
                method: 'POST',
                url: $scope.urlAddNew,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                var data = response.data;
                if (data.isOK) {
                    data.clickAction1 = $scope.eventAddNewDone;
                    data.clickOption1 = data.search;
                }
                _service.promptMessageBox(data);
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        };

        $scope.addNewDone = function (e) {
            $scope.doSimpleSearch(e);       // Function from Parent Controller (navCtrl)
        };

        // -----------------------------------------------------------------------------------------------------
        // Update

        // Override with validation part
        $scope.confirmUpdate = function () {
            Validate($scope.urlValidateUpdate, $scope.eventUpdate);
        }


        // -------------------------------------------------------------------------------------------------------
        // Common Private Function
        function Validate(urlValidate, nextEvent) {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            var data = {
                rec1: _service.encryptRecordFields($scope.Selected),  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: $scope.editItem.options
            };
            $http({
                method: 'POST',
                url: urlValidate,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                Callback_Validate(response.data, nextEvent);
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });

        };

        function Callback_Validate(data, nextEvent) {

            // Put nextEvent into e.event;
            var e = {};
            e.event = nextEvent;

            if (!data.isOK) {
                if (data.treeview) {

                    // Calling internal dialogs.ChangeDOB
                    $scope.dlgModel.isAnimated = true;
                    $scope.dlgModel.autoCollapse = true;
                    $scope.dlgModel.expandOnClick = true;
                    $scope.dlgModel.treeview = data.treeview;
                    $scope.dlgModel.clickAction1 = "tranEffDtDlg:show";           // Click Yes for Invoke popup TranEffDate dialog
                    $scope.dlgModel.clickOption1 = e;                              // then next action
                    $scope.dlgModel.title = data.title;
                    $scope.dlgModel.content = data.content;
                    $scope.dlgModel.button1 = data.button1;
                    $scope.dlgModel.button2 = data.button2;
                    //if ($scope.dlgModel.tv) {
                    //   $scope.dlgModel.tv.collapseToLevel(0);
                    //}
                    $scope.dialogs.ChangeDOB.show(true);
                }
                else {
                    // For some case, this is only warning (but not error) and hence we insert action and option here.
                    if (data.nextEvent) {
                        data.clickAction1 = "tranEffDtDlg:show";                // Click Yes for Invoke popup TranEffDate dialog
                        data.clickOption1 = e;                          // then next action
                    }
                    _service.promptMessageBox(data);
                }

            } else {
                if (angular.equals($scope.operMode, _enum.CRUD.Create)) {
                    $scope.addNew(null);
                } else if (angular.equals($scope.operMode, _enum.CRUD.Update)) {
                    $scope.$emit("tranEffDtDlg:show", e);    // Invoke popup TranEffDate Dialog
                }
            }
        };






   
}]);

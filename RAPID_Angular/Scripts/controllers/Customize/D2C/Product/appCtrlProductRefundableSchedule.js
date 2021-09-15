'use strict';


app.controller('appCtrlProductRefundableSchedule', ['$filter', '$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($filter, $controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubDataGrid', { $scope: $scope });


        $scope.cvRefundableSchedule = [];

        $scope.dgSetup = {
            height: "300px",
            selMode: "Row"
        };

        $scope.operMode = _enum.CRUD.Read;

        $scope.mvcController = "ProductRefundableSchedule";
        $scope.dgCtrlName = "dgRefundableSchedule";                     //  Refer to ctrlName of gridWrapper 
        $scope.editFormName = "edit_rfndschedule";                //  Refer to Edit Form Name
     
        $scope.parent = $scope.$parent.$parent.$parent;                 // navCtrl

        // -------------------------------------------------------------------------------------------------------
        $scope.SubSelected = {};            // Seleted Item from Sub datagrid

        // Context Menu
        $scope.cxtMnu = $scope.partial_rfnd.cxtMnu;       //  Context Menu

        $scope.master_index_key = "ProductId";
        $scope.index_key = "ProdRefundId";

        // ----------------------------------------------------------------------------------------------------------------------
        // Get Data
        $scope.eventGetData = "productrfndschedule:getdata";
        $scope.urlGetData = "ProductRefundableSchedule/GetData";
        $scope.cvItemsName = "cvRefundableSchedule";

        // Add New 
        $scope.eventRequestAddNew = "productrfndschedule:request_addnew";
        $scope.titleAddNew = "msg_title_Insert_RefundableSchedule";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";
        $scope.urlValidateAddNew = "ProductRefundableSchedule/ValidateAddNew";
        $scope.urlAddNew = "ProductRefundableSchedule/AddNew";

        // Update
        $scope.urlValidateUpdate = "ProductRefundableSchedule/ValidateUpdate";
        $scope.urlUpdate = "ProductRefundableSchedule/Update";

        // Delete 
        $scope.eventRequestDelete = "productrfndschedule:request_delete";
        $scope.titleDelete = "msg_title_Delete_RefundableSchedule";
        $scope.msgDelete = "msg_msg_Request_DeleteRecord";

        $scope.urlDelete = "ProductRefundableSchedule/Delete";

        // ----------------------------------------------------------------------------------------------------------------------
        // Add New
        $scope.confirmAddNew = function () {
            Validate($scope.urlValidateAddNew, $scope.urlAddNew);
        }

        // ----------------------------------------------------------------------------------------------------------
        // Update
        $scope.confirmUpdate = function () {
            Validate($scope.urlValidateUpdate, $scope.urlUpdate);
        }

        // --------------------------------------------------------------------------------------------------
        // Delete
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
                rec1: _service.encryptRecordFields($scope.SubSelected),     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: null
            };

            $http({
                method: 'POST',
                url: urlValidate,
                headers: $scope.tokenHeader,
                data: data          // 
            }).then(function (response) {

                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)

                var data = response.data;
                if (!data.isOK) {
                    _service.promptMessageBox(data);
                } else {
                    Save(urlSave);
                }
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        }

        // Save
        function Save(urlSave) {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            var data = {
                rec1: _service.encryptRecordFields($scope.SubSelected),     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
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

        // ----------------------------------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();

}]);

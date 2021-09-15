

app.controller('appCtrlClaimPendingItems', ['$filter', '$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($filter, $controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubDataGrid', { $scope: $scope });

         $scope.showButtons = false;

        $scope.cvPendingItems = [];

        $scope.dgSetup = {
            height: "275px",
            selMode: "Row"
        };


        // Edit Form Button. Always Enable.
        $scope.isEnabled = {
            confirm: true,
            cancel: true
        };

        $scope.parent = $scope.$parent.$parent.$parent;     // navCtrl

        $scope.dgCtrlName = "dgPendingItems";                 //  Refer to ctrlName of gridWrapper 
        $scope.editFormName = "edit_pendingitems";              //  Refer to Edit Form Name


        // ----------------------------------------------------------------------------------------------------------------------
        // Get Data
        $scope.eventGetData = "claimpendingitems:getdata";
        $scope.urlGetData = "ClaimPendingItems/GetData";
        $scope.cvItemsName = "cvPendingItems";




        // Add New 
        $scope.eventRequestAddNew = "claimpendingitems:request_addnew";
        $scope.titleAddNew = "msg_title_Insert_PendingItem";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";

        $scope.urlValidateAddNew = "ClaimPendingItems/ValidateAddNewOrUpdate";
        $scope.urlAddNew = "ClaimPendingItems/AddNew";

        // Update
        $scope.urlValidateUpdate = "ClaimPendingItems/ValidateAddNewOrUpdate";
        $scope.urlUpdate = "ClaimPendingItems/Update";


        // Delete
        $scope.eventRequestDelete = "claimpendingitems:request_delete";
        $scope.titleDelete = "msg_title_Delete_PendingItem";
        $scope.msgDelete = "msg_msg_Request_DeleteRecord";

        $scope.eventDelete = "claimpendingitems:delete";
        $scope.urlDelete = "ClaimPendingItems/Delete";


        $scope.master_index_key = "ClaimId";
        $scope.index_key = "FollowupId";

        $scope.mvcController = "ClaimPendingItems";



        // Context Menu
        $scope.cxtMnu = $scope.partial_pi.cxtMnu;       //  Context Menu

        // -------------------------------------------------------------------------------------------------------
        $scope.SubSelected = {};            // Seleted Item from Sub datagrid





        // ----------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();


        //-------------------------------------------------------------------------------------------------------------------------
        // ItemFormatter
        $scope.dgItemFormatter = function (panel, r, c, cell) {
            if (panel.cellType == wijmo.grid.CellType.Cell) {
                var col = panel.columns[c];
                var path = col._binding._path;
                var fld = ["FollowupDate"];
                if (_service.contains(fld, path)) {
                    $(cell).addClass("grid-col-blue-text");
                } 
            }
        };

        // ------------------------------------------------------------------------------------------------------------------
        // Completed CheckBox
        $scope.onCompletedChanged = function () {
            if ($scope.SubSelected.Completed) {
                $scope.SubSelected.Status_LookupKey = "IDX_FOLLOWUPSTATUS_COMPLETED";
                $scope.SubSelected.FollowupDate = $scope.today;
            } else {
                $scope.SubSelected.Status_LookupKey = "IDX_FOLLOWUPSTATUS_INPROGRESS";
                $scope.SubSelected.FollowupDate = null;
            }

        };



        // ------------------------------------------------------------------------------------------------------------------
        // 1) ConfirmAddNew 
        $scope.confirmAddNew = function () {
            Validate($scope.urlValidateAddNew, $scope.urlAddNew);
        }

        // ---------------------------------------------------------------------------------------------------------
        // UPDATE
        // Click Update
        $scope.onClickUpdate = function (row) {
            if (row > -1) {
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
                rec: _service.encryptRecordFields($scope.SubSelected)  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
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
                Save(urlSave);
            }
        }

        // Save
        function Save(urlSave) {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)
            var data = {
                rec1: _service.encryptRecordFields($scope.SubSelected), // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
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

}]);

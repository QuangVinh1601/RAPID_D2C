
'use strict';


app.controller('appCtrlPolicyClaim', ['$filter', '$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($filter, $controller, $scope, $rootScope, $http, $compile, _enum, _service) {
    $controller('baseCtrlSubDataGrid', { $scope: $scope });


        // -----------------------------------------------------------------------------------------------------------------------

        $scope.cvClaim = [];

        $scope.dgSetup = {
            height: "300px",
            selMode: "Row"
        };
      

        // ------------------------------------------------------------------------------------------------------------------------

        // Context Menu
        $scope.cxtMnu = $scope.partial_claim.cxtMnu;       //  Context Menu

        $scope.parent = $scope.$parent.$parent.$parent;  // navCtrl

        $scope.dgCtrlName = "dgClaim";              //  Refer to ctrlName of gridWrapper 
        $scope.editFormName = "edit_claim";         //  Refer to Edit Form Name

        $scope.operMode = _enum.CRUD.Read;

        $scope.mvcController = "PolicyClaim";
        $scope.master_index_key = "PolicyId";
        //$scope.index_key = "InsuredId";

        $scope.edit_form_title = null;

        // ----------------------------------------------------------------------------------------------------------------------
        // Get Data
        $scope.eventGetData = "policyclaim:getdata";
        $scope.urlGetData = "PolicyClaim/GetData";
        $scope.cvItemsName = "cvClaim";

        // -----------------------------------------------------------------------------------------------------------------------
        // Add New 
   //     $scope.eventRequestAddNew = "policyclaim:request_addnew";
        $scope.titleAddNew = "msg_title_Insert_Claim";
        $scope.msgAddNew = "msg_msg_Confirm_Insert_Claim";

        // ------------------------------------------------------------------------------------------------------------------------
        // Copy
    //    $scope.eventRequestCopy = "policyclaim:request_copy";
        $scope.titleCopy = "msg_title_Copy_Claim";
        $scope.msgCopy = "msg_msg_Request_CopyClaim";       


        // -------------------------------------------------------------------------------------------------------------------------
        // Delete
        $scope.eventRequestDelete = "policyclaim:request_delete";
        $scope.titleDelete = "msg_title_Delete_ClaimRecord";
        $scope.msgDelete = null;            // e.g. msg_msg_Request_DeleteRecord

        // ------------------------------------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();
     
        //-------------------------------------------------------------------------------------------------------------------------
        // Context Menu
        $scope.onClickContextMenu = function (s, e) {
            var action = s.selectedItem.action;
            var row = s.selectedItem.row;
            switch (action) {
                case "addnew":
                    $scope.onClickAddNew();
                    break;
                case "copy":
                    $scope.onClickCopy(row);
                    break;
                case "delete":
                    $scope.onClickDelete(row);
                    break;
            }
        };


        // ------------------------------------------------------------------------------------------------------------------------
        // Add 
        $scope.onClickAddNew = function () {
            $scope.$emit("messageBox:show",
           {
               clickAction1: "claiminsert:request_addnew",
               clickOption1: null,
               convert: true,
               icon: 'warning',
               title: $scope.titleAddNew,
               content: $scope.msgAddNew,
               button1: 'btn_Yes',
               button2: 'btn_No',
               style_btn1: '',
               style_btn2: ''
           });
        };


        // ------------------------------------------------------------------------------------------------------------------------
        // Copy

        $scope.onClickCopy = function (row) {
            if (row > -1) {
                var cv = $scope[$scope.cvItemsName];
                var sel = cv.items[row];
                var content = $scope.msgCopy + "|" + sel.ClaimNumber;

                $scope.$emit("messageBox:show",
                {
                    clickAction1: "claiminsert:request_copy",
                    clickOption1: sel,
                    convert: true,
                    icon: 'warning',
                    title: $scope.titleCopy,
                    content: content,
                    button1: 'btn_Yes',
                    button2: 'btn_No',
                    style_btn1: '',
                    style_btn2: ''
                });

            }
        };


        // -----------------------------------------------------------------------------------------------------------------------
        // Delete
        $scope.onClickDelete = function (row) {
            if (row > -1) {
                var cv = $scope[$scope.cvItemsName];
                var sel = cv.items[row];
                var data = {};
                var content = "";
                if (angular.equals(sel.AssessmentStatus_LookupKey, "IDX_CLAIMASSESSMENTSTATUS_RECORDCREATED")) {
                    content = "msg_msg_Delete_ClaimRecord_Confirm" + "|" + sel.ClaimNumber;
                    data = {
                        clickAction1: $scope.eventRequestDelete,
                        clickOption1: sel,
                        convert: true,
                        icon: 'warning',
                        title: $scope.titleDelete,
                        content: content,
                        button1: 'btn_Yes',
                        button2: 'btn_No',
                        style_btn1: '',
                        style_btn2: ''
                    };

                } else {
                    content = "msg_msg_Delete_ClaimRecord_NotAllow" + "|" + sel.ClaimNumber + "|" + sel.AssessmentStatus;
                    data = {
                        convert: true,
                        icon: 'error',
                        title: $scope.titleDelete,
                        content: content,
                        button1: 'btn_Yes',
                        style_btn1: ''
                    };
                }

                $scope.$emit("messageBox:show", data);
            }

        };

        $scope.requestDelete = function (e) {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            $http({
                method: 'POST',
                url: "PolicyClaim/Delete",
                headers: $scope.tokenHeader,
                data: { policyId: e.PolicyId, claimId: e.ClaimId }
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                $scope.callback_Action(response.data);
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        };

        // ------------------------------------------------------------------------------------------------------------------------
        // CallBack_Action
        $scope.callback_Action = function (data) {

            if (!data.isOK) {
                _service.promptMessageBox(data);
            }

            var params = { policyId: $scope.Selected.PolicyId };
            $scope.getData(params);


            //if (!angular.equals($scope.operMode, _enum.CRUD.Delete)) {
            //    _service.hidePopup($scope[$scope.editFormName]);
            //}

            if (data.selected)
                _service.updateMasterSelected($scope, $scope.parent, _service.decryptRecordFields(data.selected));  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            _service.initStage($scope, $scope.parent);

            $scope.operMode = _enum.CRUD.Read;

            // End of Process
            //$scope.isRunning = false;
        };


        // -----------------------------------------------------------------------------------------------------------------------
        // ItemFormatter
        // Use "ItemFormatter"  better than by CellTemplate
        $scope.dgItemFormatter = function (panel, r, c, cell) {
            if (panel.cellType == wijmo.grid.CellType.Cell) {
                var col = panel.columns[c];
                if (col._binding._path == 'ClaimNumber') {
                    var def = $scope.partial_claim.dgc.filter(function (x) { return x.binding == 'ClaimNumber' });
                    if (def[0]) {
                        if (def[0].href == true) {
                            var id = $scope.cvClaim._view[r].ClaimId;
                            cell.innerHTML = "<div><a ng-click='onClaimClick(" + id + ")'>" + cell.innerHTML + "</a></div>";
                            $compile(cell)($scope);   // link element to $scope and then ng-click will work.   
                        }
                    }
                }
            }
        }

        // 2.1.5.0 (2021-9-2)
        $scope.onClaimClick = function (id) {
            var qs = "id=" + id + "&related_case=true";
            $scope.LocHrefWithToken(qs, "Claim");
        };


}]);


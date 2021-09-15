app.controller('appCtrlDDProcess', ['$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubDataGrid', { $scope: $scope });

        $scope.cvDDProcess = [];
        $scope.dgDDProcess = null;                      // Please declare this here, otherwise selectGridRecordByIdx() not work    

        $scope.dgSetup = {
            height: "300px",
            selMode: "Row"
        };
       
        // Edit Form Button. Always Enable.
        $scope.isEnabled = {
            confirm: true,
            cancel: true
        };

        $scope.parent = $scope.$parent.$parent.$parent;     // navCtrl

        $scope.dgCtrlName = "dgDDProcess";                      //  Refer to ctrlName of gridWrapper 
        $scope.editFormName = "edit_ddprocess";              //  Refer to Edit Form Name

        $scope.operMode = _enum.CRUD.Read;
        $scope.eventGetData = "policyddprocess:getdata";
        $scope.urlGetData = "PolicyDirectDebitProcess/GetData";
        $scope.cvItemsName = "cvDDProcess";

        $scope.master_index_key = "PolicyId";
        $scope.index_key = "DDProcessTxID";

        $scope.mvcController = "PolicyDirectDebitProcess";

        // -------------------------------------------------------------------------------------------------------
        $scope.SubSelected = {};            // Seleted Item from Sub datagrid

        // Add New 
        $scope.eventRequestAddNew = "policyddprocess:request_addnew";
        $scope.titleAddNew = "msg_title_DDProcess_AddNew";
        $scope.msgAddNew = "msg_msg_DDProcess_InsertNewRecord";

        $scope.eventAddNew = "policyddprocess:addnew";
        $scope.urlAddNew = "PolicyDirectDebitProcess/AddNew";

        // Update
        $scope.eventUpdate = "policyddprocess:update";
        $scope.urlUpdate = "PolicyDirectDebitProcess/Update";


        // Context Menu
        $scope.cxtMnu = $scope.partial_dd.cxtMnu;       //  Context Menu


        // --------------------------------------------------------------------------------------------------
        // Click Add New
        $scope.doRequestAddNew = function (e) {
            // Load New Record with default value
            var params = {};
            params[$scope.master_index_key] = $scope.Selected[$scope.master_index_key];

            _service.ajax('GET', $scope.url.appPath, $scope.mvcController, "NewRecord", $scope.tokenHeader, params).then(function (data) {
                if (data) {
                    if (data.isOK) {
                        $scope.operMode = _enum.CRUD.Create;
                        $scope.SubSelected = _service.parseDateFormat(_service.decryptRecordFields(data.data));  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                        _service.showPopup($scope[$scope.editFormName]);

                    } else {
                        // Prompt Message Box
                        _service.promptMessageBox(data);
                    }
                }
            });
        };

        // --------------------------------------------------------------------------------------------------
        // ADD NEW
        // 1) ConfirmAddNew 
        $scope.confirmAddNew = function () {
            Save($scope.urlAddNew);
        }

        // --------------------------------------------------------------------------------------------------
        // UPDATE
        // 1) ConfirmUpdate
        $scope.confirmUpdate = function () {
            Save($scope.urlUpdate);
        }

        // ---------------------------------------------------------------------------------------------------------
        // Common Private fuction

        // Save
        function Save(urlSave) {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            // Save Data
            var data = {
                rec1: _service.encryptRecordFields($scope.SubSelected),     // 2.1.5.0 (2021-9-8),
                rec2: $scope.editItem.options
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

        // CallBack Action
        $scope.callback_Action = function (data) {

            // Error Message
            if (!data.isOK) {

                if (data.options) {
                    if(data.options.length > 0)
                       $scope.editItem.options = $scope.editItem.options.concat(data.options);
                }

                _service.promptMessageBox(data);
            }


            // Save Success
            if (data.isSave) {
                var params = {};
                params[$scope.master_index_key] = $scope.SubSelected[$scope.master_index_key];

                var option = null;
                if (angular.equals($scope.operMode, _enum.CRUD.Update)) {
                    option = { id: $scope.SubSelected[$scope.index_key], field: $scope.index_key };
                }

                $scope.getData(params, option);

                if (!angular.equals($scope.operMode, _enum.CRUD.Delete)) {
                    _service.hidePopup($scope[$scope.editFormName]);
                }

                 // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                if (data.selected)
                    _service.updateMasterSelected($scope, $scope.parent, _service.decryptRecordFields(data.selected));

                $scope.operMode = _enum.CRUD.Read;
                $scope.editItem.options = [];
            }

        };


        // -----------------------------------------------------------------------------------------------
        // ItemFormatter
        // Use "ItemFormatter"  better than by CellTemplate
        $scope.dgItemFormatter = function (panel, r, c, cell) {
            if (panel.cellType == wijmo.grid.CellType.Cell) {
                var col = panel.columns[c];
                if (col._binding._path == 'SignatureStatus') {
                    var lk = $scope.cvDDProcess._view[r].SignatureStatus_LookupKey;
                    switch (lk) {
                        case "IDX_SIGNATURESTATUS_WAITINGFORSIGNATURE":
                            $(cell).addClass("grid-col-dark-grey-text");
                            break;
                        case "IDX_SIGNATURESTATUS_WAITINGFORSENDTOBANK":
                            $(cell).addClass("grid-col-indigo-text");
                            break;
                        case "IDX_SIGNATURESTATUS_WAITINGFORBANKVERIFICATION":
                            $(cell).addClass("grid-col-blue-text");
                            break;
                        case "IDX_SIGNATURESTATUS_SUCCESS":
                            $(cell).addClass("grid-col-green-text");
                            break;
                        case "IDX_SIGNATURESTATUS_REJECTED":
                            $(cell).addClass("grid-col-red-text");
                            break;
                        case "IDX_SIGNATURESTATUS_VOID":
                            $(cell).addClass("grid-col-brown-text");
                            break;
                    }
                } else if (col._binding._path == 'RejectReasonCode') {
                    $(cell).addClass("grid-col-red-text");
                }
            }
        };

        // -----------------------------------------------------------------------------------------------
        // Workaround for IE using datalist not refresh ng-model when item selected
        $scope.onBankCodeBlur = function ($event) {
            var target = $event.target;
            if (target) {
                if (target.value) {
                    if (!angular.equals($scope.SubSelected.BankCode, target.value)) {
                        $scope.SubSelected.BankCode = target.value;
                    }
                }
            }
        }

        $scope.onRejectedReasonBlur = function ($event) {
            var target = $event.target;
            if (target) {
                if (target.value) {
                    if (!angular.equals($scope.SubSelected.RejectReasonCode, target.value)) {
                        $scope.SubSelected.RejectReasonCode = target.value;
                    }
                }
            }
        }


        // -----------------------------------------------------------------------------------------------
        // Filter Account Type from DD Process
        $scope.criteriaDDProcess = function (prod_code) {
            return function (x) {
                var dda = true;
                if ($scope.lov_ddsetupmethod) {
                    dda = ($scope.lov_ddsetupmethod.indexOf(x.key_setupmethod) > -1);
                }
                return (x.prod_code === prod_code) && dda;
            };
        };


        // -----------------------------------------------------------------------------------------------
        // 2.0.8.0 (2019-8-5)
        $scope.$on("policyddprocess:checkreminder:yes", function (s, e) {
            $scope.checkReminderYes();
        });

        $scope.checkReminderYes = function () {
            // This should be overriden by devired controller. 
        };

        $scope.$on("policyddprocess:checkreminder:no", function (s, e) {
            $scope.checkReminderNo();
        });

        $scope.checkReminderNo = function () {
            // This should be overriden by devired controller. 
        };

        // ----------------------------------------------------------------------------------------------
        // 2.1.1.0 (2021-3-16)
        $scope.disabledUI = function () {
            var ret = false;
            if ($scope.SubSelected) {
                ret = ($scope.SubSelected.SignatureStatus_LookupKey == 'IDX_SIGNATURESTATUS_VOID') ||
                      ($scope.SubSelected.SignatureStatus_LookupKey == 'IDX_SIGNATURESTATUS_SUCCESS') ||
                      ($scope.SubSelected.SignatureStatus_LookupKey == 'IDX_SIGNATURESTATUS_REJECTED');
            }
            return ret;
        };


        // ----------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();

    }]);



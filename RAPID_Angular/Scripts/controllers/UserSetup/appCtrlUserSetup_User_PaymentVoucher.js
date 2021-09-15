app.controller('appCtrlUserSetup_User_PaymentVoucher', ['$filter', '$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($filter, $controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubDataGrid', { $scope: $scope });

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


        $scope.delVoucher = [];

        $scope.cvVoucherConv = [];
        $scope.cvVoucherTAK = [];
        $scope.ca = {
            Creation_CONV: false,
            Approval_CONV: false,
            Creation_TAK: false,
            Approval_TAK: false
        };

        $scope.dgSetupVoucherConv = {
            height: "250px",
            selMode: "Row"
        };

        $scope.dgSetupVoucherTAK = {
            height: "250px",
            selMode: "Row"
        };


        // -----------------------------------------------------------------------------------------------------
        // Cancel
        $scope.eventCancel = "user:paymentvoucher:cancel";

        $scope.onClickCancel = function () {
            // Prompt Messagebox for confirming "Cancel" Action.
            $scope.$emit("messageBox:show",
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


        $scope.$on($scope.eventCancel, function (s, e) {
            RefreshData();
        });
      


        // ------------------------------------------------------------------------------------------------------
        $scope.onClickConfirm = function () {
            var rec = {
                ca: $scope.ca,
                conv: $scope.cvVoucherConv.sourceCollection,
                tak: $scope.cvVoucherTAK.sourceCollection
            };


            $http({
                method: 'POST',
                url: 'UserPaymentVoucher/ValidateUpdate',
                headers: $scope.tokenHeader,
                data: { rec1: rec, rec2: null }
            }).then(function (response) {
                Callback_Validate(response.data, rec);
            }, function (response) {

            });
        }

      

        function Callback_Validate(data, rec) {
            if (!data.isOK) {
                _service.promptMessageBox(data);
            } else {
              Save(rec);
            }
        };

        function Save(rec) {
            var rec2 = $scope.delVoucher.length > 0 ? $scope.delVoucher : null;
            $http({
                method: 'POST',
                url: 'UserPaymentVoucher/Update',
                headers: $scope.tokenHeader,
                data: { rec1: rec, rec2: rec2 }
            }).then(function (response) {
                var data = response.data;
                if (!data.isOK) {
                    _service.promptMessageBox(data);
                } else {
                    RefreshData();
                }

            }, function (response) {
                
            });

        };

        function RefreshData() {
            if ($scope.operMode != _enum.CRUD.Read) {
                // resume original value and initial stage
                if ($scope.editItem.oldVal) {
                    $scope.parent.lockScreen = false;
                    $scope.getData({ UserID_: $scope.editItem.oldVal.UserID_ });
                    $scope.watchSelected = false;    //  Disable Watch before resuming original item
                    $scope[$scope.cvItemName] = $scope.editItem.oldVal;
                    _service.initStage($scope, $scope.parent);
                }
            }
        };


        // ------------------------------------------------------------------------------------------------------
        // Context Menu
        $scope.menuItemFormatter = function (row, takaful) {

            var mnu = (takaful == 'true') ? $scope.partial_voucher_tak.cxtMnu : $scope.partial_voucher_conv.cxtMnu;
            return _service.cxtMenuItemFormatter(mnu, row);
        };

        $scope.onClickContextMenu = function (s, e, takaful) {
            var action = s.selectedItem.action;
            var row = s.selectedItem.row;
            switch (action) {
                case "addnew":
                    $scope.onClickAddNew(takaful);
                    break;
                case "delete":
                    $scope.onClickDelete(row, takaful);
                    break;
            }
        };


        // ------------------------------------------------------------------------------------------------------
        // Click Add New

        $scope.eventRequestAddNew = "user:paymentvoucher:request_add_new";
        $scope.titleAddNew = "msg_title_Insert_PaymentVoucher_Permission";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";


        $scope.onClickAddNew = function (takaful) {
            $scope.$emit("messageBox:show",
           {
               clickAction1: $scope.eventRequestAddNew,
               clickOption1: takaful,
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

        $scope.doRequestAddNew = function (e) {
            
            var params = {
                userId: $scope.Selected.UserID_,
                takaful: (e == 'true') ? true : false
            }

            // Do Get Data
            $http({
                url: 'UserPaymentVoucher/NewRecord',
                method: "GET",
                params: params,
                headers: $scope.tokenHeader
            })
           .then(function (response) {
               if (response.data) {
                   var data = _service.parseDateFormat(response.data);

                   var cv = (e == 'true') ? $scope.cvVoucherTAK : $scope.cvVoucherConv;
                   if (cv) {
                       cv.sourceCollection.unshift(data);
                       if (typeof $scope.cv.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                           cv.refresh();
                       if (typeof $scope.cv.moveCurrentToFirst !== "undefined")                      // 1.9.3.0 (2018-5-30)
                            cv.moveCurrentToFirst();
                       $scope.enterEditMode();
                   }
                 
               }
               
           })
            .finally(function () {
              
            });
        };


        // ------------------------------------------------------------------------------------------------------
        // Click Delete
        $scope.eventRequestDelete = "user:paymentvoucher:request_delete";
        $scope.titleDelete = "msg_title_Remove_PaymentVoucher_Permission";
        $scope.msgDelete = "msg_msg_Request_DeleteRecord";

        $scope.onClickDelete = function (row, takaful) {

            var option = {
                row: row,
                takaful: takaful
            };

            $scope.$emit("messageBox:show",
            {
                clickAction1: $scope.eventRequestDelete,
                clickOption1: option,                          
                convert: true,
                icon: 'warning',
                title: $scope.titleDelete,
                content: $scope.msgDelete,
                button1: 'btn_Yes',
                button2: 'btn_No',
                style_btn1: '',
                style_btn2: ''
            });
        };

        $scope.requestDelete = function (e) {
            if (e) {
                var cv = (e.takaful == 'true') ? $scope.cvVoucherTAK : $scope.cvVoucherConv;
                var index = e.row;
                if (cv && index > -1) {

                    if (cv.sourceCollection) {
                        var rec = cv.sourceCollection[index];
                        if (rec.CRUD !== "c") {
                            $scope.delVoucher.push(rec);
                        }
                        cv.sourceCollection.splice(index, 1);
                        if (cv.sourceCollection.length > 0) {
                            cv.moveCurrentToPosition(index);
                        }
                        if (typeof $scope.cv.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                            cv.refresh();
                        $scope.enterEditMode();
                    }
                }
            }
        };

        // -------------------------------------------------------------------------------------------------------
        // Enter Edit Mode
        $scope.enterEditMode = function () {
            if ($scope.Selected && !angular.equals($scope.operMode, _enum.CRUD.Update)) {
                var index = $scope.cvPaging.sourceCollection.indexOf($scope.Selected);
                if (index > -1) {
                    $scope.editItem.id = index;
                    $scope.editItem.oldVal = $scope.Selected;
                    $scope.isEnabled = {
                        confirm: true,
                        cancel: true
                    };
                    $scope.parent.lockScreen = true;                           // Lock Screen
                    $scope.operMode = _enum.CRUD.Update;                        // Enter Edit Mode
                }
            }
        };


        // -------------------------------------------------------------------------------------------------------
        // Get Data 
        $scope.eventGetData = "paymentvoucher:getdata";
        $scope.urlGetData = "UserPaymentVoucher/GetData";

        $scope.mvcController = "UserPaymentVoucher";
        $scope.master_index_key = "UserID_";
        //$scope.index_key = "BeneficiaryId";

      
        // Clear Data before getData
        $scope.getData_Clean = function () {

            $scope.cvVoucherConv = [];
            $scope.cvVoucherTAK = [];
            $scope.ca = {
                Creation_CONV: false,
                Approval_CONV: false,
                Creation_TAK: false,
                Approval_TAK: false
            };
        };

        // CallBack GetData  (easy for customize)
        $scope.callback_GetData = function (response, option, option2) {

            var data = response.data;

            if (data.ca) {
                $scope.ca = data.ca;
            }

            if (data.conv) {
                $scope.cvVoucherConv = new wijmo.collections.CollectionView(data.conv);
            }

            if (data.tak) {
                $scope.cvVoucherTAK = new wijmo.collections.CollectionView(data.tak);
            }

            $scope.delVoucher = [];
          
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

                                if (rec.CRUD === 'r')
                                    rec.CRUD = 'u';

                                $scope.enterEditMode();
                            }
                        }
                    }
                }
            }
        };

        // ----------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();

    }]);
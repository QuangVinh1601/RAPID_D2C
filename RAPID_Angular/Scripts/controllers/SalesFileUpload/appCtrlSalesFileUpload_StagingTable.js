
// add controller to app module
app.controller('appCtrlSalesFileUpload_StagingTable', ['$interval', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function ($interval, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('baseCtrlMainDataGrid', { $scope: $scope });

        // 1.9.4.0 (2018-5-31)  Bug fix : collectionView use "items" instead of "sourceCollection"

        // ------------------------------------------------------------------------------------------------------------------
        // put my $scope to parent scope 'navCtrl'
        $scope.$parent.$parent.child = $scope;

        $scope.childItemsPath = "_children";    // 1.9.5.0 (2018-6-1)
        $scope.deleteMode = false;              // 1.9.5.0 (2018-6-1)
        $scope.frozenColumns = 0;               // 1.9.5.0 (2018-6-1)

        $scope.formId = 'sfu_staging';     // Overwritten as there is more than 1 main datagrid in SFU module. 

        $scope.eventMainGridScrollIntoView = "datagrid:scrollintoview";     // 1.9.3.0

        // ------------------------------------------------------------------------------------------------------------------
        // Grid Config
        $scope.dgSetup = {
            autoHeight: {
                isEnabled: true,
                minHeight: 240,
                offHeightAdj: 125,
                offHeightAdjSM: 125,
                offsetElements: ['#navContainer', '#tabcontent']
            },
            selMode: "Row"
        };

        $scope.mvcController = "SalesFileUpload";
        $scope.master_index_key = "SalesFileUploadId";

        // ---------------------------------------------------------------------------------------------------------------------
        // (calling from Parent)
        $scope.setPagingData = function (data) {
            var cvPaging = new wijmo.collections.CollectionView(data);
            $scope.cvPaging = cvPaging;
            return $scope.cvPaging;
        };

        $scope.moveToPageExtraParams = function (params) {
            if (params) {
                params['show_all_users'] = $rootScope.showAllUsers;
                params['delete_mode'] = $scope.deleteMode;                  // 1.9.5.0 (2018-6-4)

                if ($scope.showAllRec) {
                    params["show_all_rec"] = $scope.showAllRec;
                    $scope.showAllRec = false;
                }
            }
        };

        $scope.simpleSearchExtraParams = function (params) {
            if (params) {
                params['show_all_users'] = $rootScope.showAllUsers;
            }
        }

        $scope.advSearchCountExtraParams = function (params) {
            if (params) {
                params['show_all_users'] = $rootScope.showAllUsers;
            }
        }

        $scope.advSearchShowDataExtraParams = function (params) {
            if (params) {
                params['show_all_users'] = $rootScope.showAllUsers;
            }
        }

        $scope.resetExtraParams = function (params) {
            if (params) {
                params['show_all_users'] = $rootScope.showAllUsers;
            }
        };

        // ---------------------------------------------------------------------------------------------------------------------
        // Value Changed
        $scope.onValueChanged = function (newVal, oldVal) {
            if ($scope.watchSelected === true && !$scope.deleteMode) {
                if ($scope.perm.u === true && !angular.equals($scope.operMode, _enum.CRUD.Create)) {                                           // Has Update Permission
                    if (newVal[$scope.master_index_key] && oldVal[$scope.master_index_key]) {
                        if (angular.equals(newVal[$scope.master_index_key], oldVal[$scope.master_index_key])) {       // same index
                            if (!angular.equals(newVal, oldVal)) {                      // but content is updated


                           
                              //  var d = _service.compareObjects(newVal, oldVal);        // For Debug


                                var len = $scope.cvPaging.items.length;
                                if (len > 0) {

                                    var index = $scope.cvPaging.items.indexOf(newVal);

                                    // If it is not main record, search on children
                                    var item = null;
                                    var sub_index = null;
                                    if (index == -1) {
                                        for (var i = 0; i < len; i++) {
                                            item = $scope.cvPaging.items[i];        // Main Record
                                            // 2.0.2.0 (2018-10-15)  Bug Fix
                                            if (item._children) {
                                                if (item._children.length > 0) {
                                                    sub_index = item._children.indexOf(newVal);
                                                    if (sub_index > -1) {
                                                        index = i;                                    // Found index of main record
                                                        break;
                                                    }
                                                }
                                            }
                                        }
                                    }


                                    if (index > -1) {

                                        // -----------------------------------------------------
                                        if (angular.equals($scope.operMode, _enum.CRUD.Read)) {
                                            $scope.editItem.id = index;

                                            if (item && sub_index > -1) {
                                                var mainOldVal = _service.clone(item);
                                                mainOldVal._children[sub_index] = oldVal;
                                                $scope.editItem.oldVal = mainOldVal;                         // capture original item before entering Edit mode
                                                $scope.editItem.childOldVal = oldVal;
                                            }
                                            else {
                                                $scope.editItem.oldVal = oldVal;                            // capture original item before entering Edit mode
                                            }
                                           

                                            $scope.isEnabled = {
                                                confirm: true,
                                                cancel: true
                                            };
                                            $scope.$parent.$parent.$parent.$parent.lockScreen = true;                                   // Lock Screen
                                            $scope.$parent.lockScreen = true;
                                        }

                                        // If not at Create Mode, enter Update Mode.
                                        $scope.operMode = _enum.CRUD.Update;

                                        // Refresh Main DataGrid
                                        $scope.cvPaging.refresh();
                                    }
                                }
                            }
                        }
                    }
                }
              
            }
            else {
                $scope.watchSelected = true;
            }
        };

        // ---------------------------------------------------------------------------------------------------------------------
        // Update
        $scope.confirmUpdate = function () {
            // Save Data
            var data = {
                rec1: _service.encryptRecordFields($scope.Selected),        // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: null
            };
            $http({
                method: 'POST',
                url: 'SalesFileUpload/Update',
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                $scope.callback_Action(response.data);
            }, function (response) {

            });
        };

        // ---------------------------------------------------------------------------------------------------------------------
        // Delete

        $scope.eventRequestDelete = "salesfileupload:request_delete";
        $scope.titleDelete = "msg_title_Delete_SalesFilesUpload";
        $scope.msgDelete = "msg_msg_Request_DeleteRecord_SalesFileUpload";
        $scope.urlDelete = "SalesFileUpload/Delete";

        $scope.onClickDelete = function (data) {
            if (data) {
               var content = $scope.msgDelete + "|" + data.SequenceNo;
                $scope.$emit("messageBox:show",
                {
                    clickAction1: $scope.eventRequestDelete,
                    clickOption1: data.SalesFileUploadId,                          // 
                    convert: true,
                    icon: 'warning',
                    title: $scope.titleDelete,
                    content: content,
                    button1: 'btn_Yes',
                    button2: 'btn_No',
                    style_btn1: '',
                    style_btn2: ''
                });

            }
           
        };

        $scope.requestDelete = function (e) {
            if (e > -1 && $scope.cvPaging) {  // e = SalesFileUploadId

                var lst = $filter('filter')($scope.cvPaging.items, {SalesFileUploadId: e }, true);
                if (lst.length > 0) {
                    $scope.operMode = _enum.CRUD.Delete;
                    var data = {
                        rec1: _service.encryptRecordFields(lst[0]),  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                        rec2: null
                    };
                    $http({
                        method: 'POST',
                        url: $scope.urlDelete,
                        headers: $scope.tokenHeader,
                        data: data
                    }).then(function (response) {
                        $scope.callback_Action(response.data);      // Generic CallBack Handle
                    }, function (response) {

                    });
                }

            }

        };

        // ---------------------------------------------------------------------------------------------------------------------
        // Cancel
        $scope.eventCancel = "salesfileupload:cancel";

        $scope.cancel = function (e) {
            if (angular.equals($scope.operMode, _enum.CRUD.Update)) {
                // resume original value and initial stage
                if ($scope.editItem.id > -1 && $scope.editItem.oldVal) {
                    $scope.watchSelected = false;    //  Disable Watch before resuming original item
                    $scope.Selected = $scope.editItem.childOldVal ? $scope.editItem.childOldVal : $scope.editItem.oldVal;  // upload child if exists
                    $scope.cvPaging.items[$scope.editItem.id] = $scope.editItem.oldVal;
                    if (typeof $scope.cvPaging.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                        $scope.cvPaging.refresh();
                    $scope.initStage();
                }
            }
        };

        // ---------------------------------------------------------------------------------------------------------------------
        // Tab Click
        $scope.$on("sfu:tab_salesuploadstaging", function (s, e) {

            $scope.$emit("mainform:currentform", $scope.formId);                        // Change to Current Form
            $scope.onReturnDetailsScreen();                                             // Return to Non-delete mode
            if ($scope.cvPaging) {
                if (typeof $scope.cvPaging.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                    $scope.cvPaging.refresh();
            }
        });

        // ---------------------------------------------------------------------------------------------------------------------
        // ItemFormatter
        $scope.dgItemFormatter = function (panel, r, c, cell) {

            var row = null;
            var rec_type_id = null;

            if (panel.cellType === wijmo.grid.CellType.Cell) {

                row = panel.rows[r];
                rec_type_id = row._data.RecordTypeId;             // RecordTypeId 

                var col = panel.columns[c];
                if (col._binding._path === 'RecordType') {
                    var color = $scope.getColor(rec_type_id);
                    cell.innerHTML = '<div style="color:' + color + '">' + cell.innerHTML + '</div>';
                } else if (col._binding._path === 'ErrorReason') {
                    cell.innerHTML = '<div class="text-danger" ><span>' + cell.innerHTML + '</span></div>';
                }
            } else if (panel.cellType === wijmo.grid.CellType.RowHeader && c == 0) {

                // 1.9.5.0 (2018-6-5)   No Need Individual Delete
                cell.innerHTML = "";        // remove glyphicon glyphicon-chevron-down

                //row = panel.rows[r];
                //rec_type_id = row._data.RecordTypeId;             // RecordTypeId 

                //// 1.9.5.0 (2018-6-4)
                //var bClear = (rec_type_id != 1 && !$scope.deleteMode) || $scope.deleteMode;
                //if (bClear) {
                //    cell.innerHTML = "";        // remove glyphicon glyphicon-chevron-down
                //}
            }
 
        };

        $scope.getColor = function (rec_type_id) {
            var color = "black";
            switch (rec_type_id) {
                case 1:
                    color = "blue";
                    break;
                case 2:
                    color = "red";
                    break;
                case 3:
                    color = "magenta";
                    break;
                case 4:
                    color = "green";
                    break;
                case 5:
                    color = "yellow";
                    break;
                case 6:
                    color = "brown";
                    break;
            }
            return color;
        };

        // ---------------------------------------------------------------------------------------------------------------------
        // For Sales File Upload, we also need "data" field (row data from flexgrid)
        $scope.menuItemFormatter = function (row, data) {
            var items = [];
            if (data && !$scope.deleteMode) {       // 1.9.5.0 (2018-6-4)
                var cxtMnu = _service.clone($scope.cxtMnu);
                angular.forEach(cxtMnu, function (value, key) {
                    if (value.isAllow != undefined) {
                        value.isAllow = value.isAllow & !$rootScope.isConfirmShowAllUsers;
                    }
                });
                items = (data.RecordTypeId === 1) ? _service.cxtMenuItemFormatter(cxtMnu, row, data) : [];
            }
            return items;
        };

        $scope.onClickContextMenu = function (s, e) {
            var action = s.selectedItem.action;
            var data = s.selectedItem.data;
            if (data && action == "delete") {
                $scope.onClickDelete(data);
            }
        };

        // ---------------------------------------------------------------------------------------------------------------------
        // Show All Users
        //$scope.transferUser = null;
        //$scope.lst_sfu_users = null;
        $scope.eventTransfer = "sfu:transfer";

        $scope.transfer = {
            lst_sfu_users: null,
            user_id: null
        };


        //$rootScope.showAllUsers = false;         
       // $rootScope.isConfirmShowAllUsers = false;
    
        $scope.onClickShowAllUsers = function () {
            if ($rootScope.showAllUsers) {
                $scope.$emit("messageBox:show",
                {
                    clickAction1: 'sfu:showallusers:confirm',
                    clickOption1: null,
                    clickAction2: 'sfu:showallusers:cancel',
                    clickOption2: null,
                    convert: true,
                    icon: 'info',
                    title: 'msg_title_ShowAllOtherSalesRec',
                    content: 'msg_msg_ShowAllOtherSalesRec',
                    button1: 'btn_Yes',
                    button2: 'btn_No',
                    style_btn1: '',
                    style_btn2: ''
                });
            } else {
                $scope.cancelShowAllUsers();
            }
        };

        $scope.$on('sfu:showallusers:confirm', function (s, e) {
            $scope.confirmShowAllUsers();
        });

        $scope.$on('sfu:showallusers:cancel', function (s, e) {
            $scope.cancelShowAllUsers();
        });

        // Confirm Show All Users
        $scope.confirmShowAllUsers = function () {

            $rootScope.isConfirmShowAllUsers = true;

            $scope.refreshStagingTable(true);           // Show All Records

            // Query other SFU users list
            $http({
                url: "SalesFileUpload/GetOtherUsers",
                method: "POST",
                headers: $scope.tokenHeader
            })
             .then(function (response) {
                 var data = response.data;
                 if (data.isOK) {
                     $scope.transfer.lst_sfu_users = data.lst;
                     $scope.transfer.user_id = null;
                     $scope.$emit("messageBox:show",
                       {
                           convert: true,
                           icon: 'warning',
                           title: 'msg_title_SalesUploadStagingTableReminder',
                           content: 'msg_msg_ShowRecordsForAllRec_Reminder',
                           button1: 'btn_OK',
                           style_btn1: ''
                       });
                 }
             })
             .finally(function (response) {
             });
        };

        // Cancel Show All Users
        $scope.cancelShowAllUsers = function () {
            $rootScope.showAllUsers = false;
            $rootScope.isConfirmShowAllUsers = false;

            $scope.refreshStagingTable(true);           // Show All Records
        };
        
        // ---------------------------------------------------------------------------------------------------------------------
        // Transfer Records

        $scope.onConfirmTransfer = function () {
            if ($scope.transfer.user_id && $scope.transfer.lst_sfu_users) {
                var lst = $filter('filter')($scope.transfer.lst_sfu_users, { user_id: parseInt($scope.transfer.user_id) }, true);
                if (lst.length > 0) {
                    var content = "msg_msg_Confirm_TransferSalesUploadRec" + "|" + lst[0].rec_size + "|" + lst[0].user_name;
                    $scope.$emit("messageBox:show",
                    {
                        clickAction1: $scope.eventTransfer,
                        clickOption1: $scope.transfer.user_id,
                        convert: true,
                        icon: 'warning',
                        title: 'msg_title_TransferSalesUploadRec',
                        content: content,
                        button1: 'btn_Yes',
                        button2: 'btn_No',
                        style_btn1: '',
                        style_btn2: ''
                    });
                }
            }
            
        }

        $scope.$on($scope.eventTransfer, function (s, e) {

            $http({
                url: "SalesFileUpload/Transfer",
                method: "POST",
                headers: $scope.tokenHeader,
                data: { transfer_user_id: e}
            })
            .then(function (response) {
                var data = response.data;
                if (data.isOK) {
                    $scope.$emit("messageBox:show",
                      {
                          convert: true,
                          icon: 'info',
                          title: 'msg_title_TransferSalesUploadRec',
                          content: 'msg_msg_SalesRecTransferSucced',
                          button1: 'btn_OK',
                          style_btn1: ''
                      });
                } else {

                }
                $scope.cancelShowAllUsers();        // Assuming only own data.
            })
            .finally(function (response) {
            });
        });

        // ---------------------------------------------------------------------------------------------------------------------
        // Delete Sales Records  (1.9.5.0)
        $scope.eventRequestDeleteSelected = "salesfileupload:request_delete_selected";
        $scope.dgcOrginal = null;

        $scope.onDeleteSelectedRecords = function () {
            $scope.$emit("messageBox:show",
           {
               clickAction1: $scope.eventRequestDeleteSelected,
               clickOption1: null,                          
               convert: true,
               icon: 'warning',
               title: 'msg_title_Delete_SalesFilesUpload',
               content: 'msg_msg_Request_DeleteRecord',
               button1: 'btn_Yes',
               button2: 'btn_No',
               style_btn1: '',
               style_btn2: ''
           });
        };

        $scope.$on($scope.eventRequestDeleteSelected, function (s, e) {
            if (!$scope.deleteMode) {
                $scope.dgcOrginal = $scope.dgColumns;
                $scope.dgColumns = $scope.dgcDelete;
                $scope.childItemsPath = null;
                $scope.dgSetup.autoHeight.offHeightAdj = 75;
                $scope.dgSetup.autoHeight.offHeightAdjSM = 75;
                $scope.setShowSearchBar(false);
                $scope.frozenColumns = 3;
                $scope.deleteMode = true;
                $scope.refreshStagingTable(true);                // Show All Records in Delete Mode
            }
        });

        $scope.onReturnDetailsScreen = function () {
            if ($scope.deleteMode) {
                $scope.dgColumns = $scope.dgcOrginal;
                $scope.childItemsPath = "_children";
                $scope.dgSetup.autoHeight.offHeightAdj = 125;
                $scope.dgSetup.autoHeight.offHeightAdjSM = 125;
                $scope.setShowSearchBar(true);
                $scope.frozenColumns = 0;
                $scope.deleteMode = false;
                $scope.refreshStagingTable(true);                // Show All Records in Normal Mode
            }
        };

        $scope.onSelectAll = function () {
            if ($scope.cvPaging) {
                if ($scope.cvPaging.items) {
                    $scope.cvPaging.items.forEach(function (x) {
                        x._isDelete = true;
                    });
                }
                if (typeof $scope.cvPaging.refresh !== "undefined")        // 1.9.3.0 (2018-5-30)
                    $scope.cvPaging.refresh();
            }
        };

        $scope.onUnselectAll = function () {
            if ($scope.cvPaging) {
                if ($scope.cvPaging.items) {
                    $scope.cvPaging.items.forEach(function (x) {
                        x._isDelete = false;
                    });
                }
                if (typeof $scope.cvPaging.refresh !== "undefined")        // 1.9.3.0 (2018-5-30)
                    $scope.cvPaging.refresh();
            }
        };

        // Get Count
        $scope.getCount = function () {
            var count = 0;
            if ($scope.cvPaging) {
                if ($scope.cvPaging.items) {
                    var selected = $scope.cvPaging.items.filter(function (x) {
                        return (x.RecordTypeId == 1);
                    });
                    count = selected.length;
                }
            }
            return count;
        };

        // Get Count Selected
        $scope.getCountSelected = function () {
            var count = 0;
            if ($scope.cvPaging) {
                if ($scope.cvPaging.items) {
                    var selected = $scope.cvPaging.items.filter(function (x) {
                        return (x.RecordTypeId == 1 && x._isDelete == true);
                    });
                    count = selected.length;
                }
            }
            return count;
        };

        // Delete Selected SFU Record in Delete Mode
        $scope.onDeleteSelected = function () {
            if ($scope.cvPaging) {
                if ($scope.cvPaging.items) {
                    var selected = $scope.cvPaging.items.filter(function (x) {
                        return (x.RecordTypeId == 1 && x._isDelete == true);
                    });
                    if (selected.length > 0) {
                        var sfu_id_arr = [];
                        selected.forEach(function (x) {
                            sfu_id_arr.push(x.SalesFileUploadId);
                            if (x._children) {
                                x._children.forEach(function (y) {
                                    sfu_id_arr.push(y.SalesFileUploadId);
                                });
                            }
                        });
                        $http({
                            method: 'POST',
                            url: "SalesFileUpload/DeleteBatch",
                            headers: $scope.tokenHeader,
                            data: { rec1: sfu_id_arr, rec2: null }
                        }).then(function (response) {
                            var data = response.data;
                            if (!data.isOK) {
                                _service.promptMessageBox(data);
                            }
                            $scope.refreshStagingTable(true);                // Show All Records in Delete Mode
                        }, function (response) {

                        });

                    }
                }
            }
        };

        // Delete All SFU Records in Delete Mode
        $scope.onDeleteAll = function () {
            $http({
                method: 'POST',
                url: "SalesFileUpload/DeleteAll",
                headers: $scope.tokenHeader
            }).then(function (response) {
                var data = response.data;
                if (!data.isOK) {
                    _service.promptMessageBox(data);
                }
                $scope.refreshStagingTable(true);                // Show All Records in Delete Mode
            }, function (response) {

            });
        };


        // ----------------------------------------------------------------------------------------------------------------------
        $scope.updateInfoBar = function () {
            var ret = _service.loadResourceString("lbl_SalesFileUpload");
            var len = 0;
            if ($scope.cvPaging) {
                if ($scope.cvPaging.items) {
                    len = $scope.cvPaging.items.length;
                }
            }
            if ($scope.Selected && len > 0) {
                ret = _service.loadResourceString("info_SequenceNumber") + 
                        " - " + $scope.Selected.SequenceNo + " (" + 
                        $scope.Selected.RecordType + ")";
            }
            return ret;
        };


        $scope.showErrorReason = function () {
            var ret = "";
            var total_count = 0;
            if ($scope.cvPaging) {
                if ($scope.cvPaging.items) {
                    total_count = $scope.cvPaging.items.length;
                }
            }
            if (total_count > 0) {
                ret = $scope.Selected.ErrorReason ? $scope.Selected.ErrorReason : _service.loadResourceString("msg_msg_SalesRecordNotVaidatedYet");
            }
            return ret;
        };

        // ---------------------------------------------------------------------------------------------------------------------
        // Refreshing Staging Table
        $scope.showAllRec = false;
        $scope.refreshStagingTable = function (showAllRec) {
            $scope.watchSelected = false;           //  Disable Watch before resuming original item
            var option = {
                formId: $scope.formId,
                load_spinner: false                 // No Need Spinner Screen
            };
  
            $scope.showAllRec = showAllRec;         // Save ShowAllRec current value;

            $scope.$emit('mainform:refreshdata', option);
        };

        // ---------------------------------------------------------------------------------------------------------------------
        // Product Code Change
        // If selected ProductCode not in lov_prodcode, request Product & Payment LOV for this Prod Code and append to lovs
        $scope.onProductCodeChange = function () {
            var prod_code = $scope.Selected.ProductCode;
            if ($scope.lov_prodcode && prod_code) {
                var lst = $filter('filter')($scope.lov_prodcode, { value: prod_code }, true);
                if (lst.length === 0) {      
                    var prod_codes = [prod_code];
                    $http({
                        method: 'POST',
                        url: 'SalesFileUpload/LOV_ProductPayment',
                        headers: $scope.tokenHeader,
                        data: {prod_codes: prod_codes}
                    }).then(function (response) {
                        if (response.data) {
                            var data = response.data;
                            var lst_lov = Object.keys(data).filter(function (x) {
                                return x.indexOf('lov_') > -1;
                            });
                            var length = lst_lov.length;
                            for (i = 0; i < length; ++i) {
                                var name = lst_lov[i];
                                if ($scope[name]) {
                                    $scope[name] =  $scope[name].concat(data[name]);
                                }
                            }
                        }
                    }, function (response) {

                    });
                }
            }
        };

        // ---------------------------------------------------------------------------------------------------------------------
        // Change Sub Form at Details Tab
        $scope.getDetailsSubForm = function () {
            var ret = null;
            if ($scope.Selected.RecordTypeId === 1) {                // Main Insured
                ret = "partial_subform_contact";
            } else if ($scope.Selected.RecordTypeId === 4) {        // Beneficiary 
                ret = "partial_subform_beneficiary";
            }
            return ret;
        };

        // ---------------------------------------------------------------------------------------------------------------------
        // Product & Payment Tab
        // Show the tab for Main-Insured only
        $scope.showTabProduct = function () {
            var ret = false;
            if ($scope.Selected.RecordTypeId === 1) {
                ret = true;
            } else {
                // As Product Tab will be hidden, turn to Details Tab if current active tab is "tab_products".
                ret = false;

                // 2.3.0 Bootstrap upgrade 5  (li.active => a.active)
                var anchor = $('#MainTab a.active');
                if (anchor) {
                    if (anchor[0].id === "a_tab_products") {     
                           $('#MainTab li:eq(0) a').tab('show');       
                    }
                }
            }
            return ret;
        };

        // ---------------------------------------------------------------------------------------------------------------------
        // Error Details Tab
        // Change Text Color if there is error message for selected sfu records
        $scope.getTabErrorClass = function () {
            var ret = "";
            if (!_service.isNullOrWhitespace($scope.Selected.ErrorReason)) {
                ret = "tab-error-with-span";
            }
            return ret;
        };
        
        // ----------------------------------------------------------------------------------------------------------------------
        // Set Show Search Bar
        $scope.setShowSearchBar = function (show) {
            if ($scope.$parent) {
                $scope.$parent.setShowSearchBar(show);
            }
        };

        // ----------------------------------------------------------------------------------------------------------------------
        // Main DataGrid Scroll Into View

        // 2.0.9.0 (2019-11-11)
        $scope.iOS = _service.detect_iOS();

        // 2.0.9.0 (2019-11-6)  Bug fix  scrollIntoView not move Column
        // 2.2.1.0 (2021-12-7)  Bug fix
        $scope.mainGridScrollIntoView = function (e) {
            if ($scope.isMainGridScrollIntoView) {
                if ($scope.mainGrid && $scope.Selected && $scope.cvPaging) {
                    if ($scope.cvPaging.items) {                                    
                        var index = $scope.cvPaging.items.indexOf($scope.Selected);
                        if (index > -1) {
                            if (!$scope.deleteMode) {
                                var pos = 0;
                                var i = 0;
                                $scope.cvPaging.items.forEach(function (x) {
                                    if (i < index) {
                                        pos++;  // Main Insured
                                        if (x._children) {
                                            x._children.forEach(function (y) {
                                                pos++;      // Other Type
                                            });
                                        }
                                    }
                                    i++;
                                });

                                if (!$scope.iOS) {
                                    setTimeout(function () {
                                       // $scope.mainGrid.focus();          // 2.2.1.0 (2021-12-7)
                                        $scope.mainGrid.scrollIntoView(pos, -1, true);  // "pos" value includes main insured and other types count
                                    }, 250);
                                } else {
                                   // $scope.mainGrid.focus();
                                }

                                //$scope.mainGrid.scrollIntoView(pos, 0);     // "pos" value includes main insured and other types count
                            } else {

                                if (!$scope.iOS) {
                                    setTimeout(function () {
                                      //  $scope.mainGrid.focus();
                                        $scope.mainGrid.scrollIntoView(index, -1, true);  // "index" value includes main insured only
                                    }, 250);
                                } else {
                                 //   $scope.mainGrid.focus();
                                }

                               // $scope.mainGrid.scrollIntoView(index, 0);   // "index" value includes main insured only
                            }
                            
                        }
                    }
                }
            }
            $scope.isMainGridScrollIntoView = false;
        };

        // ----------------------------------------------------------------------------------------------------------------------
        // Init Stage Additional Customize Action
        $scope.initStageCustomize = function () {
            $scope.$parent.$parent.$parent.$parent.lockScreen = false;                                   // Lock Screen
            $scope.$parent.lockScreen = false;
        };

        // ----------------------------------------------------------------------------------------------------------------------
        // Init Load  (Overload)
        $scope.initLoad = function () {

            var e_m = {
                scope: $scope,
                formId: $scope.formId,
                load_spinner: false                 // No Need Spinner Screen
            };
            if ($scope.cfgName) {
                e_m['cfgName'] = $scope.cfgName;
            }

            $scope.$emit('mainform:loaded', e_m);
        };


        // ----------------------------------------------------------------------------------------------------------------------
        // 2.0.2.0 (2018-10-11) 
        // In order to fix the issue that ng-option with filtering which lov data doesn't match with ng-model cause ng-model updated as null.
        // 1) ng-option is not used with filter
        // 2) lov data filter when dgSelectionChanged 
        $scope.getDetailsData = function (rec) {
            $scope.ddl_change(rec);
        };


        $scope.ddl_change = function (rec) {
            $scope.ddl_accounttype($scope.lov_accounttype, rec.AccountType, rec.ProductCode);
            $scope.ddl_benefitlevel($scope.lov_benefitLevel, rec.BenefitLevel, rec.ProductCode);
            $scope.ddl_campaigncode($scope.lov_campaigncode, rec.CampaignCode, rec.ProductCode);
            $scope.ddl_coverage($scope.lov_coverage, rec.CoverCode, rec.ProductCode, rec.BenefitLevel, rec.PaymentFrequency);
            $scope.ddl_paymentfreq($scope.lov_paymentfreq, rec.PaymentFrequency, rec.ProductCode, rec.BenefitLevel, rec.CoverCode);
        };


        // ------------------------------------------------------------------------------------------------------------------------------
        // Account Type
        // 2.1.0.0 (2020-8-23) Handle Null Value
        $scope.lov_accounttype_f = [];
        $scope.ddl_accounttype = function (lov, value, prod_code) {
            if (lov && prod_code) {
                $scope.lov_accounttype_f = [];
                lov.forEach(function (x) {
                    // 2.1.0.0 (2020-8-23) Handle Null Value
                    if (x.prod_code) {
                        if (x.prod_code.toLowerCase() == prod_code.toLowerCase()) {
                            $scope.lov_accounttype_f.push({
                                value: x.value,
                                nm: false
                            });
                        }
                    }
                });

                if ($scope.lov_accounttype_f.map(function (x) { return x.value }).indexOf(value) < 0) {
                    // 2.0.2.0 (2018-10-15) Bug Fix
                    var nm = false;
                    if (typeof value === 'string') {
                        nm = ($scope.lov_accounttype_f.map(function (x) { return x.value.toLowerCase() }).indexOf(value.toLowerCase()) < 0);
                    }
                    $scope.lov_accounttype_f.push({
                        value: value,
                        nm: nm
                    });
                }

            }
        };

        // ------------------------------------------------------------------------------------------------------------------------------
        // Benefit Level
        // 2.1.0.0 (2020-8-23) Handle Null Value
        $scope.lov_benefitlevel_f = [];
        $scope.ddl_benefitlevel = function (lov, value, prod_code) {
            if (lov && prod_code) {
                $scope.lov_benefitlevel_f = [];
                lov.forEach(function (x) {
                    // 2.1.0.0 (2020-8-23) Handle Null Value
                    if (x.prod_code) {
                        if (x.prod_code.toLowerCase() == prod_code.toLowerCase()) {
                            $scope.lov_benefitlevel_f.push({
                                value: x.value,
                                nm: false
                            });
                        }
                    }
                });

                if ($scope.lov_benefitlevel_f.map(function (x) { return x.value }).indexOf(value) < 0) {
                    // 2.0.2.0 (2018-10-15) Bug Fix
                    var nm = false;
                    if (typeof value === 'string') {
                        nm = ($scope.lov_benefitlevel_f.map(function (x) { return x.value.toLowerCase() }).indexOf(value.toLowerCase()) < 0);
                    }
                    $scope.lov_benefitlevel_f.push({
                        value: value,
                        nm: nm
                    });
                }
            }
        };

        // ------------------------------------------------------------------------------------------------------------------------------
        // Coverage
        // 2.1.0.0 (2020-8-23) Handle Null Value
        $scope.lov_coverage_f = [];
        $scope.ddl_coverage = function (lov, value, prod_code, benefit_level, payment_freq) {
            if (lov && prod_code && benefit_level && payment_freq) {
                $scope.lov_coverage_f = [];
                lov.forEach(function (x) {
                    // 2.1.0.0 (2020-8-23) Handle Null Value
                    if (x.prod_code && x.benefit_level && x.payment_freq) {
                        if ((x.prod_code.toLowerCase() == prod_code.toLowerCase()) &&
                            (x.benefit_level.toLowerCase() == benefit_level.toLowerCase()) &&
                            (x.payment_freq.toLowerCase() == payment_freq.toLowerCase())) {
                            $scope.lov_coverage_f.push({
                                value: x.value,
                                nm: false
                            });
                        }
                    }
                });

                if ($scope.lov_coverage_f.map(function (x) { return x.value }).indexOf(value) < 0) {
                    // 2.0.2.0 (2018-10-15) Bug Fix
                    var nm = false;
                    if (typeof value === 'string') {
                        nm = ($scope.lov_coverage_f.map(function (x) { return x.value.toLowerCase() }).indexOf(value.toLowerCase()) < 0);
                    }
                    $scope.lov_coverage_f.push({
                        value: value,
                        nm: nm
                    });
                }

            }
        };

        // ------------------------------------------------------------------------------------------------------------------------------
        // Payment Frequency
        // 2.1.0.0 (2020-8-23) Handle Null Value
        $scope.lov_paymentfreq_f = [];
        $scope.ddl_paymentfreq = function (lov, value, prod_code, benefit_level, coverage) {
            if (lov && prod_code && benefit_level && coverage) {
                $scope.lov_paymentfreq_f = [];

                lov.forEach(function (x) {
                    // 2.1.0.0 (2020-8-23) Handle Null Value
                    if (x.prod_code && x.benefit_level && x.coverage) {
                        if ((x.prod_code.toLowerCase() == prod_code.toLowerCase()) &&
                        (x.benefit_level.toLowerCase() == benefit_level.toLowerCase()) &&
                        (x.coverage.toLowerCase() == coverage.toLowerCase())) {
                            $scope.lov_paymentfreq_f.push({
                                value: x.value,
                                nm: false
                            });
                        }
                    }
                });

                if ($scope.lov_paymentfreq_f.map(function (x) { return x.value }).indexOf(value) < 0) {
                    // 2.0.2.0 (2018-10-15) Bug Fix
                    var nm = false;
                    if (typeof value === 'string') {
                        nm = ($scope.lov_paymentfreq_f.map(function (x) { return x.value.toLowerCase() }).indexOf(value.toLowerCase()) < 0);
                    }
                    $scope.lov_paymentfreq_f.push({
                        value: value,
                        nm: nm
                    });
                }
            }
        };

        // ------------------------------------------------------------------------------------------------------------------------------
        // Campaign
        // 2.1.0.0 (2020-8-23) Handle Null Value
        $scope.lov_campaigncode_f = [];
        $scope.ddl_campaigncode = function (lov, value, prod_code) {
            if (lov && prod_code) {
                $scope.lov_campaigncode_f = [];
                lov.forEach(function (x) {
                    // 2.1.0.0 (2020-8-23) Handle Null Value
                    if (x.prod_code) {
                        if (x.prod_code.toLowerCase() == prod_code.toLowerCase()) {
                            $scope.lov_campaigncode_f.push({
                                value: x.value,
                                nm: false
                            });
                        }
                    }
                });

                if ($scope.lov_campaigncode_f.map(function (x) { return x.value }).indexOf(value) < 0) {
                    // 2.0.2.0 (2018-10-15) Bug Fix
                    var nm = false;
                    if (typeof value === 'string') {
                        nm = ($scope.lov_campaigncode_f.map(function (x) { return x.value.toLowerCase() }).indexOf(value.toLowerCase()) < 0);
                    }
                    $scope.lov_campaigncode_f.push({
                        value: value,
                        nm: nm
                    });
                }

            }
        };


        // ----------------------------------------------------------------------------------------------------------------------
        // Run Init Event Listener
        $scope.initEvtListener();
    }]);
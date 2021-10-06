'use strict';

// add controller to app module
app.controller('baseCtrlSubDataGrid', ['$scope', '$rootScope', '$http', '$compile', '_service', '_enum',
    function ($scope, $rootScope, $http, $compile, _service, _enum) {

        // -------------------------------------------------------------------------------------------------------
        $scope.dgSetup = {
            height: "300px",
            autoHeight: {
                isEnabled: false,
                minHeight: 0,
                offsetElements: []
            },
            selMode: "Row"
        };

        // Edit Form Button. Always Enable.
        $scope.isEnabled = {
            confirm: true,
            cancel: true
        };

        $scope.editItem = {
            id: null,
            oldVal: null,                   // original unedited item
            options: []                     // special field changed that may need futher action  
        };

        $scope.operMode = _enum.CRUD.Read;

        $scope.parent = null;               //  navCtrl at most case.

        $scope.dgCtrlName = null;           //  Refer to ctrlName of gridWrapper 
        $scope.editFormName = null;         //  Refer to Edit Form Name
   
        $scope.mvcController = null;        // e.g. ContactAttachment
        $scope.master_index_key = null;     // e.g. ContactId
        $scope.index_key = null             // e.g. ContactAttachmentId;

        // -------------------------------------------------------------------------------------------------------
        $scope.SubSelected = {};            // Seleted Item from Sub datagrid

        // -------------------------------------------------------------------------------------------------------
        // Get Data 
        $scope.eventGetData = null;
        $scope.urlGetData = null;
        $scope.cvItemsName = null;          // Refer to CollectionView array key

        // Add New 
        $scope.eventRequestAddNew = null;   // e.g. contact_attachment:request_add_new
        $scope.titleAddNew = null;          // e.g. msg_title_Insert_ContactAttachment
        $scope.msgAddNew = null;            // e.g. msg_msg_Request_InsertRecord

        $scope.eventAddNew = null;          // e.g. contactaddress:saveaddnew
        $scope.eventAddNewSR = null;        // e.g. contactaddress:saveaddnew:servicerequest
        $scope.urlValidateAddNew = null;    // e.g. ContactAddress/ValidateAddNew
        $scope.urlAddNew = null;            // e.g. ContactAddress/AddNew

        // Update
        $scope.eventUpdate = null;          // e.g. contactaddress:saveupdate
        $scope.eventUpdateSR = null;        // e.g. contactaddress:saveupdate:servicerequest
        $scope.urlValidateUpdate = null;    // e.g. ContactAddress/ValidateUpdate
        $scope.urlUpdate = null;            // e.g. ContactAddress/Update

        // Delete
        $scope.eventRequestDelete = null;   // e.g. contact_attachment:request_delete
        $scope.titleDelete = null;          // e.g. msg_title_Delete_ContactAttachment
        $scope.msgDelete = null;            // e.g. msg_msg_Request_DeleteRecord

        $scope.eventDelete = null;          // e.g. contact_attachment:delete
        $scope.eventDeleteSR = null         // e.g. contactaddress:delete:servicerequest
        $scope.urlValidateDelete = null;    // e.g. ContactAddress/Delete
        $scope.urlDelete = null;            // e.g. ContactAddress/Delete

        // DetectChanged
        $scope.eventDetectChanged = null;   // e.g. contactaddress:detectchanged

        // Invalid
        $scope.titleInvalid = null;

        // Lock Button (or Control) if Update Data in Progress
        $scope.isRunning = false;


        // -------------------------------------------------------------------------------------------------------
        // Context Menu
        $scope.ctxMnu = null;
    
        // ------------------------------------------------------------------------------------------------------
        // Initialize Events Listener
        $scope.initEvtListener = function () {

            // --------------------------------------------------------------------------------------------------
            // Get Data Event
            if ($scope.eventGetData !== null) {
                $scope.$on($scope.eventGetData, function (s, e) {
                    $scope.getData(e);
                });
            }

            // -------------------------------------------------------------------------------------------------------
            // Add New Request Event 
            if ($scope.eventRequestAddNew !== null) {
                $scope.$on($scope.eventRequestAddNew, function (s, e) {
                    $scope.requestAddNew(e);
                });
            }

            // Add New Event
            if ($scope.eventAddNew !== null) {
                $scope.$on($scope.eventAddNew, function (s, e) {
                    $scope.addNew();
                });
            }

            // AddNew (Service Request) Event
            if ($scope.eventAddNewSR !== null) {
                $rootScope.$on($scope.eventAddNewSR, function (s, e) {
                    $scope.addNewSR(e);
                });
            }


            // ---------------------------------------------------------------------------------------------------
            // Update Event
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
            // Delete Request Event
            if ($scope.eventRequestDelete !== null) {
                $scope.$on($scope.eventRequestDelete, function (s, e) {
                    $scope.requestDelete(e);
                });
            }

            // Delete
            if ($scope.eventDelete !== null) {
                $scope.$on($scope.eventDelete, function (s, e) {
                    $scope.delete(e);
                });
            }

            // Delete (Service Request) Event
            if ($scope.eventDeleteSR !== null) {
                $rootScope.$on($scope.eventDeleteSR, function (s, e) {
                    $scope.deleteSR(e);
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
        // ItemFormatter
        // Use "ItemFormatter"  better than by CellTemplate
        $scope.dgItemFormatter = function (panel, r, c, cell) {
            // This is overriden by devired controller.
        };


        // ------------------------------------------------------------------------------------------------------
        // Context Menu
        $scope.menuItemFormatter = function (row) {
            return _service.cxtMenuItemFormatter($scope.cxtMnu, row);
        };

        $scope.onClickContextMenu = function (s, e) {
            var action = s.selectedItem.action;
            var row = s.selectedItem.row;
            switch (action) {
                case "addnew":
                    $scope.onClickAddNew();
                    break;
                case "edit":
                    $scope.onClickUpdate(row);
                    break;
                case "delete":
                    $scope.onClickDelete(row);
                    break;
            }
        };

        // ------------------------------------------------------------------------------------------------------
        // Double Click
        $scope.dgDblClick = function (s, e) {
            if (s._selHdl._sel._row !== 'undefined' && $scope[$scope.cvItemsName]) {
                $scope.onClickUpdate(s._selHdl._sel.row);
            }
        };

        // ------------------------------------------------------------------------------------------------------
        // Click Add New
        $scope.onClickAddNew = function () {
            $scope.$emit("messageBox:show",
           {
               clickAction1: $scope.eventRequestAddNew,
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

        $scope.requestAddNew = function(e) {
            $scope.doRequestAddNew(e);
        };

        // 2.1.5.0 (2021-8-16)
        $scope.doRequestAddNew = function (e) {
            // Load New Record with default value
            var params = {};
            params[$scope.master_index_key] = $scope.Selected[$scope.master_index_key];

            _service.ajax('GET', $scope.url.appPath, $scope.mvcController, "NewRecord", $scope.tokenHeader, params).then(function (data) {
                if (data) {
                    $scope.isEnabled.confirm = true;            // 1.9.2.0 (2018-4-19)   Bug Fix
                    $scope.operMode = _enum.CRUD.Create;
                    var rec = _service.parseDateFormat(_service.decryptRecordFields(data));    // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    $scope.SubSelected = rec;
                    _service.showPopup($scope[$scope.editFormName]);
                }
            });
        };

        $scope.confirmAddNew = function () {
            // This part should be overriden from devired controller.
        };

        $scope.addNew = function (e) {
            // This should be overriden by devired controller.
        };

        $scope.addNewSR = function (e) {
            // This should be overriden by devired controller.
        };

        // -----------------------------------------------------------------------------------------------------
        // Click Update
        $scope.onClickUpdate = function (row) {
            if (row > -1) {
                $scope.isEnabled.confirm = true;            // 1.9.2.0 (2018-4-19)   Bug Fix
                $scope.SubSelected = null;
                $scope.operMode = _enum.CRUD.Update;
                var cv = $scope[$scope.cvItemsName];
                $scope.SubSelected = cv.items[row];                 // Push Selected Item onto EditForm
                _service.showPopup($scope[$scope.editFormName]);

                //// Refresh Edit form position at center.
                //if ($scope.editFormName)
                //    $scope[$scope.editFormName].invalidate(false);
            }
        };

        $scope.confirmUpdate = function () {
            // This part should be overriden from devired controller.
        };

        $scope.update = function (e) {
            // This should be overriden by devired controller.
        };

        $scope.updateSR = function (e) {
            // This should be overriden by devired controller.
        };

        // ------------------------------------------------------------------------------------------------------
        // Click Delete
        $scope.onClickDelete = function (row) {
            $scope.$emit("messageBox:show",
            {
                clickAction1: $scope.eventRequestDelete,
                clickOption1: row,                          // row id 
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

        };

        $scope.delete = function (e) {
            // This should be overriden by derived controller but only a few controller require this event.
        };
    
        $scope.deleteSR = function (e) {
            // This should be overriden by derived controller but only a few controller require this event.
        };

        // ------------------------------------------------------------------------------------------------------
        // Common (Add New, Delete, Update)
        // Handle after request AddNew, Update/ Delete Action
        $scope.callback_Action = function (data) {

            if (!data.isOK) {
                _service.promptMessageBox(data);
            }

            // 2.1.3.0 (2021-4-28)  Bug fix
            if (typeof $scope.SubSelected !== 'undefined') {
                var params = {};
                params[$scope.master_index_key] = $scope.SubSelected[$scope.master_index_key];

                var option = null;
                if (angular.equals($scope.operMode, _enum.CRUD.Update)) {
                    option = { id: $scope.SubSelected[$scope.index_key], field: $scope.index_key };
                }
            }

            $scope.getData(params, option);

            if (!angular.equals($scope.operMode, _enum.CRUD.Delete)) {
                _service.hidePopup($scope[$scope.editFormName]);
            }

            // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            if (data.selected) {
                _service.updateMasterSelected($scope, $scope.parent, _service.decryptRecordFields(data.selected));    
            }
               
            _service.initStage($scope, $scope.parent);

            $scope.operMode = _enum.CRUD.Read;

            // End of Process
            $scope.isRunning = false;
        };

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
        // Cancel Button
        $scope.onClickCancel = function (s, e) {

            // Hide Contact Search Box
            $scope.hidePopupControls();

            // 1.9.2.0 (2018-5-2)   Refresh Data for All Cases
            // Refresh Data
            var params = {};
            params[$scope.master_index_key] = $scope.SubSelected[$scope.master_index_key];
            $scope.getData(params);

            //if (angular.equals($scope.operMode, _enum.CRUD.Create)) {
            //    var params = {};
            //    params[$scope.master_index_key] = $scope.SubSelected[$scope.master_index_key];
            //    $scope.getData(params);
            //}
        
            _service.hidePopup($scope[$scope.editFormName]);
            $scope.operMode = _enum.CRUD.Read;
        };

        // -------------------------------------------------------------------------------------------------------
        // Confirm Button
        $scope.onClickConfirm = function (s, e) {

            // Hide Contact Search Box
            $scope.hidePopupControls();

            if (angular.equals($scope.operMode, _enum.CRUD.Create)) {
                $scope.confirmAddNew();     // Please override this function by devired controller.
            } else if (angular.equals($scope.operMode, _enum.CRUD.Update)) {
                $scope.confirmUpdate();     // Please override this function by devired controller.
            } 
        }

        // -------------------------------------------------------------------------------------------------------
        // isCreateMode
        $scope.isCreateMode = function () {
            return angular.equals($scope.operMode, _enum.CRUD.Create);
        };

        // -------------------------------------------------------------------------------------------------------
        // Get Data 
        $scope.loadingStatus = "";          // Loading Status
        $scope.getData = function (params, option, option2) {

            // Loading Data.....
            $scope.loadingStatus = _service.loadResourceString("status_LoadingData");

            // Clear existing data firstly
            $scope.getData_Clean();

            // Do Get Data
            $http({
                url: $scope.urlGetData,
                method: "POST",
                data: params,
                headers: $scope.tokenHeader
            })
           .then(function (response) {
               $scope.callback_GetData(response, option, option2);       
           })
            .finally(function () {
                $scope.loadingStatus = "";
            });

        };

        // --------------------------------------------------------------------------------------------------------
        // Clear Data before getData
        $scope.getData_Clean = function () {
            $scope[$scope.cvItemsName] = [];
        };

        // --------------------------------------------------------------------------------------------------------
        // CallBack GetData  (easy for customize)
        $scope.callback_GetData = function (response, option, option2) {
            // Fetch Data to related CollectionView
            if ($scope.cvItemsName != null) {
                _service.decryptFields(response.data);             // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                var data = _service.parseDateFormat(response.data);
                $scope[$scope.cvItemsName] = new wijmo.collections.CollectionView(data);
            }

            // Highlight back to previous item in the datagrid.
            if (option != undefined) {
                if (option !== null && $scope.dgCtrlName !== null && $scope.cvItemsName !== null) {
                    _service.selectGridRecordByIdx($scope[$scope.dgCtrlName], $scope[$scope.cvItemsName], option);
                }
            }
        };

        // -------------------------------------------------------------------------------------------------------
        // Accordion Collapse Shown (get Data)
        $scope.onShownCollapse = function () {
            var params = {};
            params[$scope.master_index_key] = $scope.Selected[$scope.master_index_key];
            $scope.getData(params);
        };


        // --------------------------------------------------------------------------------------------------------
        // 2.0.8.0 (2019-7-4)
        $scope.toLower = function (value) {
            var ret = null;
            if (typeof value == 'string') {
                ret = value.toLowerCase();
            }
            return ret;
        };

        // ----------------------------------------------------------------------------------------------------------
        // Search Contact
        // 1.9.2.0  (2018-5-11)     Group all contact fields into data 
        // 2.0.11.0 (2019-12-9)     Insert Mode support entering all information.
        $scope.SearchContact = {
            option: null,                   // 
            isEnabledAddMode: false,
            aDisabled: true,                // 1.9.2.0
            addContactMode: false,
            control_name: null,             // Control Name as Text
            data: {
                Name: null,
                ID: null
            },                              // 2.0.11.0 (2019-12-17)
            Selected: null,
            cvContactlist: [],
            footerMsg: null,
            isLoading: false                // 2.0.8.0 (2019-7-10)
        };

        $scope.initContactSearch = function (id, option) {

            if (option) {
                $scope.SearchContact.option = option;
            }

            // Append IntegrationID in datalist dynamically
            if (id) {
                var datalist = $('#list_ID');       // DataList name is "list_ID".
                if (datalist) {
                    datalist.empty();
                    var opt = document.createElement("OPTION");
                    opt.value = id;
                    opt.text = id;
                    datalist.append(opt);
                }
            }

            $scope.SearchContact.addContactMode = false;
            $scope.SearchContact.Selected = null;
            $scope.SearchContact.cvContactlist = [];
            $scope.SearchContact.footerMsg = null;

            // 2.0.11.0 (2019-12-13)
            $scope.SearchContact.data.Name = null;
            $scope.SearchContact.data.ID = null;


            // 2.0.11.0 (2019-12-9)
            // Refresh position of search control dialog after resize
            $scope.invalidatePopupControls();

        };
     
        // Press ENTER for doing Contact Search
        $scope.onPressKeySearchContact = function (event) {
            var code = event.keyCode;
            if (code == 13 && !$scope.SearchContact.addContactMode) {           // Only Capture ENTER
                $scope.onContactSearching();
            }
        };

        // Double Click to select contact record
        $scope.onDblClickContactList = function (event) {

            // pass selected record 
            $scope.onContactSelected($scope.SearchContact.Selected);     // Overriden by devired controller

            // Hide Contact Search Box
            $scope.hidePopupControls();
        }

        // Searching Contact
        $scope.onContactSearching = function () {

            // 2.1.4.0 (2021-7-25)
            if (($scope.SearchContact.addContactMode == false) &&
                (!_service.isNullOrWhitespace($scope.SearchContact.data.Name) ||
                 !_service.isNullOrWhitespace($scope.SearchContact.data.ID))) {
                $scope.SearchContact.isLoading = true;                  // 2.0.8.0
                $scope.SearchContact.footerMsg = _service.loadResourceString("status_LoadingData");
                var url = $scope.mvcController + '/SearchContact';      // 2.1.4.0
                $http({
                    url: url,
                    method: "POST",
                    data: $scope.SearchContact.data,                    // 2.1.4.0
                    headers: $scope.tokenHeader
                })
                    .then(function (response) {
                        $scope.SearchContact.isLoading = false;        // 2.0.8.0
                        _service.decryptFields(response.data);         // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                        $scope.SearchContact.cvContactlist = _service.parseDateFormat(response.data);
                        $scope.SearchContact.footerMsg = _service.loadResourceString("lbl_infobar_count") + "  " +
                            response.data.length.toLocaleString().replace(/\D\d\d$/, '');
                    })
                    .catch(function (error) {
                        $scope.SearchContact.isLoading = false;        // 2.0.8.0
                        $scope.SearchContact.footerMsg = _service.loadResourceString("lbl_infobar_count") + "  "
                            + _service.loadResourceString("lbl_ErrorSearch");
                    })
                    .finally(function () {

                    });
            }
      
        };

        $scope.onAddContactMode = function () {
            $scope.SearchContact.addContactMode = true;
            $scope.SearchContact.Selected = null;
            $scope.SearchContact.cvContactlist = [];
            $scope.SearchContact.footerMsg = null;
          
            // 2.0.11.0 (2019-12-9)
            // Refresh position of search control dialog after resize
            $scope.invalidatePopupControls();
        };
    
        // 2.0.11.0 (2019-12-9)
        // Refresh position of search control dialog
        $scope.invalidatePopupControls = function () {
            if ($scope.SearchContact.control_name) {
                var ctrl = $scope.SearchContact[$scope.SearchContact.control_name];
                if (ctrl) {
                    ctrl.invalidate(false);
                }
            }
        };

        // Hide all popup boxes
        $scope.hidePopupControls = function () {

            // 2.0.11.0 (2019-12-13)
            // Hide any popup from expanders
            _service.closeExpanders();                              // close expanders

            $scope.$broadcast('bplac-edit-contact-name:hide');      // For BPLAC

            // Hide Contact Search Box
            if ($scope.SearchContact.control_name) {
                var ctrl = $scope.SearchContact[$scope.SearchContact.control_name];
                if (ctrl) {
                    ctrl.hide();
                }
            }

            // Hide Timepicker popup if exists
            if ($scope.dialogs.timepicker)
                $scope.dialogs.timepicker.hide();


        };
        
        $scope.onContactSelected = function (selected) {
            // MUST Overriden by devired controller
        };

        $scope.onContactAdded = function (added) {
            // MUST Overriden by devired controller
        };

        // 2.0.11.0 (2019-12-10)   
        $scope.$on('search_contact:on_contact_added', function (s, e) {
            $scope.onContactAdded(e);
            $scope.hidePopupControls();
        });

        // 2.0.11.0 (2019-12-9) 
        // Search Contact Dialog Width
        $scope.getWidthSCDlg = function () {
            var width = "500px";
            if ($scope.SearchContact) {
                if ($scope.SearchContact.addContactMode) {
                    width = "1000px";
                }
            }
            return width;
        };

        // 2.0.11.0 (2019-12-13)
        // For Search Contact Dialog
        $scope.onCloseSearchContactDialog = function () {
            _service.closeExpanders();                              // close expanders
            $scope.$broadcast('bplac-edit-contact-name:hide');      // For BPLAC
        };


    }]);



// 2.0.11.0 (2019-12-9)
app.controller('searchContactInsertMode', ['$scope', '$rootScope', '$http', '$compile', '_service', '_enum',
    function ($scope, $rootScope, $http, $compile, _service, _enum) {

        // ---------------------------------------------------------------------------------------------------------
        // 2.0.11.0 (2019-12-13)
        $scope.id_suffix = "_" + Math.random().toString(36).slice(-5);

        $scope.onClickToggleBtn = function (event) {
            var id = "#" + event.target.id;
            if (id) {
                    if ($(id).hasClass("glyphicon-chevron-down")) {
                        $(id).removeClass("glyphicon-chevron-down");
                        $(id).addClass("glyphicon-chevron-up");
                    }
                    else {
                        $(id).removeClass("glyphicon-chevron-up");
                        $(id).addClass("glyphicon-chevron-down");
                    }
            }
        };

        $scope.perm = {
            u: true
        };

        $scope.Selected = {};
       
        $scope.isCreateMode = function () {
            return true;
        };

       

        $scope.onContactAdding = function () {

            if ($scope.Selected) {
                $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)
                $scope.SearchContact.isLoading = true;
                $scope.SearchContact.footerMsg = _service.loadResourceString("str_VerifyingData");  // 2.0.11.0 (2019-12-13)
                $scope.perm.u = false;
                var rec1 = $scope.Selected;
                var data = {
                    rec1: _service.encryptRecordFields(rec1),                         // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    rec2: null
                }
                $http({
                    method: 'POST',
                    url: "Contact/ValidateAddNew",
                    headers: $scope.tokenHeader,
                    data: data
                }).then(function (response) {
                    $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                    $scope.SearchContact.isLoading = false;
                    $scope.SearchContact.footerMsg = null;
                    $scope.perm.u = true;
                    var data = response.data;
                    if (!data.isOK) {
                        _service.promptMessageBox(data);
                    } else {
                        if (!$scope.Selected.BirthDate)
                            $scope.$emit("search_contact:on_contact_added", $scope.Selected);
                        else
                            $scope.calcAge();
                        _service.closeExpanders();                              // close expanders
                        $scope.$broadcast('bplac-edit-contact-name:hide');      // For BPLAC
                    }
                }, function (response) {
                    $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                    $scope.SearchContact.isLoading = false;
                    $scope.SearchContact.footerMsg = null;
                    $scope.perm.u = true;
                    
                });
            }
        };

        $scope.calcAge = function () {
            if ($scope.Selected) {
                $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)
                $http({
                    method: 'POST',
                    url: "Contact/CalculateAge",
                    headers: $scope.tokenHeader,
                    data: { birth_date: $scope.Selected.BirthDate}
                }).then(function (response) {
                    $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                    var data = response.data;
                    if (data.age) {
                        $scope.Selected.Age = data.age;
                    }
                    $scope.$emit("search_contact:on_contact_added", $scope.Selected);
                }, function (response) {
                    $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                    $scope.$emit("search_contact:on_contact_added", $scope.Selected);
                });
            }
        };

        $scope.init = function () {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)
            $scope.SearchContact.isLoading = true;
            $scope.SearchContact.footerMsg = _service.loadResourceString("str_InitializingData");
            $scope.perm.u = false;
            $http({
                url: "Contact/NewRecordSearch",
                method: "POST",
                headers: $scope.tokenHeader
            })
            .then(function (response) {
                if (response.data) {
                    // new contact
                    var data = _service.parseDateFormat(response.data);
                    if (data.data) {
                        $scope.Selected = _service.decryptRecordFields(data.data);      // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    }
                    // LOV lists if exists
                    var lst_lov = Object.keys(data).filter(function (x) {
                        return x.indexOf('lov_') > -1;
                    });
                    var len_l = lst_lov.length;
                    for (var j = 0; j < len_l; ++j) {
                        name = lst_lov[j];
                        $scope[name] = data[name];
                    }
                }
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                $scope.SearchContact.isLoading = false;
                $scope.SearchContact.footerMsg = null;
                $scope.perm.u = true;
            })
            .finally(function () {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                $scope.SearchContact.isLoading = false;
                $scope.SearchContact.footerMsg = null;
                $scope.perm.u = true;
            });
        };

       

        // --------------------------------------------------------------------------------------------------------
        // Initialization
        $scope.init();



    }]);

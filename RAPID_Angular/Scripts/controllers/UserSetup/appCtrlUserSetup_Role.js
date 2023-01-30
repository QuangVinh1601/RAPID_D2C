// add controller to app module
app.controller('appCtrlUserSetup_Role', ['$interval','$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function ($interval, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('baseCtrlMainDataGrid', { $scope: $scope });

        // 1.9.4.0 (2018-5-31)  Bug fix : collectionView use "items" instead of "sourceCollection"

        $scope.navTabId = 'MainTab_Role';   // 2.1.4.0 (2021-7-26)
        $scope.formId = 'role';
        $scope.cfgName = 'role';            // Set this field ; this is non-primary main form

        $scope.mvcController = "Role"
        $scope.master_index_key = "RoleId";

        $scope.role = {
            new_member: null,
            edit_role_member: null,
            permissionTemplate: null,
            copy_role_id: null
        };


        $scope.eventMainGridScrollIntoView = "role:scrollintoview";         // 1.9.3.0 (2018-5-16)

        // ------------------------------------------------------------------------------------------------------
        // Grid Config
        $scope.dgSetup = {
            autoHeight: {
                isEnabled: true,
                minHeight: 225,
                offHeightAdj: 75,
                offHeightAdjSM: 75,
                offsetElements: ['#navContainer', '#tabcontent_role']
            },
            selMode: "Row"
        };


        $scope.dgSetupPermission = {
            height: "200px",
            selMode: "Row"
        };

        $scope.dgSetupCorrespondence = {
            height: "300px",
            selMode: "Row"
        };


        $scope.dgSetupReport = {
            height: "300px",
            selMode: "Row"
        };

        $scope.dgSetupMember = {
            height: "275px",
            selMode: "Row"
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

                                if (!$scope.isCreateMode())
                                    $scope.enterEditMode();
                            }
                        }
                    }
                }
            }
        };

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



        // -------------------------------------------------------------------------------------------------------------------
        // Change Permission Template
        $scope.onPermissionTemplateChange = function () {
            if ($scope.role.permissionTemplate && $scope.Selected) {

                var x = $filter('filter')($scope.lov_permissiontemplate, { value: $scope.role.permissionTemplate }, true);
                if (x.length > 0) {

                    // Loading Data.....
                    $scope.loadingStatus = _service.loadResourceString("status_LoadingData");

                    // Clean previous data
                    $scope.cvPermission = [];


                    $scope.role.copy_role_id = x[0].id;


                    $http({
                        url: "Role/GetPermissionsFromRole",
                        method: "POST",
                        headers: $scope.tokenHeader,
                        data: { dsc_role_id: $scope.Selected.RoleId, src_role_id: $scope.role.copy_role_id }
                    })
                     .then(function (response) {
                         var data = response.data;
                         if (data.permissions) {
                             $scope.cvPermission = new wijmo.collections.CollectionView(data.permissions); // data.permissions;
                             //if (!$scope.isCreateMode())
                             //    $scope.enterEditMode();
                         }
                     })
                     .finally(function (response) {
                         $scope.loadingStatus = "";          // Loading Status
                     });

                }



            }
        };

        


        // ------------------------------------------------------------------------------------------------------
        // Add New 
        $scope.eventRequestAddNew = "role:request_add_new";
        $scope.titleAddNew = "msg_title_Insert_Role";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";

        $scope.eventAddNewDone = "role:add_new:done";
        $scope.urlValidateAddNew = "Role/ValidateAddNew";
        $scope.urlAddNew = "Role/AddNew";

        $scope.doRequestAddNew = function (e) {
            _service.ajax('GET', $scope.url.appPath, $scope.mvcController, "NewRecord", $scope.tokenHeader, null).then(function (data) {
                if (data) {
                    $scope.operMode = _enum.CRUD.Create;
                    data = _service.parseDateFormat(data);
                    var rec = _service.decryptRecordFields(data.rec);    // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    $scope.Selected = rec;
                    $scope.cvPaging.items.unshift(rec);
                    if (typeof $scope.cvPaging.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                        $scope.cvPaging.refresh();
                    if (typeof $scope.cvPaging.moveCurrentToFirst !== "undefined")            // 1.9.3.0 (2018-5-30)
                        $scope.cvPaging.moveCurrentToFirst();

                    // Permissions
                    $scope.cvPermission = [];
                    if (data.permissions) {
                        $scope.cvPermission = new wijmo.collections.CollectionView(data.permissions); // data.permissions;
                    }

                    // Copy Template from
                    if (data.lov_permissiontemplate) {
                        $scope.lov_permissiontemplate = data.lov_permissiontemplate;
                    }


                    // Go to Details Tab
                    $scope.gotoDetailsTab($scope);      // From navCtrl

                    $scope.isEnabled = {
                        confirm: true,
                        cancel: true
                    };
                    $scope.$parent.lockScreen = true;                                   // Lock Screen

                    $scope.role.copy_role_id = null;
                    $scope.role.permissionTemplate = null;

                }
            });
        };


        $scope.confirmAddNew = function () {
            Validate($scope.urlValidateAddNew, $scope.urlAddNew, $scope.Selected);
        }

        $scope.callback_AddNew = function (data) {
            if (data.isOK) {

                $scope.role.copy_role_id = null;
                $scope.role.permissionTemplate = null;

                data.clickAction1 = $scope.eventAddNewDone;
                data.clickOption1 = data.search;
            }
            _service.promptMessageBox(data);
        };

        $scope.addNewDone = function (e) {
            $scope.doSimpleSearch(e);       // Function from Parent Controller (navCtrl)
        };


        // -----------------------------------------------------------------------------------------------------
        // Update
        $scope.eventUpdate = "role:update";
        $scope.urlValidateUpdate = "Role/ValidateUpdate";
        $scope.urlUpdate = "Role/Update";


        $scope.confirmUpdate = function () {
            Validate($scope.urlValidateUpdate, $scope.urlUpdate, $scope.Selected);
        }

        // -------------------------------------------------------------------------------------------------------
        // Common Private Function

        function Validate(urlValidate, urlSave, rec) {

            $('html, body').css("cursor", "wait");  // 1.9.7.0 (2018-7-27)

            // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            var data = {
                rec1: _service.encryptRecordFields(rec),
                rec2: _service.encryptRecordFieldsList($scope.cvPermission.items)
            };
            $http({
                method: 'POST',
                url: urlValidate,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                Callback_Validate(response.data, urlSave, rec);
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });

        };

        function Callback_Validate(data, urlSave, rec) {
            if (!data.isOK) {
                _service.promptMessageBox(data);
            } else {
                Save(urlSave, rec);
            }
        };

        function Save(urlSave, rec) {

            $('html, body').css("cursor", "wait");  // 1.9.7.0 (2018-7-27)

            // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            var data = {
                rec1: _service.encryptRecordFields(rec),
                rec2: _service.encryptRecordFieldsList($scope.cvPermission.items),
                rec3: $scope.role.copy_role_id
            };

            $http({
                method: 'POST',
                url: urlSave,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {

                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)

                if (angular.equals($scope.operMode, _enum.CRUD.Create)) {
                    $scope.callback_AddNew(response.data);
                } else {
                    $scope.callback_Action(response.data);
                }

            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });

        };

        // --------------------------------------------------------------------------------------------------------------------
        // Delete Role
        $scope.eventRequestDelete = "role:delete";
        $scope.titleDelete = "msg_title_Delete_Role";
        $scope.msgDelete = "msg_msg_Request_DeleteRecord";
        $scope.urlDelete = "Role/Delete";
        $scope.urlValidateDelete = "Role/ValidateDelete";

        $scope.requestDelete = function (e) {
            if (e > -1) {
                $('html, body').css("cursor", "wait");  // 1.9.7.0 (2018-7-27)
                var rec = $scope.cvPaging.items[e];
                var data = {
                    rec: _service.encryptRecordFields(rec)      // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                };
                $http({
                    method: 'POST',
                    url: $scope.urlValidateDelete,
                    headers: $scope.tokenHeader,
                    data: data
                }).then(function (response) {
                    $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                    var data = response.data;
                    if (!data.isOK) {
                        _service.promptMessageBox(data);
                    } else {
                        $scope.doDelete(rec);
                    }
                }, function (response) {
                    $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                });
            }
        };

        $scope.doDelete = function (rec) {
            $('html, body').css("cursor", "wait");          // 1.9.7.0 (2018-7-27)
            $scope.operMode = _enum.CRUD.Delete;
            var data = {
                rec: _service.encryptRecordFields(rec)      // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            };
            $http({
                method: 'POST',
                url: $scope.urlDelete,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                $('html, body').css("cursor", "auto");      // 1.9.7.0 (2018-7-27)
                $scope.callback_Action(response.data);      // Generic CallBack Handle
            }, function (response) {
                $('html, body').css("cursor", "auto");      // 1.9.7.0 (2018-7-27)
            });
        };



        // -----------------------------------------------------------------------------------------------------
        // Cancel
        $scope.eventCancel = "role:cancel";      // e.g. contact:cancel

        $scope.cancel = function (e) {
            if (angular.equals($scope.operMode, _enum.CRUD.Create)) {

                $scope.watchSelected = false;    //  Disable Watch before resuming original item
                $scope.cvPaging.items.shift();
                if (typeof $scope.cvPaging.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                    $scope.cvPaging.refresh();

                if ($scope.cvPaging.items.length > 0) {
                    $scope.Selected = $scope.cvPaging.items[0];
                    if (typeof $scope.cvPaging.moveCurrentToFirst !== "undefined")        // 1.9.3.0 (2018-5-30)
                        $scope.cvPaging.moveCurrentToFirst();

                } else {
                    $scope.Selected = {};

                }

                $scope.initStage();
                $scope.getDetailsData($scope.Selected);

            } else if (angular.equals($scope.operMode, _enum.CRUD.Update)) {
                // resume original value and initial stage
                if ($scope.editItem.id > -1 && $scope.editItem.oldVal) {
                    $scope.watchSelected = false;    //  Disable Watch before resuming original item
                    $scope.Selected = $scope.editItem.oldVal;
                    $scope.cvPaging.items[$scope.editItem.id] = $scope.editItem.oldVal;
                    if (typeof $scope.cvPaging.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                        $scope.cvPaging.refresh();
                    $scope.initStage();
                    $scope.getDetailsData($scope.Selected);
                }
            }
        };


        // ---------------------------------------------------------------------------------------------------------------------
        // Tab Click
        $scope.$on("usersetup:tab_role", function (s, e) {

            $scope.setShowSearchBar(true);      // 1.9.6.0 (2018-7-10) 
            $scope.setShowFooterBar(true);      // 1.9.6.0 (2018-7-10) 

            // Change to Current Form
            $scope.$emit("mainform:currentform", $scope.formId);

            // Refresh Data
            var e = { formId: $scope.formId };
            $scope.$emit('mainform:refreshdata', e);

        });


        // -------------------------------------------------------------------------------------------------------------------
        // Select TabGetData
        $scope.selTabGetData = function (tabId, rec) {
            switch (tabId) {
                case 'tab_role_details':
                    if ($scope.cvPermission) {
                        if (typeof $scope.cvPermission.refresh !== "undefined")
                            $scope.cvPermission.refresh();
                    }
                    break;
                case 'tab_role_corr_rpt':
                    if ($scope.cvCorrespondence) {
                        if (typeof $scope.cvCorrespondence.refresh !== "undefined")
                            $scope.cvCorrespondence.refresh();
                    }
                    if ($scope.cvReport) {
                        if (typeof $scope.cvReport.refresh !== "undefined")
                            $scope.cvReport.refresh();
                    }
                    break;
                case 'tab_role_member':
                    if ($scope.cvMember) {
                        if (typeof $scope.cvMember.refresh !== "undefined")
                            $scope.cvMember.refresh();
                    }
                    break;
            }
           
        };

        // -------------------------------------------------------------------------------------------------------------------
        // Get Details Data
        $scope.getDetailsData = function (rec) {
            if (rec) {

                $scope.getDefaultForms(rec.RoleId);

                $scope.getPermissions(rec.RoleId);     

                $scope.getCorrespondencesReports(rec.RoleId);

                $scope.getMembers(rec.RoleId);
            }
        };


        // --------------------------------------------------------------------------------------------------------------------
        // 2.0.1.0 (2018-9-5)
        // Clear Data before getData
        $scope.getData_Clean = function () {
            $scope.lov_defaultforms = null;
            $scope.cvPermission = [];
            $scope.cvCorrespondence = [];
            $scope.cvReport = [];
            $scope.cvMember = [];
        };

        // -------------------------------------------------------------------------------------------------------------------
        // Get DefaultForms
        $scope.getDefaultForms = function (role_id) {
            $('html, body').css("cursor", "wait");  // 1.9.7.0 (2018-7-27)
            $http({
                url: "Role/GetDefaultForms",
                method: "POST",
                headers: $scope.tokenHeader,
                data: { role_id: role_id }
            })
             .then(function (response) {
                 var data = response.data;
                 if (data.default_forms && data.role_id && $scope.Selected) {
                     if(data.role_id == $scope.Selected.RoleId)
                        $scope.lov_defaultforms = data.default_forms;       // 2.2.4.0 (2023-1-18)
                 }
             })
                .finally(function (response) {
                    $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
             });
        };

        // -------------------------------------------------------------------------------------------------------------------
        // Get Permissions
        $scope.loadingStatus = "";          // Loading Status

        $scope.cvPermission = [];
        $scope.getPermissions = function (role_id) {

            // Loading Data.....
            //$scope.loadingStatus = _service.loadResourceString("status_LoadingData");
            $('html, body').css("cursor", "wait");  // 1.9.7.0 (2018-7-27)

            // Clean previous data
            $scope.cvPermission = [];

            $http({
                url: "Role/GetPermissions",
                method: "POST",
                headers: $scope.tokenHeader,
                data: { role_id: role_id }
            })
             .then(function (response) {
                 var data = response.data;
                 if (data.permissions && data.role_id && $scope.Selected) {
                     if (data.role_id == $scope.Selected.RoleId)
                        $scope.cvPermission = new wijmo.collections.CollectionView(data.permissions);     // 2.2.4.0 (2023-1-18)
                 }
                 $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
             })
             .finally(function (response) {
                 //$scope.loadingStatus = "";          // Loading Status
                 $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                 $scope.$broadcast($scope.eventMainGridScrollIntoView, "role");   // Main Datagrid Record Scroll into view  (1.9.3.0 (2018-5-16))
             });
        };

        // ------------------------------------------------------------------------------------------------------------------
        // Get Correspondences and Reports (Role-based)

        $scope.cvCorrespondence = [];
        $scope.cvReport = [];
        $scope.getCorrespondencesReports = function (role_id) {


            // Clean previous data
            $scope.cvCorrespondence = [];
            $scope.cvReport = [];

            $http({
                url: "Role/GetCorrespondencesReports",
                method: "POST",
                headers: $scope.tokenHeader,
                data: { role_id: role_id }
            })
                .then(function (response) {
                 // 2.2.4.0 (2023-1-18)
                 var data = response.data;
                 if (data.role_id && $scope.Selected) {
                     if ((data.correspondences) && (data.role_id == $scope.Selected.RoleId)) {
                         $scope.cvCorrespondence = new wijmo.collections.CollectionView(data.correspondences);
                     }
                     if ((data.reports) && (data.role_id == $scope.Selected.RoleId)) {
                         $scope.cvReport = new wijmo.collections.CollectionView(data.reports);
                     }
                 }
                
             })
             .finally(function (response) {
                 //$scope.loadingStatus = "";          // Loading Status
                 $scope.$broadcast($scope.eventMainGridScrollIntoView, "role");   // Main Datagrid Record Scroll into view  (1.9.3.0 (2018-5-16))
             });
        };


        // -------------------------------------------------------------------------------------------------------------------
        // Select All and Unselect All (Correspondence and Report)
        $scope.onSelectAll_Corr = function () {
            if ($scope.cvCorrespondence) {
                if ($scope.cvCorrespondence.items) {
                    $scope.cvCorrespondence.items.forEach(function (x) {
                        x.Selected = true;
                        $scope.enterEditMode_CorrRpt(x);
                    });
                }
                $scope.cvCorrespondence.refresh();
            }
        };

        $scope.onUnselectAll_Corr = function () {
            if ($scope.cvCorrespondence) {
                if ($scope.cvCorrespondence.items) {
                    $scope.cvCorrespondence.items.forEach(function (x) {
                        x.Selected = false;
                        $scope.enterEditMode_CorrRpt(x);
                    });
                }
                $scope.cvCorrespondence.refresh();
            }
        };

        $scope.onSelectAll_Rpt = function () {
            if ($scope.cvReport) {
                if ($scope.cvReport.items) {
                    $scope.cvReport.items.forEach(function (x) {
                        x.Selected = true;
                        $scope.enterEditMode_CorrRpt(x);
                    });
                }
                $scope.cvReport.refresh();
            }
        };

        $scope.onUnselectAll_Rpt = function () {
            if ($scope.cvReport) {
                if ($scope.cvReport.items) {
                    $scope.cvReport.items.forEach(function (x) {
                        x.Selected = false;
                        $scope.enterEditMode_CorrRpt(x);
                    });
                }
                if (typeof $scope.cvReport.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                    $scope.cvReport.refresh();
            }
        };

        $scope.enterEditMode_CorrRpt = function (x) {

            if (x) {
                if (!angular.equals(x.CRUD, 'c')) {
                    x.CRUD = 'u';
                }

            }

            $scope.enterEditMode();
        };

        // -------------------------------------------------------------------------------------------------------
        // CellEditEnding (Correspondence and Reports)
        $scope.cellEditEnding_CorrRpt = function (s, e) {
            if (s && e) {
                var r = e._rng._row;
                var c = e._rng._col;
                if (s.rows && s.columns && r > -1 && c > -1) {
                    var rec = s.rows[r]._data;
                    var binding = s.columns[c]._binding;
                    if (rec && binding) {
                        if (binding._path) {
                            $scope.enterEditMode_CorrRpt(rec);
                        }
                    }
                }
            }
        };

        // -------------------------------------------------------------------------------------------------------
        // Cancel Button (Correspondence and Report)

        $scope.eventCancel_CorrRpt = "role:corr_rpt:cancel";      // e.g. contactaml:cancel
        $scope.onClickCancel_CorrRpt = function (s, e) {
            _service.promptMessageBox(
           {
               clickAction1: $scope.eventCancel_CorrRpt,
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

        $scope.$on($scope.eventCancel_CorrRpt, function (s, e) {

            // Refresh Data
            if ($scope.Selected) {
                $scope.getCorrespondencesReports($scope.Selected.RoleId);
            }

            $scope.editItem.id = -1;
            $scope.editItem.oldVal = null;
            $scope.isEnabled = {
                confirm: false,
                cancel: false
            };
            $scope.$parent.lockScreen = false;                           // Lock Screen
            $scope.operMode = _enum.CRUD.Read;                        // Enter Edit Mode
        });

        // ----------------------------------------------------------------------------------------------------------
        // Confirm Button (Correspondence and Report)

        $scope.onClickConfirm_CorrRpt = function (s, e) {
           
            $('html, body').css("cursor", "wait");  // 1.9.7.0 (2018-7-27)

            $http({
                url: "Role/UpdateCorrespondencesReports",
                method: "POST",
                headers: $scope.tokenHeader,
                data: { rec1: $scope.cvCorrespondence.items, rec2: $scope.cvReport.items }
            })
            .then(function (response) {

                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)

                var data = response.data;
                if (data) {
                    if (!data.isOK) {
                        _service.promptMessageBox(data);
                    }

                    // Refresh Data
                    if ($scope.Selected) {
                        $scope.getCorrespondencesReports($scope.Selected.RoleId);
                    }

                    $scope.editItem.id = -1;
                    $scope.editItem.oldVal = null;
                    $scope.isEnabled = {
                        confirm: false,
                        cancel: false
                    };
                    $scope.$parent.lockScreen = false;                           // Lock Screen
                    $scope.operMode = _enum.CRUD.Read;                        // Enter Edit Mode

                }
            })
            .finally(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        };

        // -------------------------------------------------------------------------------------------------------------------
        // Get Members
        $scope.cvMember = [];
        $scope.getMembers = function (role_id) {

            // Loading Data.....
            $scope.loadingStatus = _service.loadResourceString("status_LoadingData");

            // Clean Prev Data
            $scope.cvMember = [];

            $http({
                url: "Role/GetMembers",
                method: "POST",
                headers: $scope.tokenHeader,
                data: { role_id: role_id }
            })
                .then(function (response) {
                 // 2.2.4.0 (2023-1-18)
                 var data = response.data;
                 if (data.members && data.role_id && $scope.Selected) {
                     if (data.role_id == $scope.Selected.RoleId) {
                         _service.decryptFields(data.members);      // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                         $scope.cvMember = new wijmo.collections.CollectionView(data.members);
                     }
                 }
             })
             .finally(function (response) {
                 $scope.loadingStatus = "";          // Loading Status
                 $scope.$broadcast($scope.eventMainGridScrollIntoView, "role");   // Main Datagrid Record Scroll into view  (1.9.3.0 (2018-5-16))
             });
        };

        // ------------------------------------------------------------------------------------------------------
        // Context Menu (Member)
        $scope.menuItemFormatter_Member = function (row) {

            var mnu = $scope.partial_member.cxtMnu;
            return _service.cxtMenuItemFormatter(mnu, row);
        };

        $scope.onClickContextMenu_Member = function (s, e) {
            var action = s.selectedItem.action;
            var row = s.selectedItem.row;
            switch (action) {
                case "addnew":
                    $scope.onClickAddNew_Member();
                    break;
                case "delete":
                    $scope.onClickDelete_Member(row);
                    break;
            }
        };

        // -------------------------------------------------------------------------------------------------------------------
        // Add New Member
        $scope.eventRequestAddNewMember = "role:member:request_add_new";   

        $scope.onClickAddNew_Member = function () {
            $scope.$emit("messageBox:show",
           {
               clickAction1: $scope.eventRequestAddNewMember,
               clickOption1: null,
               convert: true,
               icon: 'warning',
               title: 'msg_title_Insert_Member',
               content: 'msg_msg_Request_InsertRecord',
               button1: 'btn_Yes',
               button2: 'btn_No',
               style_btn1: '',
               style_btn2: ''
           });
        };

        // Request Add New
        $scope.edit_role_member = null;
        $scope.$on($scope.eventRequestAddNewMember, function (s, e) {

            if ($scope.Selected) {

                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)

                $scope.$broadcast('angucomplete-alt:clearInput', 'auto_search_user_name');

                $scope.role.new_member = null;

                var role_id = $scope.Selected.RoleId;
                $http({
                    url: "Role/NewMember",
                    method: "POST",
                    headers: $scope.tokenHeader,
                    data: { role_id: role_id }
                })
              .then(function (response) {

                  $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)

                  var data = response.data;
                  if (data) {
                      $scope.operMode = _enum.CRUD.Create;
                      $scope.SubSelected = _service.parseDateFormat(_service.encryptRecordFields(data));    // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                      _service.showPopup($scope.role.edit_role_member);
                  }
              })
              .finally(function (response) {
                  $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
              });

            }
           
           
        });

        // ---------------------------------------------------------------------------------------------------------------------
        // Auto Complete Search (Member)
        $scope.onAutoCompleteSearch = function (filter, timeoutPromise) {
            var url = $scope.url.appPath + "Role/LoadAutoCompleteMember";
            var params = {
                filter: filter
            };
            var config = {
                url: url,
                method: 'POST',
                data: params,
                timeout: timeoutPromise,
                headers: $scope.tokenHeader
            };

            return $http(config);
        }

        $scope.$watchCollection('role.new_member', function (newVal, oldVal, scope) {
            if ($scope.SubSelected) {
                if (newVal) {
                    if (newVal.description) {
                        var x = newVal.description
                        $scope.SubSelected.UserId = x.user_id;
                        $scope.SubSelected.UserName = x.user_name;
                        $scope.SubSelected.FullName = x.full_name;
                        $scope.SubSelected.AuthMode = x.auth_mode;

                    } else {
                        $scope.SubSelected.UserId = null;
                        $scope.SubSelected.UserName = null;
                        $scope.SubSelected.FullName = null;
                        $scope.SubSelected.AuthMode = null;
                    }
                }
                else {
                    $scope.SubSelected.UserId = null;
                    $scope.SubSelected.UserName = null;
                    $scope.SubSelected.FullName = null;
                    $scope.SubSelected.AuthMode = null;
                }

            }
        });

        // -------------------------------------------------------------------------------------------------------
        // Cancel Button (edit member)
        $scope.onClickCancel_Member = function (s, e) {

            // Refresh Data
            if ($scope.Selected) {
                $scope.getMembers($scope.Selected.RoleId);
            }

            _service.hidePopup($scope.role.edit_role_member);
            $scope.operMode = _enum.CRUD.Read;
        };

        // Confirm Button (edit member)
        $scope.onClickConfirm_Member = function (s, e) {

            $('html, body').css("cursor", "wait");  // 1.9.7.0 (2018-7-27)

            var rec = $scope.SubSelected;
            var data = {
                data: _service.encryptRecordFields(rec) // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            };
            $http({
                url: "Role/ValidateAddNew_Member",
                method: "POST",
                headers: $scope.tokenHeader,
                data: data
            })
              .then(function (response) {

                  $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)

                  var data = response.data;
                  if (data) {
                      if (!data.isOK) {
                          _service.promptMessageBox(data);
                      } else {
                          $scope.doAddNew_Member(rec);
                      }
                  }
              })
              .finally(function (response) {
                  $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
              });

        };

        $scope.doAddNew_Member = function (rec) {

            $('html, body').css("cursor", "wait");  // 1.9.7.0 (2018-7-27)
            var data = {
                data: _service.encryptRecordFields(rec) // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            };
            $http({
                url: "Role/AddNew_Member",
                method: "POST",
                headers: $scope.tokenHeader,
                data: data
            })
             .then(function (response) {

                 $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)

                 var data = response.data;
                 if (data) {
                     if (!data.isOK) {
                         _service.promptMessageBox(data);
                     }

                     // Refresh Data
                     if ($scope.Selected) {
                         $scope.getMembers($scope.Selected.RoleId);
                     }

                     _service.hidePopup($scope.role.edit_role_member);
                     $scope.operMode = _enum.CRUD.Read;

                 }
             })
             .finally(function (response) {
                 $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
             });

        };

        // -----------------------------------------------------------------------------------------------------------------------
        // Delete Member
        $scope.eventRequestDeleteMember = "role:member:request_delete";

        $scope.onClickDelete_Member = function (row) {
            $scope.$emit("messageBox:show",
            {
                clickAction1: $scope.eventRequestDeleteMember,
                clickOption1: row,                          // row id 
                convert: true,
                icon: 'warning',
                title: 'msg_title_Remove_Member',
                content: 'msg_msg_Request_Remove_Member',
                button1: 'btn_Yes',
                button2: 'btn_No',
                style_btn1: '',
                style_btn2: ''
            });
        };

        $scope.$on($scope.eventRequestDeleteMember, function (s, e) {
           
            if (e > -1) {

                $('html, body').css("cursor", "wait");  // 1.9.7.0 (2018-7-27)

                $scope.operMode = _enum.CRUD.Delete;
                var rec = $scope.cvMember.items[e];                 // Push Selected Item onto EditForm
                var data = {
                    data: _service.encryptRecordFields(rec) // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                };
                $http({
                    url: "Role/Delete_Member",
                    method: "POST",
                    headers: $scope.tokenHeader,
                    data: data
                })
                .then(function (response) {

                    $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)

                    var data = response.data;
                    if (data) {
                        if (!data.isOK) {
                            _service.promptMessageBox(data);
                        }

                        // Refresh Data
                        if ($scope.Selected) {
                            $scope.getMembers($scope.Selected.RoleId);
                        }

                        $scope.operMode = _enum.CRUD.Read;

                    }
                })
                .finally(function (response) {
                    $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                });
            }
        });

        // ---------------------------------------------------------------------------------------------------------------------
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

        // -------------------------------------------------------------------------------------------------------------------
        // Run Init Event Listener
        $scope.initEvtListener();

    }]);

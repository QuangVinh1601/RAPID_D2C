'use strict';

// add controller to app module
app.controller('appCtrlUserSetup_User', ['$interval','$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function ($interval, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('baseCtrlMainDataGrid', { $scope: $scope });

        // 1.9.4.0 (2018-5-31)  Bug fix : collectionView use "items" instead of "sourceCollection"

        // ------------------------------------------------------------------------------------------------------
        // Grid Config
        $scope.dgSetup = {
            autoHeight: {
                isEnabled: true,
                minHeight: 225,
                offHeightAdj: 75,
                offHeightAdjSM: 75,
                offsetElements: ['#navContainer', '#tabcontent']
            },
            selMode: "Row"
        };

        $scope.dgSetupPermission = {
            height: $scope.role_based ? "350px": "175px",
            selMode: "Row"
        };

        $scope.dgSetupCorrespondence = {
            height:  "350px" ,
            selMode: "Row"
        };

        $scope.dgSetupReport = {
            height: "350px",
            selMode: "Row"
        };

        $scope.dgSetupRole = {
            height: "175px",
            selMode: "Row"
        };

        $scope.mvcController = "UserSetup"
        $scope.master_index_key = "UserID_";

        $scope.user = {
            new_user: null,             // 1.9.6.0 (2018-7-10)
            dgRole: null,
            isLockedOut: false,
            resetAsDefaultPassword: false,
            permissionTemplate: null
        };
        
       // $scope.lov_ad = [];             // 1.9.6.0 (2018-7-10)


        $scope.eventMainGridScrollIntoView = "user:scrollintoview";         // 1.9.3.0 (2018-5-16)

        // ---------------------------------------------------------------------------------------------------------------------
        // Master Tab Click
        $scope.$on("usersetup:tab_user", function (s, e) {

            $scope.setShowSearchBar(true);      // 1.9.6.0 (2018-7-10) 
            $scope.setShowFooterBar(true);      // 1.9.6.0 (2018-7-10) 

            $scope.$emit("mainform:currentform", $scope.formId);         // Change to Current Form

            if ($scope.cvPaging) {
                if (typeof $scope.cvPaging.refresh !== "undefined")
                    $scope.cvPaging.refresh();
            }
            if ($scope.cvPermission) {
                if (typeof $scope.cvPermission.refresh !== "undefined")
                    $scope.cvPermission.refresh();
            }
        });

        //--------------------------------------------------------------------------------------------------------
        // Select TabGetData
        $scope.selTabGetData = function (tabId, rec) {


            // 1.9.2.0
            if ($scope.tabItems) {

                switch (tabId) {
                    case 'tab_details':
                    case 'tab_permission':
                        if ($scope.cvPermission) {
                            if (typeof $scope.cvPermission.refresh !== "undefined")
                                $scope.cvPermission.refresh();
                        }
                        break;
                    case 'tab_corr_rpt':
                        if ($scope.cvCorrespondence) {
                            if (typeof $scope.cvCorrespondence.refresh !== "undefined")
                                $scope.cvCorrespondence.refresh();
                        }
                        if ($scope.cvReport) {
                            if (typeof $scope.cvReport.refresh !== "undefined")
                                $scope.cvReport.refresh();
                        }
                        break;
                }



                // This is generic approach
                var items = $filter("filter")($scope.tabItems, { id: tabId });
                if (items.length > 0) {
                    var tab = items[0];
                    if (tab.evnts) {
                        var param = {};
                        param[$scope.master_index_key] = rec[$scope.master_index_key];
                        var len = tab.evnts.length;
                        for (i = 0; i < len; i++) {
                            $scope.$broadcast(tab.evnts[i], param);
                        }
                    }
                }
            }
           
        };

        // -----------------------------------------------------------------------------------------------------
        // Cancel
        $scope.eventCancel = "user:cancel";      // e.g. contact:cancel
        
        $scope.cancel = function (e) {
            if (angular.equals($scope.operMode, _enum.CRUD.Create)) {

                $scope.watchSelected = false;    //  Disable Watch before resuming original item
                $scope.cvPaging.items.shift();
                if (typeof $scope.cvPaging.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                    $scope.cvPaging.refresh();

                if ($scope.cvPaging.items.length > 0) {
                    $scope.Selected = $scope.cvPaging.items[0];
                    if (typeof $scope.cvPaging.moveCurrentToFirst !== "undefined")       // 1.9.3.0 (2018-5-30)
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

        // ------------------------------------------------------------------------------------------------------
        // Delete
        $scope.eventRequestDelete = "user:request_delete";
        $scope.titleDelete = "msg_title_Delete_Users";
        $scope.msgDelete = "msg_msg_Request_DeleteRecord";

        $scope.eventDelete = "user:delete";
        $scope.urlDelete = "UserSetup/Delete";

        // ------------------------------------------------------------------------------------------------------
        // Add New 
        $scope.eventRequestAddNew = "user:request_add_new";
        $scope.titleAddNew = "msg_title_Insert_Users";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";

        $scope.eventAddNewDone = "user:add_new:done";
        $scope.urlValidateAddNew = "UserSetup/ValidateAddNew";
        $scope.urlAddNew = "UserSetup/AddNew";

        // 2.1.3.0 (2021-3-30)
        $scope.loadingStatus_UserInsert = null;
        $scope.doRequestAddNew = function (e) {

            // 2.1.3.0 (2021-3-30)
            $scope.loadingStatus_UserInsert = _service.loadResourceString("status_UserInsert_PreparingData");
            $('html, body').css("cursor", "wait");  

            _service.ajax('GET', $scope.url.appPath, $scope.mvcController, "NewRecord", $scope.tokenHeader, null).then(function (data) {

                // 2.1.3.0 (2021-3-30)
                $scope.loadingStatus_UserInsert = null;
                $('html, body').css("cursor", "auto"); 

                if (data) {
                    $scope.operMode = _enum.CRUD.Create;
                    data = _service.parseDateFormat(data);

                    $scope.user.new_user = null;     // 1.9.6.0 (2018-7-10)
                   // $scope.lov_ad = [];              // 1.9.6.0 (2018-7-10)

                    // 1.9.6.0 (2018-7-10)
                    var el = document.querySelector("input[name=auto_search_ad_user_name]");
                    if (el) {
                        el.value = null;
                    }
                    var rec = _service.decryptRecordFields(data.rec);    // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    $scope.Selected = rec;
                    $scope.cvPaging.items.unshift(rec);
                    if (typeof $scope.cvPaging.refresh !== "undefined")                                  // 1.9.3.0 (2018-5-30)
                        $scope.cvPaging.refresh();
                    if (typeof $scope.cvPaging.moveCurrentToFirst !== "undefined")                      // 1.9.3.0 (2018-5-30)
                        $scope.cvPaging.moveCurrentToFirst();

                    

                    if ($scope.role_based) {
                        // Roles
                        $scope.cvRole = new wijmo.collections.CollectionView();
                        $scope.cvRole_Delete = [];
                        //if (data.lov_ad) {
                        //    $scope.lov_ad = data.lov_ad;        // 1.9.6.0 (2018-7-10)
                        //}
                    } else {
                        // Permissions
                        $scope.cvPermission = [];
                        if (data.permissions) {
                            $scope.cvPermission = new wijmo.collections.CollectionView(data.permissions); // data.permissions;
                        }
                    }

                    // Go to Details Tab
                    $scope.gotoDetailsTab($scope);      // From navCtrl

                    $scope.isEnabled = {
                        confirm: true,
                        cancel: true
                    };
                    $scope.$parent.lockScreen = true;                                   // Lock Screen
                }
            });
        };

        $scope.confirmAddNew = function () {
            Validate($scope.urlValidateAddNew, $scope.urlAddNew, $scope.Selected);
        }

        $scope.callback_AddNew = function (data) {
            if (data.isOK) {
                data.clickAction1 = $scope.eventAddNewDone;
                data.clickOption1 = data.search;
            }
            _service.promptMessageBox(data);
        };

        $scope.addNewDone = function (e) {
            $scope.doSimpleSearch(e);       // Function from Parent Controller (navCtrl)
        };

       
        // 1.9.6.0 (2018-7-10)
        // 2.1.3.0 (2021-3-30)
        $scope.$watchCollection('user.new_user', function (newVal, oldVal, scope) {
            if ($scope.Selected && $scope.isCreateMode()) {
                if (newVal) {
                    if (newVal.description) {
                        var x = newVal.description;
                        $scope.Selected.UserName = x.user_name;
                        $scope.Selected.FullName = x.full_name;
                        $scope.Selected.EmailAddress = _service.decryptText(x.email_address);       // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    }
                }
            }
        });

        // Workaround: it cannot bind $scope variable to autocomplete input value
        // 1.9.6.0 (2018-7-10)
        $interval(function () {
            if ($scope.Selected && $scope.isCreateMode()) {
                var el = document.querySelector("input[name=auto_search_ad_user_name]");
                if (el) {
                    if ($scope.Selected.UserName != el.value) {
                        $scope.Selected.UserName = el.value;
                    }
                }
            }

        }, 250);



        // -----------------------------------------------------------------------------------------------------
        // Update
        $scope.eventUpdate = "user:update";
        $scope.urlValidateUpdate = "UserSetup/ValidateUpdate";
        $scope.urlUpdate = "UserSetup/Update";

        $scope.confirmUpdate = function () {
            Validate($scope.urlValidateUpdate, $scope.urlUpdate, $scope.Selected);
        }

        // -------------------------------------------------------------------------------------------------------
        // Common Private Function

        // 2.2.0.0 (2021-9-17)
        function Validate(urlValidate, urlSave, rec) {

            $('html, body').css("cursor", "wait");  // 1.9.7.0 (2018-7-27)
            var rec2 = GetRoleData();
            var data = {
                rec1: _service.encryptRecordFields(rec),         // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: _service.encryptRecordFieldsList(rec2)     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            };
           
            $http({
                method: 'POST',
                url: urlValidate,
                headers: $scope.tokenHeader,
                data: data           // 1.9.1.0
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

        // 2.2.0.0 (2021-9-17)
        function Save(urlSave, rec) {

            $('html, body').css("cursor", "wait");  // 1.9.7.0 (2018-7-27)

            var rec2 = GetRoleData();
            var data = {
                rec1: _service.encryptRecordFields(rec),         // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: _service.encryptRecordFieldsList(rec2),    // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec3: $scope.cvPermission.items
            };

            $http({
                method: 'POST',
                url: urlSave,
                headers: $scope.tokenHeader,
                data: data        // 1.9.1.0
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

        function GetRoleData() {
            if (!$scope.role_based) {
                return null;
            } else {
                var roles = [];

                // Delete
                if ($scope.cvRole_Delete.length > 0) {
                    for (var i = 0; i < $scope.cvRole_Delete.length; i++) {
                        roles.push($scope.cvRole_Delete[i]);
                    }
                }

                // Non-Delete
                if ($scope.cvRole) {
                    if ($scope.cvRole.items) {
                        if ($scope.cvRole.items.length > 0)
                            for (var j = 0; j < $scope.cvRole.items.length; j++) {
                                roles.push($scope.cvRole.items[j]);
                            }
                    }
                }

                return roles;
            }
        };

        // -------------------------------------------------------------------------------------------------------------------
        $scope.isShowLastLogin = function () {
            var ret = true;
            if ($scope.Selected) {
                ret = !$scope.Selected.AuthBuiltInAcc_ && ($scope.Selected.Local_LastLoginDate !== null);
            }
            return ret;
        };

        $scope.isLastPwdChg = function () {
            var ret = true;
            if ($scope.Selected) {
                ret = !$scope.Selected.AuthBuiltInAcc_ && ($scope.Selected.Local_LastPasswordChangedDate !== null);
            }
            return ret;
        };
        
        // -------------------------------------------------------------------------------------------------------------------------
        // Sub Form Type
        $scope.getDetailsSubForm = function () {
            return ($scope.role_based) ? "partial_user_details_roled_based" : "partial_user_details_non_roled_based";
        };

        // -------------------------------------------------------------------------------------------------------------------------
        // Get Details Data
        $scope.getDetailsData = function (rec) {
            if (rec) {

                $scope.user.isLockedOut = rec.IsLockedOut;

                $scope.user.resetAsDefaultPassword = false;

                $scope.getDefaultForms(rec.UserID_);

                // ----------------------------------------------------------------------------
                // 1.9.1.0 (2018-4-10)
                $scope.getPermissions(rec.UserID_);     //  Get this both non-Role and Role Based

                if (!$scope.role_based) {
                    $scope.user.permissionTemplate = null;
                } else {
                    $scope.getRoles(rec.UserID_);  // For Role-based only
                    $scope.getCorrespondencesReports(rec.UserID_);  // For Role-based only
                }

            }
        };

        // 2.1.3.0 (2021-7-16)
        $scope.queryEmailAddress = function () {
            if ($scope.Selected) {
                $scope.loadingStatus_UserInsert = _service.loadResourceString("status_Searching_EmailAddress");
                $('html, body').css("cursor", "wait");  // 1.9.7.0 (2018-7-27)
                var data = {
                    login_name: $scope.Selected.UserName
                };
                $http({
                    url: "UserSetup/QueryEmailAddress",
                    method: "POST",
                    headers: $scope.tokenHeader,
                    data: data
                })
                    .then(function (response) {
                        $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                        $scope.loadingStatus_UserInsert = null;
                        var data = response.data;
                        if (data.email) {
                            $scope.Selected.EmailAddress = _service.decryptText(data.email);       // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                        } else {
                            _service.promptMessageBox(data);
                        }
                    })
                    .finally(function (response) {
                        $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                        $scope.loadingStatus_UserInsert = null;
                    });
            }
        };

        // 2.1.4.0 (2021-7-28)
        $scope.queryADUser = function (userInputString, timeoutPromise) {
            var url = "UserSetup/QueryADUser";
            var data = {
                name: userInputString
            };
            var config = {
                url: url,
                method: 'POST',
                data: data,
                timeout: timeoutPromise,
                headers: $scope.tokenHeader
            };
            return $http(config);
        };

        // --------------------------------------------------------------------------------------------------------------------
        // 2.0.1.0 (2018-9-5)
        // Clear Data before getData
        $scope.getData_Clean = function () {

            $scope.user.isLockedOut = false;
            $scope.user.resetAsDefaultPassword = false;
            $scope.lov_defaultforms = null;
            $scope.cvPermission = [];

            if (!$scope.role_based) {
                $scope.user.permissionTemplate = null;
            } else {
                $scope.cvRole = [];
                $scope.cvRole_Delete = [];

                $scope.cvCorrespondence = [];
                $scope.cvReport = [];
            }
        };

        // -------------------------------------------------------------------------------------------------------------------
        // Get DefaultForms
        $scope.getDefaultForms = function (user_id) {

            $('html, body').css("cursor", "wait");  // 1.9.7.0 (2018-7-27)
            $http({
                url: "UserSetup/GetDefaultForms",
                method: "POST",
                headers: $scope.tokenHeader,
                data: { user_id: user_id }
            })
             .then(function (response) {
                 var data = response.data;
                 if (data.default_forms && data.user_id && $scope.Selected) {
                     if (data.user_id == $scope.Selected.UserID_)
                         $scope.lov_defaultforms = data.default_forms;          // 2.2.4.0 (2023-1-18)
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
        $scope.getPermissions = function (user_id) {

            // Loading Data.....
            //$scope.loadingStatus = _service.loadResourceString("status_LoadingData");

            // Clean previous data
            $scope.cvPermission = [];

            $http({
                url: "UserSetup/GetPermissions",
                method: "POST",
                headers: $scope.tokenHeader,
                data: { user_id: user_id }
            })
             .then(function (response) {
                 var data = response.data;
                 if (data.permissions && data.user_id && $scope.Selected) {
                     if($scope.Selected.UserID_ == data.user_id)
                         $scope.cvPermission = new wijmo.collections.CollectionView(data.permissions);   // 2.2.4.0 (2023-1-18)
                 }
             })
             .finally(function (response) {
                 $scope.loadingStatus = "";          // Loading Status
                 $scope.$broadcast($scope.eventMainGridScrollIntoView, "user");   // Main Datagrid Record Scroll into view  (1.9.3.0 (2018-5-16))
             });
        };

        // ------------------------------------------------------------------------------------------------------------------
        // Get Correspondences and Reports (Role-based)

        $scope.cvCorrespondence = [];
        $scope.cvReport = [];
        $scope.getCorrespondencesReports = function (user_id) {


            // Clean previous data
            $scope.cvCorrespondence = [];
            $scope.cvReport = [];

            $http({
                url: "UserSetup/GetCorrespondencesReports",
                method: "POST",
                headers: $scope.tokenHeader,
                data: { user_id: user_id }
            })
                .then(function (response) {
                 // 2.2.4.0 (2023-1-18)
                 var data = response.data;
                 if (data.user_id && $scope.Selected) {
                     if (data.user_id == $scope.Selected.UserID_) {
                         if (data.correspondences) {
                             $scope.cvCorrespondence = new wijmo.collections.CollectionView(data.correspondences);
                         }
                         if (data.reports) {
                             $scope.cvReport = new wijmo.collections.CollectionView(data.reports);
                         }
                     }
                 }
             })
             .finally(function (response) {
                 $scope.loadingStatus = "";          // Loading Status
                 $scope.$broadcast($scope.eventMainGridScrollIntoView, "user");   // Main Datagrid Record Scroll into view  (1.9.3.0 (2018-5-16))
             });
        };

        // ------------------------------------------------------------------------------------------------------------------
        // Get Roles (Role-based)
        $scope.cvRole = [];
        $scope.cvRole_Delete = [];
        $scope.loadingStatus_Role = "";
        $scope.getRoles = function (user_id) {

            // Loading Data.....
            $scope.loadingStatus_Role = _service.loadResourceString("status_LoadingData");

            // Clean previous data
            $scope.cvRole = [];
            $scope.cvRole_Delete = [];

            $http({
                url: "UserSetup/GetRoles",
                method: "POST",
                headers: $scope.tokenHeader,
                data: { user_id: user_id }
            })
             .then(function (response) {
                 // 2.2.4.0 (2023-1-18)
                 var data = response.data;
                 if (data.roles && data.user_id && $scope.Selected.UserID_) {
                     if(data.user_id == $scope.Selected.UserID_)
                         $scope.cvRole = new wijmo.collections.CollectionView(data.roles); 
                 }
             })
             .finally(function (response) {
                 $scope.loadingStatus_Role = "";          // Loading Status
                 $scope.$broadcast($scope.eventMainGridScrollIntoView, "user");   // Main Datagrid Record Scroll into view  (1.9.3.0 (2018-5-16))
             });
        };

        // ------------------------------------------------------------------------------------------------------------------
        // Context Menu (Role)
        $scope.menuItemFormatter_Role = function (row) {

            var mnu = $scope.partial_role.cxtMnu;
            return _service.cxtMenuItemFormatter(mnu, row);
        };

        $scope.onClickContextMenu_Role = function (s, e) {
            var action = s.selectedItem.action;
            var row = s.selectedItem.row;
            switch (action) {
                case "addnew":
                    $scope.onClickAddNew_Role();
                    break;
                case "edit":
                    $scope.onClickEdit_Role(row);
                    break;
                case "delete":
                    $scope.onClickDelete_Role(row);
                    break;
            }
        };

        // -------------------------------------------------------------------------------------------------------------------
        // Add New Role
        $scope.eventRequestAddNewRole = "user:role:request_add_new";

        $scope.onClickAddNew_Role = function () {
            $scope.$emit("messageBox:show",
           {
               clickAction1: $scope.eventRequestAddNewRole,
               clickOption1: null,
               convert: true,
               icon: 'warning',
               title: 'msg_title_Insert_Role',
               content: 'msg_msg_Request_InsertRecord',
               button1: 'btn_Yes',
               button2: 'btn_No',
               style_btn1: '',
               style_btn2: ''
           });
        };

        $scope.$on($scope.eventRequestAddNewRole, function (s, e) {

            if ($scope.Selected) {

                $('html, body').css("cursor", "wait");  // 1.9.7.0 (2018-7-27)

                var user_id = $scope.Selected.UserID_;
                $http({
                    url: "UserSetup/NewRole",
                    method: "POST",
                    headers: $scope.tokenHeader,
                    data: { user_id: user_id }
                })
              .then(function (response) {

                  $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)

                  var data = response.data;
                  if (data) {
                      var rec = _service.parseDateFormat(data);
                      $scope.cvRole.items.unshift(rec);
                      if (typeof $scope.cvRole.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                          $scope.cvRole.refresh();
                      if (typeof $scope.cvRole.moveCurrentToFirst !== "undefined")                      // 1.9.3.0 (2018-5-30)
                          $scope.cvRole.moveCurrentToFirst();

                      $scope.onClickEdit_Role(0);


                      if (!$scope.isCreateMode())
                          $scope.enterEditMode();
                  }
              })
              .finally(function (response) {
                  $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
              });

            }


        });

        // --------------------------------------------------------------------------------------------------------------------
        // Edit Role (toggle drop down list)
        $scope.onClickEdit_Role = function (row) {
            if (row > -1) {
                if ($scope.user.dgRole) {
                    $scope.user.dgRole.scrollIntoView(row, 0);
                    $scope.user.dgRole.focus();
                    $scope.user.dgRole.startEditing(true, row, 0, true);
                    $scope.user.dgRole.toggleDropDownList();
                }
            }
        }

        // -------------------------------------------------------------------------------------------------------------------
        // Delete Role
        $scope.eventRequestDeleteRole = "user:role:request_delete";

        $scope.onClickDelete_Role = function (row) {
            $scope.$emit("messageBox:show",
           {
               clickAction1: $scope.eventRequestDeleteRole,
               clickOption1: row,
               convert: true,
               icon: 'warning',
               title: 'msg_title_Remove_Role',
               content: 'msg_msg_Request_Remove_Role',
               button1: 'btn_Yes',
               button2: 'btn_No',
               style_btn1: '',
               style_btn2: ''
           });
        };

        $scope.$on($scope.eventRequestDeleteRole, function (s, e) {
            if (e > -1) {

                // Remove selected item from Role List
                var lst = $scope.cvRole.items.splice(e, 1);
                if ($scope.cvRole.items.length > 0) {
                    var index = (e >= $scope.cvRole.items.length) ? $scope.cvRole.items.length - 1: e;
                    $scope.cvRole.moveCurrentToPosition(index);
                }
                if (typeof $scope.cvRole.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                    $scope.cvRole.refresh();

                // Insert it to Delete List
                if (lst) {
                    if (lst.length > 0) {
                        var rec = lst[0];
                        if (rec.CRUD !== "c") {
                            rec.CRUD = "d";
                            $scope.cvRole_Delete.push(rec);
                        }

                        if (!$scope.isCreateMode())
                            $scope.enterEditMode();
                    }
                }
  
                
            }
        });

        // -------------------------------------------------------------------------------------------------------------------
        // Reset Default Password
        $scope.onResetDefaultPassword = function () {

            $scope.$emit("messageBox:show",
               {
                   clickAction1: 'user:rp:yes',         // 2.2.2.0 (2022-1-21) (CWE ID 259)
                   clickOption1: null,
                   clickAction2: 'user:rp:no',          // 2.2.2.0 (2022-1-21) (CWE ID 259)
                   clickOption2: null,
                   convert: true,
                   icon: 'warning',
                   title: 'msg_title_ResetPassword',
                   content: 'msg_msg_ConfirmResetAsDefaultPassword',
                   button1: 'btn_Yes',
                   button2: 'btn_No',
                   style_btn1: '',
                   style_btn2: ''
               });
        };

        $scope.$on("user:rp:yes", function (s, e) {     // 2.2.2.0 (2022-1-21) (CWE ID 259)
            if ($scope.Selected) {
                $http({
                    url: "UserSetup/ResetDefaultPassword",
                    method: "POST",
                    headers: $scope.tokenHeader,
                    data: { user_id: $scope.Selected.UserID_ }
                })
               .then(function (response) {
                   var data = response.data;

                   if (!data.isOK) {
                       $scope.user.resetAsDefaultPassword = false;
                   }
                  
                   // Prompt Message for Succeed or Failed
                   _service.promptMessageBox(data);         

                                    
                   // After Refresh Data, select the original record
                   var e = { formId: $scope.formId };
                   e["refresh"] = { id: $scope.Selected.UserID_, field: "UserID_" };

                   $scope.initStage();
                   $scope.watchSelected = false;    //  Disable Watch before resuming original item

                   $scope.$emit('mainform:refreshdata', e);
               })
               .finally(function (response) {
                  
               });

            }
           
        });

        $scope.$on("user:rp:no", function (s, e) {          // 2.2.2.0 (2022-1-21) (CWE ID 259)
            $scope.user.resetAsDefaultPassword = false;
        });

        // -------------------------------------------------------------------------------------------------------------------
        // Account Lockout
        $scope.onAccountLockOut = function () {

            $scope.$emit("messageBox:show",
              {
                  clickAction1: 'user:acctunlockout:yes',
                  clickOption1: null,
                  clickAction2: 'user:acctunlockout:no',
                  clickOption2: null,
                  convert: true,
                  icon: 'warning',
                  title: 'msg_title_ResetPassword',
                  content: 'msg_msg_ConfirmAccountUnlockout',
                  button1: 'btn_Yes',
                  button2: 'btn_No',
                  style_btn1: '',
                  style_btn2: ''
              });
        };

        $scope.$on("user:acctunlockout:yes", function (s, e) {
            if ($scope.Selected) {
                $http({
                    url: "UserSetup/UnlockAccount",
                    method: "POST",
                    headers: $scope.tokenHeader,
                    data: { user_id: $scope.Selected.UserID_ }
                })
               .then(function (response) {
                   var data = response.data;

                   //if (!data.isOK) {
                   //    $scope.user.resetAsDefaultPassword = false;
                   //}

                   // Prompt Message for Succeed or Failed
                   _service.promptMessageBox(data);


                   // After Refresh Data, select the original record
                   var e = { formId: $scope.formId };
                   e["refresh"] = { id: $scope.Selected.UserID_, field: "UserID_" };

                   $scope.initStage();
                   $scope.watchSelected = false;    //  Disable Watch before resuming original item

                   $scope.$emit('mainform:refreshdata', e);
               })
               .finally(function (response) {

               });

            }

        });

        $scope.$on("user:acctunlockout:no", function (s, e) {
            if ($scope.Selected) {
                $scope.user.isLockedOut = $scope.Selected.IsLockedOut;          // Resume Original Value
            }
        });

        // -------------------------------------------------------------------------------------------------------------------
        // Deactivate/Activate Account
        $scope.onAccountCreated = function () {
            if ($scope.Selected) {

                var content = (($scope.Selected.AccountCreated_) ? 'msg_msg_ConfirmAccountCreated' : 'msg_msg_ConfirmAccountRemove')
                              + '|' + $scope.Selected.UserName;

                $scope.$emit("messageBox:show",
                {
                    clickAction1: 'user:acct_created:yes',
                    clickOption1: null,
                    clickAction2: 'user:acct_created:no',
                    clickOption2: null,
                    convert: true,
                    icon: 'warning',
                    title: 'msg_title_UserSetup',
                    content: content,
                    button1: 'btn_Yes',
                    button2: 'btn_No',
                    style_btn1: '',
                    style_btn2: ''
                });

            }
        };

        $scope.$on("user:acct_created:yes", function (s, e) {
            if ($scope.Selected) {
                $http({
                    url: "UserSetup/ActivateAccount",
                    method: "POST",
                    headers: $scope.tokenHeader,
                    data: { user_id: $scope.Selected.UserID_, activate: $scope.Selected.AccountCreated_ }
                })
               .then(function (response) {
                   var data = response.data;

                   if (!data.isOK) {
                       _service.promptMessageBox(data);
                   } 


                   // After Refresh Data, select the original record
                   var e = { formId: $scope.formId };
                   e["refresh"] = { id: $scope.Selected.UserID_, field: "UserID_" };

                   $scope.initStage();
                   $scope.watchSelected = false;    //  Disable Watch before resuming original item

                   $scope.$emit('mainform:refreshdata', e);
               })
               .finally(function (response) {

               });

            }

        });

        $scope.$on("user:acct_created:no", function (s, e) {
            if ($scope.Selected) {
                $scope.Selected.AccountCreated_ = !$scope.Selected.AccountCreated_;
            }
        });

        // -------------------------------------------------------------------------------------------------------------------
        // Change Permission Template
        $scope.onPermissionTemplateChange = function () {
            if ($scope.user.permissionTemplate && $scope.Selected) {

                var x = $filter('filter')($scope.lov_permissiontemplate, { value: $scope.user.permissionTemplate }, true);
                if (x.length > 0) {
                  
                    // Update Original Template
                    $scope.Selected.OriginalTemplate_ = $scope.user.permissionTemplate;
                    
                    // Loading Data.....
                    $scope.loadingStatus = _service.loadResourceString("status_LoadingData");

                    // Clean previous data
                    $scope.cvPermission = [];



                    $http({
                        url: "UserSetup/GetPermissionsFromTemplate",
                        method: "POST",
                        headers: $scope.tokenHeader,
                        data: { user_id: $scope.Selected.UserID_, template_id: x[0].id }
                    })
                     .then(function (response) {
                         var data = response.data;
                         if (data.permissions) {
                             $scope.cvPermission = new wijmo.collections.CollectionView(data.permissions); // data.permissions;
                             if (!$scope.isCreateMode())
                                 $scope.enterEditMode();
                         }
                     })
                     .finally(function (response) {
                         $scope.loadingStatus = "";          // Loading Status
                     });

                }

               

            }
        };

        // -------------------------------------------------------------------------------------------------------------------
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
        // update lov_permissiontemplate 
        $rootScope.$on("user:update_lov_permissiontemplate", function (s, e) {
            if (e) {
                $scope.lov_permissiontemplate = e;
            }
        });

        // -------------------------------------------------------------------------------------------------------------------
        // Run Init Event Listener
        $scope.initEvtListener();


      

    }]);


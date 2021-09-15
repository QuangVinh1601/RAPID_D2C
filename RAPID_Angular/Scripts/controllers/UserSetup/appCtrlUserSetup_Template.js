'use strict';



app.controller('appCtrlUserSetup_Template', ['$interval','$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function ($interval, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('baseCtrlMainDataGrid', { $scope: $scope });

        // 1.9.4.0 (2018-5-31)  Bug fix : collectionView use "items" instead of "sourceCollection"

        $interval(function () {
            if ($scope.cvPermission) {
                if (typeof $scope.cvPermission.refresh !== "undefined")
                    $scope.cvPermission.refresh();
            }
        }, 250);


        $scope.formId = 'template';
        $scope.cfgName = 'template';           // Set this field ; this is non-primary main form

        $scope.mvcController = "Template"
        $scope.master_index_key = "UserID_";


        $scope.template = {
            permissionTemplate: null
        };

        // ------------------------------------------------------------------------------------------------------
        // Grid Config
        $scope.dgSetup = {
            autoHeight: {
                isEnabled: true,
                minHeight: 150,
                offHeightAdj: 75,
                offHeightAdjSM: 75,
                offsetElements: ['#navContainer', '#tabcontent_template']
            },
            selMode: "Row"
        };


        $scope.dgSetupPermission = {
            height: "200px",
            selMode: "Row"
        };
        
        $scope.eventMainGridScrollIntoView = "template:scrollintoview";         // 1.9.3.0 (2018-5-16)

        // ---------------------------------------------------------------------------------------------------------------------
        // Tab Click
        $scope.$on("usersetup:tab_template", function (s, e) {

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


        // -------------------------------------------------------------------------------------------------------------------
        // Change Permission Template
        $scope.onPermissionTemplateChange = function () {
            if ($scope.template.permissionTemplate && $scope.Selected) {

                var x = $filter('filter')($scope.lov_permissiontemplate, { value: $scope.template.permissionTemplate }, true);
                if (x.length > 0) {

                    // Update Original Template
                    //$scope.Selected.OriginalTemplate_ = $scope.template.permissionTemplate;

                    // Loading Data.....
                    $scope.loadingStatus = _service.loadResourceString("status_LoadingData");

                    // Clean previous data
                    $scope.cvPermission = [];



                    $http({
                        url: "Template/GetPermissionsFromTemplate",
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
        // Custom Step in CallBack Action
        $scope.callback_Action_Customize = function (data) {
            // Update lov_permissiontemplate to User
            if (data.lov_permissiontemplate) {
                $rootScope.$broadcast("user:update_lov_permissiontemplate", data.lov_permissiontemplate);
            }
        };

        // -------------------------------------------------------------------------------------------------------------------
        // Delete
        $scope.eventRequestDelete = "template:request_delete";
        $scope.titleDelete = "msg_title_Delete_Templates";
        $scope.msgDelete = "msg_msg_Request_DeleteRecord";

        $scope.urlDelete = "Template/Delete";

        // ------------------------------------------------------------------------------------------------------
        // Add New 
        $scope.eventRequestAddNew = "template:request_add_new";
        $scope.titleAddNew = "msg_title_Insert_Templates";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";

        $scope.eventAddNewDone = "template:add_new:done";
        $scope.urlValidateAddNew = "Template/ValidateAddNew";
        $scope.urlAddNew = "Template/AddNew";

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
                    if (typeof $scope.cvPaging.moveCurrentToFirst !== "undefined")           // 1.9.3.0 (2018-5-30)
                        $scope.cvPaging.moveCurrentToFirst();

                    // Permissions
                    $scope.cvPermission = [];
                    if (data.permissions) {
                        $scope.cvPermission = new wijmo.collections.CollectionView(data.permissions); // data.permissions;
                    }

                    //// Copy Template from
                    //if (data.lov_permissiontemplate) {
                    //    $scope.lov_permissiontemplate = data.lov_permissiontemplate;
                    //}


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

                // Update lov_permissiontemplate to User
                if (data.lov_permissiontemplate) {
                    $rootScope.$broadcast("user:update_lov_permissiontemplate", data.lov_permissiontemplate);
                }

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
        $scope.eventUpdate = "template:update";
        $scope.urlValidateUpdate = "Template/ValidateUpdate";
        $scope.urlUpdate = "Template/Update";


        $scope.confirmUpdate = function () {
            Validate($scope.urlValidateUpdate, $scope.urlUpdate, $scope.Selected);
        }

        // -------------------------------------------------------------------------------------------------------
        // Common Private Function

        function Validate(urlValidate, urlSave, rec) {

            $('html, body').css("cursor", "wait");  // 1.9.7.0 (2018-7-27)

            $http({
                method: 'POST',
                url: urlValidate,
                headers: $scope.tokenHeader,
                data: { rec1: rec, rec2: null }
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

            $http({
                method: 'POST',
                url: urlSave,
                headers: $scope.tokenHeader,
                data: { rec1: rec, rec2: $scope.cvPermission.items }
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


        // -----------------------------------------------------------------------------------------------------
        // Cancel
        $scope.eventCancel = "template:cancel";      // e.g. contact:cancel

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


        // -------------------------------------------------------------------------------------------------------------------
        // Get Details Data
        $scope.getDetailsData = function (rec) {
            if (rec) {

                // For non-role based
                if (!$scope.role_based) {
                    $scope.template.permissionTemplate = null;
                    $scope.getPermissions(rec.UserID_);
                }

            }
        };

        // --------------------------------------------------------------------------------------------------------------------
        // 2.0.1.0 (2018-9-5)
        // Clear Data before getData
        $scope.getData_Clean = function () {
            $scope.template.permissionTemplate = null;
            $scope.cvPermission = [];
        };


        // -------------------------------------------------------------------------------------------------------------------
        // Get Permissions
        $scope.loadingStatus = "";          // Loading Status
        $scope.getPermissions = function (user_id) {

            // Loading Data.....
            $scope.loadingStatus = _service.loadResourceString("status_LoadingData");

            // Clean previous data
            $scope.cvPermission = [];

            $http({
                url: "Template/GetPermissions",
                method: "POST",
                headers: $scope.tokenHeader,
                data: { user_id: user_id }
            })
             .then(function (response) {
                 var data = response.data;
                 if (data.permissions) {
                     $scope.cvPermission = new wijmo.collections.CollectionView(data.permissions); // data.permissions;
                 }
             })
             .finally(function (response) {
                 $scope.loadingStatus = "";          // Loading Status
             });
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

        // ----------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();

}]);
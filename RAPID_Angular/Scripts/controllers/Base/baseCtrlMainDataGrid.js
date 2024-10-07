//'use strict';

// add controller to app module
app.controller('baseCtrlMainDataGrid', ['$interval', '$filter', '$scope', '$rootScope', '$http', '$compile', '_service', '_enum',
    function ($interval, $filter, $scope, $rootScope, $http, $compile, _service, _enum) {


        // ------------------------------------------------------------------------
        // put my $scope to parent scope 'navCtrl'
        //$scope.$parent.child = $scope;

        $scope.formId = 'MainDataGrid';     // Default
        $scope.cfgName = null;              // Default 

        $scope.selTabId = 'tab_details';
        $scope.navTabId = 'MainTab';

        $scope.cvPaging = [];       // Define
        $scope.paging = {};         // Define
        $scope.qryparam = "";
        $scope.Selected = {};


        //// 2.0.3.0 (2018-11-20)
        //$interval(function () {
        //    $scope.$broadcast("datagrid:refresh_view", $scope.formId);          // Resize flexgrid
        //}, 1000);


        // 2.0.11.0 (2019-12-16)
        $scope.id_suffix = "_" + Math.random().toString(36).slice(-5);          // for suffix for element id 


        // 2.0.1.0 (2018-8-29)
        $scope.isZeroRecord = function () {
            var ret = true;
            if (typeof $scope.cvPaging.items !== "undefined") {
                ret = !($scope.cvPaging.items.length > 0);
            }
            return ret;
        };
       

        //$scope.cxtMnu = null;

        // Grid Config
        $scope.dgSetup = {
            height: null,
            autoHeight: {
                isEnabled: false,
                minHeight: 0,
                offsetElements: []
            },
            selMode: "Row"
        };

        // 1.9.3.0 (2018-5-16)  Bugfix
        $scope.mainGrid = null;         // Please declare this here, otherwise selectGridRecordByIdx() not work

        $scope.isEnabled = {
            confirm: false,
            cancel: false
        };

        //
        // options: For example "Contact.BirthDate" is changed from UI.
        //          1. $scope.editItem.options.push({ key: 'dob_change', value: 'true'});
        //          2. For "ValidateUpdate" Action, it will do "DOB_Calculate" to check new age value 
        //             causing policy rerate.
        //
        $scope.editItem = {
            id: -1,                     // array index of cvPaging
            oldVal: null,               // original unedited item
            childOldVal: null,          // use if this is child item.
            options: []                 // special field changed that may need futher action  
        };
        $scope.watchSelected = true;
        $scope.operMode = _enum.CRUD.Read;
        //  $scope.lockScreen = false;

        $scope.mvcController = null;
        $scope.master_index_key = null;
        $scope.effDate_key = null;

        // 2.0.3.0 (2018-11-20)
        $scope.removeOption = function (key) {
            var len = $scope.editItem.options.length;
            for (var i = 0; i < len ; i++) {
                if ($scope.editItem.options[i].key == key) {
                    $scope.editItem.options.splice(i, 1);
                }
            }
        }


        // -------------------------------------------------------------------------------------------------------
        // Event for MainGridScrollIntoView (1.9.3.0)
        $scope.eventMainGridScrollIntoView = null;

        // --------------------------------------------------------------------------------------------------------
        // Service Request
        $scope.eventServiceRequestAddNew = null;


        // -----------------------------------------------------------------------------------------------------
        // Cancel

        $scope.eventCancel = null;      // e.g. contact:cancel

        // ------------------------------------------------------------------------------------------------------
        // Add New 
        $scope.eventRequestAddNew = null;   // e.g. contact:request_add_new
        $scope.titleAddNew = null;          // e.g. msg_title_Insert_Contact
        $scope.msgAddNew = null;            // e.g. msg_msg_Request_InsertRecord

        $scope.eventAddNew = null;          // e.g. contactaddress:saveaddnew
        $scope.eventAddNewDone = null;      // e.g. contact:addnew:done
        $scope.urlValidateAddNew = null;    // e.g. Contact/ValidateAddNew
        $scope.urlAddNew = null;            // e.g. Contact/AddNew

        // Update
        $scope.eventUpdate = null;          // e.g. contact:update
        $scope.eventUpdateSR = null;        // e.g. contact:update:servicerequest
        $scope.urlValidateUpdate = null;    // e.g. Contact/ValidateUpdate
        $scope.urlUpdate = null;            // e.g. Contact/Update

        // Delete
        $scope.eventRequestDelete = null;   // e.g. contact:request_delete
        $scope.titleDelete = null;          // e.g. msg_title_Delete_Contact
        $scope.msgDelete = null;            // e.g. msg_msg_Request_DeleteRecord

        $scope.eventDelete = null;          // e.g. contact:delete
        $scope.urlDelete = null;            // e.g. Contact/Delete

        // -------------------------------------------------------------------------------------------------------
        // (calling from Parent)
        $scope.setPagingData = function (data) {
            //$scope.cvPaging = null;                       // Clear Previous Data
            //$scope.Selected = null;                       
            var cvPaging = new wijmo.collections.CollectionView(data);
            $scope.cvPaging = cvPaging;
            return $scope.cvPaging;
        };

       
        $scope.moveToPageExtraParams = function (params) {
            // This should be overriden by devired controller. 
        };

        $scope.simpleSearchExtraParams = function (params) {
            // This should be overriden by devired controller. 
        };
        
        $scope.advSearchCountExtraParams = function (params) {
            // This should be overriden by devired controller. 
        };

        $scope.advSearchShowDataExtraParams = function (params) {
            // This should be overriden by devired controller. 
        };

        $scope.resetExtraParams = function (params) {
            // This should be overriden by devired controller. 
        };


        // ----------------------------------------------------------------------------------------------------------------------------------
        // Request Action
        $scope.requestAction = function (event, title, content, option, icon) {

          if (!icon) {
                icon = "warning";
          }

            $scope.$emit("messageBox:show",
          {
              clickAction1: event,
              clickOption1: option,
              convert: true,
              icon: icon,
              title: title,
              content: content,
              button1: 'btn_Yes',
              button2: 'btn_No',
              style_btn1: '',
              style_btn2: ''
          });

        };


        // --------------------------------------------------------------------------------------------------------
        // Init Load
        $scope.initLoad = function () {

            var e_m = {
                scope: $scope,
                formId: $scope.formId
            };
            if ($scope.cfgName) {
                e_m['cfgName'] = $scope.cfgName;
            }

            $scope.$emit('mainform:loaded', e_m);
        };



        // ------------------------------------------------------------------------------------------------------
        // 1.9.3.0 (2018-5-16)
        // 2.0.3.0 (2018-11-20)
        // 2.0.9.0 (2019-9-23)  Add Delay for scrollIntoView
        // 2.0.9.0 (2019-11-6)  Bug fix  scrollIntoView not move Column
        // 2.2.1.0 (2021-12-7)  Bug Fix

        // 2.0.9.0 (2019-11-11)
        $scope.iOS = _service.detect_iOS();

        $scope.isMainGridScrollIntoView = false;
        $scope.mainGridScrollIntoView = function (e) {
            if ($scope.isMainGridScrollIntoView) {
                if ($scope.mainGrid && $scope.Selected && $scope.cvPaging) {            
                    if ($scope.cvPaging.items) {                                    // 1.9.4.0 (2018-5-31) Bugfix: Use "items" instead of "sourceCollection"
                        var index = $scope.cvPaging.items.indexOf($scope.Selected);
                        if (index > -1) {
                            if (!$scope.iOS) {
                                setTimeout(function () {
                                    // $scope.mainGrid.focus();     // 2.2.1.0 (2021-12-7)
                                    $scope.mainGrid.scrollIntoView(index, -1, true);
                                }, 250);
                            }
                            else {
                                // $scope.mainGrid.focus();          // 2.2.1.0 (2021-12-7)
                            }
                        }
                    }
                }
            }
            $scope.isMainGridScrollIntoView = false;
        };


        // -------------------------------------------------------------------------------------------------------
        // Initialize Events Listener
        $scope.initEvtListener = function () {

            // --------------------------------------------------------------------------------------------------
            // Notice navCtrl: MainDataGrid is ready
            $scope.initLoad();


            // --------------------------------------------------------------------------------------------------
            // Init Stage
            $rootScope.$on("mainform:initstage", function (s, e) {
                if(e === $scope.formId)
                    $scope.initStage();
            });


            // ---------------------------------------------------------------------------------------------------
            // Event for MainGridScrollIntoView (1.9.3.0)
            if ($scope.eventMainGridScrollIntoView != null) {
                $scope.$on($scope.eventMainGridScrollIntoView, function (s, e) {
                    $scope.mainGridScrollIntoView(e);
                });
            }

            // --------------------------------------------------------------------------------------------------
            // Selected (Current Item at DetailForm)  Change Value.
            //
            //
            // Monitor and capture selected item when value changed
            // $watchColletion is slightly than $watch in speed performance
            $scope.$watchCollection('Selected', function (newVal, oldVal, scope) {
                $scope.onValueChanged(newVal, oldVal);
            });


            // --------------------------------------------------------------------------------------------------
            // Cancel Event
            if ($scope.eventCancel !== null) {
                $scope.$on($scope.eventCancel, function (s, e) {
                    $scope.cancel(e);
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

            // AddNew Completed Event
            if ($scope.eventAddNewDone !== null) {
                $rootScope.$on($scope.eventAddNewDone, function (s, e) {
                    $scope.addNewDone(e);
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

            

        };

        // ------------------------------------------------------------------------------------------------------
        // Init Stage
        $scope.initStage = function () {

            $scope.editItem = {
                id: -1,
                oldVal: null,
                childOldVal: null,
                options: []
            };

            $scope.isEnabled = {
                confirm: false,
                cancel: false
            };

            $scope.$parent.lockScreen = false;          // Parent
            $rootScope.$broadcast('rapid:lock_screen', false);          // 2.2.4.0 (2023-1-19)
    

            $scope.operMode = _enum.CRUD.Read;


            window.scrollTo(0, 0);                      // browser scroll back to top.


            // close expanders if they are open.
            $scope.closeExpanders();                    // Move here (1.9.2.0)

            // This should be overriden by devired controller. 
            $scope.initStageCustomize();


        };

        // ------------------------------------------------------------------------------------------------------
        // Init Stage Additional Customize Action
        $scope.initStageCustomize = function () {
            // This should be overriden by devired controller. 
        };

        // ------------------------------------------------------------------------------------------------------
        // Value Changed
        $scope.onValueChanged = function (newVal, oldVal) {
            if ($scope.watchSelected === true) {
                if ($scope.perm.u === true && !angular.equals($scope.operMode, _enum.CRUD.Create)) {                                           // Has Update Permission
                    if (newVal[$scope.master_index_key] && oldVal[$scope.master_index_key]) {
                        if (angular.equals(newVal[$scope.master_index_key], oldVal[$scope.master_index_key])) {       // same index
                            if (!angular.equals(newVal, oldVal)) {                      // but content is updated

                                 //d = _service.compareObjects(newVal, oldVal);        // For Debug

                                if ($scope.cvPaging.sourceCollection.length > 0) {
                                    var index = $scope.cvPaging.sourceCollection.indexOf(newVal);
                                    if (index > -1) {

                                        // -----------------------------------------------------
                                        if (angular.equals($scope.operMode, _enum.CRUD.Read)) {
                                            $scope.editItem.id = index;
                                            $scope.editItem.oldVal = oldVal;                            // capture original item before entering Edit mode
                                            $scope.isEnabled = {
                                                confirm: true,
                                                cancel: true
                                            };
                                            $scope.$parent.lockScreen = true;                                   // Lock Screen
                                            $rootScope.$broadcast('rapid:lock_screen', true);                   // 2.2.4.0 (2023-1-19)

                                        }


                                        // If not at Create Mode, enter Update Mode.
                                        $scope.operMode = _enum.CRUD.Update;


                                        // ----------------------------------------------------
                                        // Set Options or other further action here
                                        $scope.valueChangedCustomize(newVal, oldVal);




                                        // Refresh Main DataGrid
                                        if (typeof $scope.cvPaging.refresh !== "undefined")        // 1.9.3.0 (2018-5-30)
                                            $scope.cvPaging.refresh();
                                    }


                                }
                            }
                        }
                    }
                }
                else if ($scope.perm.c === true && angular.equals($scope.operMode, _enum.CRUD.Create)) {

                    if (typeof $scope.cvPaging.refresh !== "undefined")        // 1.9.3.0 (2018-5-30)
                        $scope.cvPaging.refresh();   // Refresh Main DataGrid

                    // 2.2.1.0 (2022-3-14)
                    $scope.valueChangedCustomize_CreateMode(newVal, oldVal);

                }
            }
            else {
                $scope.watchSelected = true;
            }
        };

        // -------------------------------------------------------------------------------------------------------
        // Value Changed Customize : For example, add options here
        $scope.valueChangedCustomize = function (newVal, oldVal) {
            // This should be overriden by devired controller. 
        };

        // -------------------------------------------------------------------------------------------------------
        // 2.2.1.0 (2022-3-14)
        $scope.valueChangedCustomize_CreateMode = function (newVal, oldVal) {
            // This should be overriden by devired controller. 
        };

        // -------------------------------------------------------------------------------------------------------
        // Main Datagrid Selection Changed
        $scope.dgSelectionChanged = function (s, e) {
            // 2.0.1.0 (2018-8-27)   Bugfix
            if (s && e) {
                if (angular.equals($scope.operMode, _enum.CRUD.Read)) {

                    //$scope.getData_Clean();     // 2.0.1.0 (2018-9-5)        Clean Up Previous Data before get new data 

                    if (typeof s.rows !== 'undefined' && typeof e._rng !== 'undefined') {
                        if (e._rng._row > -1) {
                            $scope.Selected = s.rows[e._rng._row]._data;
                            $scope.getDetailsData($scope.Selected);                  // Load Data for Details tab (if need)
                            $scope.selTabGetData($scope.selTabId, $scope.Selected);  // Load Data for related Pane


                        }
                    }
                }
            }

            // Add Further Action here
            $scope.dgSelectionChangedCustomize(s, e);


            // 2.0.9.0 (2019-9-23)   Selected Row Scroll into View
            if (s && e) {
                if (angular.equals($scope.operMode, _enum.CRUD.Read)) {
                    if (typeof s.rows !== 'undefined' && typeof e._rng !== 'undefined') {
                        if (e._rng._row > -1) {
                            if ($scope.mainGrid) {
                                $scope.isMainGridScrollIntoView = true;
                                $scope.mainGridScrollIntoView();
                            }
                        }
                    }
                }
            }

        };

        $scope.dgSelectionChangedCustomize = function (s, e) {
            // This should be overriden by devired controller. 
        };

        // -------------------------------------------------------------------------------------------------------
        // Get Details Tab Data
        $scope.getDetailsData = function (rec) {
            // This should be overriden by devired controller. 
        };


         // --------------------------------------------------------------------------------------------------------
        // Clear Data before getData
        $scope.getData_Clean = function () {
            // This should be overriden by devired controller. 
        };

        //--------------------------------------------------------------------------------------------------------
        // Tab Change Item
        $scope.onClickTab = function (id) {
            if ($scope.operMode === _enum.CRUD.Read) {
                // close expander if they are open.
                $scope.closeExpanders();                        // 1.9.2.0 (Move to here)
                // Save current selected Tab
                $scope.selTabId = id;
                // Load Data for related Pane
                $scope.selTabGetData(id, $scope.Selected);
                // Trigger to Scroll Selected Row in Main Datagrid View     (1.9.3.0 (2018-5-16))
                $scope.isMainGridScrollIntoView = true;


                // Refresh Main DataGrid
                if (typeof $scope.cvPaging.refresh !== "undefined")        // 2.0.3.0 (2018-11-20)
                    $scope.cvPaging.refresh();

             
            }

            $scope.onClickTabCustomize(id);         // 1.9.6.0 (2018-7-12)
        };

        // 1.9.6.0 (2018-7-12)
        $scope.onClickTabCustomize = function (id) {
            // This should be overriden by devired controller. 
        };


        //--------------------------------------------------------------------------------------------------------
        // Select TabGetData
        $scope.selTabGetData = function (tabId, rec) {
            // This is generic approach
            if ($scope.tabItems) {
                var items = $filter("filter")($scope.tabItems, { id: tabId });
                if (items.length > 0) {
                    var tab = items[0];
                    if (tab.evnts) {
                        var param = {};
                        param[$scope.master_index_key] = rec[$scope.master_index_key];
                       // param = null;
                        var len = tab.evnts.length;
                        for (i = 0; i < len; i++) {
                            $scope.$broadcast(tab.evnts[i], param);
                            //console.log(tab.evnts[i]);
                        }
                    }
                }
            }


            // otherwise... this is an example.
            //switch (tabId) {
            //    case 'tab_addresses':
            //        $scope.$broadcast("contactaddress:getdata", { ContactId: rec.ContactId });
            //        break;
            //    case 'tab_aml':
            //        $scope.$broadcast("contactaml:getdata", { ContactId: rec.ContactId });
            //        break;
            //    case 'tab_policies':
            //        $scope.$broadcast("contactpolicies:getdata", { ContactId: rec.ContactId });
            //        break;
            //    case 'tab_claims':
            //        $scope.$broadcast("contactclaims:getdata", { ContactId: rec.ContactId });
            //        break;
            //    case 'tab_billing':
            //        $scope.$broadcast("contactbillings:getdata", { ContactId: rec.ContactId });
            //        break;
            //    case 'tab_transaction':
            //        $scope.$broadcast("contacttransactions:getdata", { ContactId: rec.ContactId });
            //        break;
            //    case 'tab_relatedcontacts':
            //        $scope.$broadcast("contactrelated:getdata", { ContactId: rec.ContactId });
            //        break;
            //    case 'tab_servicerequest':
            //        $scope.$broadcast("contactservicerequest:getdata", { ContactId: rec.ContactId });
            //        break;
            //    case 'tab_activity':
            //        $scope.$broadcast("contactactivities:getdata", { ContactId: rec.ContactId });
            //        break;
            //    case 'tab_attachment':
            //        $scope.$broadcast("contactattachment:getdata", { ContactId: rec.ContactId });
            //        break;
            //    case 'tab_segmentationdata':
            //        $scope.$broadcast("contactsegmentation:getdata", { ContactId: rec.ContactId });
            //        break;
            //};
        };

        // ------------------------------------------------------------------------------------------------------
        // ItemFormatter
        // Use "ItemFormatter"  better than by CellTemplate
        $scope.dgItemFormatter = function (panel, r, c, cell) {

            //// This is example for hyperlink
            //if (panel.cellType == wijmo.grid.CellType.Cell) {
            //    var col = panel.columns[c];
            //    if (col._binding._path == 'WholeName') {
            //        var id = $scope.cvPaging._view[r].ContactId;
            //     //   cell.innerHTML = "<div><img src='images/pdf.png' style='width:20px;height:20px;margin-right:5px;' /><a ng-click='onClick(" + id + ")'>" + cell.innerHTML + "</a></div>";
            //        cell.innerHTML = "<div><a ng-click='onClick(" + id + ")'>" + cell.innerHTML + "</a></div>";
            //        $compile(cell)($scope);   // link element to $scope and then ng-click will work.   
            //       // console.log(cell.innerHTML);
            //    }
            //}


            //// This is example to set Colour Text for SFU Record Type
            //if (panel.cellType == wijmo.grid.CellType.Cell) {
            //    var col = panel.columns[c];
            //    if (col._binding._path == 'WholeName') {
            //        // RecordTypeId 
            //        var rec_type_id = $scope.cvPaging._view[r].ContactId;
            //        var color = "black";
            //        switch (rec_type_id) {
            //            case 1:
            //                color = "blue";
            //                break;
            //            case 2:
            //                color = "red";
            //                break;
            //            case 3:
            //                color = "magenta";
            //                break;
            //            case 4:
            //                color = "green";
            //                break;
            //            case 5:
            //                color = "yellow";
            //                break;
            //            case 6:
            //                color = "brown";
            //                break;
            //        }
            //        cell.innerHTML = '<div style="color:' + color + '">' + cell.innerHTML + '</div>';
            //    }
            //}
        };

        // ------------------------------------------------------------------------------------------------------
        // Context Menu
        $scope.menuItemFormatter = function (row) {
            return _service.cxtMenuItemFormatter($scope.cxtMnu, row);
        };

        $scope.onClickContextMenu = function (s, e) {
            var action = s.selectedItem.action;
            
            //var row = s.selectedItem.row;
            var row = $scope.cvPaging.sourceCollection.indexOf($scope.Selected);

            //  console.log(row);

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
            //if (s._selHdl._sel._row !== 'undefined' && $scope[$scope.cvItemsName]) {
            //    $scope.onClickUpdate(s._selHdl._sel.row);
            //}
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

        $scope.requestAddNew = function (e) {
            $scope.doRequestAddNew(e);
        };

        $scope.doRequestAddNew = function (e) {
            _service.ajax('GET', $scope.url.appPath, $scope.mvcController, "NewRecord", $scope.tokenHeader, null).then(function (data) {
                if (data) {
                    $scope.operMode = _enum.CRUD.Create;
                    var rec = _service.parseDateFormat(_service.decryptRecordFields(data));    // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    $scope.Selected = rec;
                    $scope.cvPaging.sourceCollection.unshift(rec);
                    if (typeof $scope.cvPaging.refresh !== "undefined")        // 1.9.3.0 (2018-5-30)
                        $scope.cvPaging.refresh();
                    $scope.cvPaging.moveCurrentToFirst();

                    // Go to Details Tab
                    $scope.gotoDetailsTab($scope);      // From navCtrl

                    $scope.isEnabled = {
                        confirm: true,
                        cancel: true
                    };
                    $scope.$parent.lockScreen = true;                                   // Lock Screen
                    $rootScope.$broadcast('rapid:lock_screen', true);                   // 2.2.4.0 (2023-1-19)

                }
            });
        };

        $scope.confirmAddNew = function () {
            // This part should be overriden from devired controller.
        };

        $scope.addNew = function (e) {
            // This should be overriden by devired controller.
        };

        $scope.addNewDone = function (e) {
            // This should be overriden by devired controller.
        };

        // ------------------------------------------------------------------------------------------------------
        // Click Cancel Button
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

        $scope.cancel = function (e) {
            if (angular.equals($scope.operMode, _enum.CRUD.Create)) {

                $scope.watchSelected = false;    //  Disable Watch before resuming original item
                $scope.cvPaging.sourceCollection.shift();
                if (typeof $scope.cvPaging.refresh !== "undefined")        // 1.9.3.0 (2018-5-30)
                    $scope.cvPaging.refresh();

                if ($scope.cvPaging.sourceCollection.length > 0) {
                    $scope.Selected = $scope.cvPaging.sourceCollection[0];
                    $scope.cvPaging.moveCurrentToFirst();
                } else {
                    $scope.Selected = {};
                }


                $scope.initStage();


            } else if (angular.equals($scope.operMode, _enum.CRUD.Update)) {
                // resume original value and initial stage
                if ($scope.editItem.id > -1 && $scope.editItem.oldVal) {
                    $scope.watchSelected = false;    //  Disable Watch before resuming original item
                    $scope.Selected = $scope.editItem.oldVal;
                    $scope.cvPaging.items[$scope.editItem.id] = $scope.editItem.oldVal;
                    if (typeof $scope.cvPaging.refresh !== "undefined")        // 1.9.3.0 (2018-5-30)
                        $scope.cvPaging.refresh();
                    $scope.initStage();
                }
            }
        };

        // -------------------------------------------------------------------------------------------------------
        // Click Confirm Button
        $scope.onClickConfirm = function () {
            if (angular.equals($scope.operMode, _enum.CRUD.Create)) {
                $scope.confirmAddNew();     // Please override this function by devired controller.
            } else if (angular.equals($scope.operMode, _enum.CRUD.Update)) {
                $scope.confirmUpdate();     // Please override this function by devired controller.
            }
        };

        // -----------------------------------------------------------------------------------------------------
        // Click Update
        $scope.onClickUpdate = function (row) {
            //if (row > -1) {
            //    $scope.operMode = _enum.CRUD.Update;
            //    var cv = $scope[$scope.cvItemsName];
            //    $scope.SubSelected = cv.items[row];                 // Push Selected Item onto EditForm
            //    _service.showPopup($scope[$scope.editFormName]);
            //}
        };

        $scope.confirmUpdate = function () {
            // This part should be overriden from devired controller.
        };

        $scope.update = function (e) {
            // Invoke Customer Service 
            e = {};

            if ($scope.eventUpdateSR !== undefined) {
                e.event = $scope.eventUpdateSR;
            }

            if ($scope.sr !== undefined) {
                if ($scope.sr.type !== undefined) {
                    e.servicetype = $scope.sr.type;
                }
                if ($scope.sr.subtype !== undefined) {
                    e.servicesubtype = $scope.sr.subtype;
                }
            }

            $rootScope.$broadcast($scope.eventServiceRequestAddNew, e);
        };

        $scope.updateSR = function (e) {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            // Update Transaction Effective Date
            if ($scope.transEffDtDlg.date) {
                if ($scope.Selected.hasOwnProperty($scope.effDate_key)) {
                    $scope.Selected[$scope.effDate_key] = $scope.transEffDtDlg.date;
                }
            }

            var data = {
                rec1: _service.encryptRecordFields($scope.Selected),        // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: e
            };

            // Save Data
            $http({
                method: 'POST',
                url: $scope.urlUpdate,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                $scope.callback_Action(response.data);
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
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
            if (e > -1) {
                $('html, body').css("cursor", "wait");          // 1.9.7.0 (2018-7-27)
                $scope.operMode = _enum.CRUD.Delete;
                var rec = $scope.cvPaging.sourceCollection[e];  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                var data = {
                    rec: _service.encryptRecordFields(rec)
                };
                $http({
                    method: 'POST',
                    url: $scope.urlDelete,
                    headers: $scope.tokenHeader,
                    data: data
                }).then(function (response) {
                    $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                    $scope.callback_Action(response.data);      // Generic CallBack Handle
                }, function (response) {
                    $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                });
            }

        };

        // ------------------------------------------------------------------------------------------------------
        // CallBack Action
        $scope.callback_Action = function (data) {

            if (!data.isOK) {
                _service.promptMessageBox(data);
            }

            // Customize Step in callback_Action()
            $scope.callback_Action_Customize(data);

            // After Refresh Data, select the original record
            var e = { formId: $scope.formId };
            if (!angular.equals($scope.operMode, _enum.CRUD.Delete)) {
                e["refresh"] =  { id: $scope.editItem.oldVal[$scope.master_index_key], field: $scope.master_index_key };
            }

            $scope.initStage();
            $scope.watchSelected = false;    //  Disable Watch before resuming original item

            $scope.$emit('mainform:refreshdata', e);

        };

        $scope.callback_Action_Customize = function (data) {

        };
        

        // -------------------------------------------------------------------------------------------------------
        // isCreateMode
        $scope.isCreateMode = function () {
            return angular.equals($scope.operMode, _enum.CRUD.Create);
        };

        // ---------------------------------------------------------------------------------------------------------------------
        // 1.9.2.0  Move to here
        // 2.0.11.0 (2019-12-16)   use _service.closeExpanders();
        $scope.closeExpanders = function () {
            _service.closeExpanders();
        }

        // ---------------------------------------------------------------------------------------------------------------------
        // Filter Function (Shared with Policy and SFU Modules)   Case Insensitive
        //
        // ACCOUNT NUMBER CONVERTER
        // Setup Account Number Masking Format related the account type
        // 2.1.0.0 (2020-8-25)
        $scope.convertMasking = function (accType, prodCode) {
            var mask = "";
            if (accType && prodCode && $scope.lov_accounttype_mask && $scope.lov_accounttype) {
                var lst1 = $filter('filter')($scope.lov_accounttype, function (x) {         // case insensitive
                    var ret = false;
                    if (x && accType && prodCode) {
                        if (x.value && x.prod_code) {
                            ret = (x.value.toLowerCase() == accType.toLowerCase()) &&
                             (x.prod_code.toLowerCase() == prodCode.toLowerCase());
                        }
                    }
                    return ret;
                });
                if (lst1.length > 0) {
                    var key = lst1[0].key;
                    var lst2 = $filter('filter')($scope.lov_accounttype_mask, { key: key }, true);
                    if (lst2.length > 0) {
                        mask = lst2[0].mask;
                    }
                }
            }
            return mask;
        };

        // ---------------------------------------------------------------------------------------------------------------------
        // Build Filters with Case Insensitive
        $scope.filterAccountType = function (prod_code) {
            return function (x) {
                var ret = false;
                if (x && prod_code) {
                    ret = x.prod_code.toLowerCase() == prod_code.toLowerCase();
                }
                return ret;
            }
        };

        $scope.filterBenefitLevel = function (prod_code) {
            return function (x) {
                var ret = false;
                if (x && prod_code) {
                    ret = x.prod_code.toLowerCase() == prod_code.toLowerCase();
                }
                return ret;
            }
        };

        $scope.filterCampaignCode = function (prod_code) {
            return function (x) {
                var ret = false;
                if (x && prod_code) {
                    ret = x.prod_code.toLowerCase() == prod_code.toLowerCase();
                }
                return ret;
            }
        };

        $scope.filterPaymentFreq = function (prod_code, benefit_level, coverage) {
            return function (x) {
                var ret = false;
                if (x && prod_code && benefit_level && coverage) {
                    ret = (x.prod_code.toLowerCase() == prod_code.toLowerCase()) &&
                          (x.benefit_level.toLowerCase() == benefit_level.toLowerCase()) &&
                          (x.coverage.toLowerCase() == coverage.toLowerCase());
                }
                return ret;
            }
        };

        $scope.filterCoverageCode = function (prod_code, benefit_level, payment_freq) {
            return function (x) {
                var ret = false;
                if (x && prod_code && benefit_level && payment_freq) {
                    ret = (x.prod_code.toLowerCase() == prod_code.toLowerCase()) &&
                          (x.benefit_level.toLowerCase() == benefit_level.toLowerCase()) &&
                          (x.payment_freq.toLowerCase() == payment_freq.toLowerCase());
                }
                return ret;
            }
        };

        // -------------------------------------------------------------------------------------------------------------------------
        $scope.shortFormResponderId = function (section_id, responder_id, limitSize) {
            var ret = false;
            var size1 = angular.element(document.getElementById(section_id)).prop('offsetWidth');
            var size2 = angular.element(document.getElementById(responder_id)).prop('offsetWidth');
            if (size1 && size2) {
                ret = ((size1 - size2) <= limitSize) ? true : false;
            }
            return ret;
        }

        // ---------------------------------------------------------------------------------------------------------------------------
        // 1.9.2.0 (2018-5-4)
        // Check whenever popover box shown
        $scope.isPopoverShow = function (id) {
            var ret = false;
            var el = document.getElementById(id);
            ret = angular.element(el).hasClass('glyphicon-chevron-down');
            return ret;
        };

        // -----------------------------------------------------------------------------------------------------------------------------
        // 2.0.2.0 (2018-10-10)
        $scope.getBrowserWidth = function () {
            var w = window,
                d = document,
                e = d.documentElement,
                g = d.getElementsByTagName('body')[0],
                windowWidth = w.innerWidth || e.clientWidth || g.clientWidth;
            return windowWidth;
        };

        $scope.showShortForm = function (min_width) {
            if (min_width == null)
                min_width = 1280.0;
            return ($scope.getBrowserWidth() <= min_width);
        };

        // ------------------------------------------------------------------------------------------------------------------------------
        // 2.0.7.0 (2019-6-10)
        $scope.getLookupKey = function (value, lovs) {
            var key = null;
            if (value && lovs) {
                var lst = $filter('filter')(lovs, { value: value }, true);
                if (lst.length > 0)
                    key = lst[0].key;
            }
            return key;
        };

        // ------------------------------------------------------------------------------------------------------------------------------
        // 2.0.8.0 (2019-7-4)
        $scope.toLower = function (value) {
            var ret = null;
            if (typeof value == 'string') {
                ret = value.toLowerCase();
            }
            return ret;
        };

        // -------------------------------------------------------------------------------------------------------------------------------
        // 2.1.5.0 (2021-9-1)
        // for example, $scope.LocHrefWithToken('id=1', 'policy')
        $scope.LocHrefWithToken = function (qs, controller) {
            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            var url = controller + "/GetToken";
            $http({
                method: 'POST',
                url: url,
                headers: $scope.tokenHeader
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                var data = response.data;
                if (data.token) {
                    var url = "";
                    if (qs) {
                        url = $scope.url.appPath + controller + "?" + qs + "&t=" + encodeURIComponent(data.token);
                    } else {
                        url = $scope.url.appPath + controller +  "?t=" + encodeURIComponent(data.token);
                    }
                    window.location.href = url;
                }

            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });

        }


    }]);